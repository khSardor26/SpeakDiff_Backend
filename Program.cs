// ---------------------------------------------------------------
// Copyright (c) Coalition of Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------
using System;
using System.Threading.Tasks;
using SpeakDiff.Api.Brokers.DateTimes;
using SpeakDiff.Api.Brokers.Gemini;
using SpeakDiff.Api.Brokers.IdentityBroker;
using SpeakDiff.Api.Brokers.Loggings;
using SpeakDiff.Api.Brokers.Storages;
using SpeakDiff.Api.Middleware;
using SpeakDiff.Api.Models.Common.Exceptions;
using SpeakDiff.Api.Models.Users;
using SpeakDiff.Api.Services.Foundations.Companies;
using SpeakDiff.Api.Services.Foundations.FeedbackInsights;
using SpeakDiff.Api.Services.Foundations.MockSessions;
using SpeakDiff.Api.Services.Foundations.Positions;
using SpeakDiff.Api.Services.Foundations.SessionTurns;
using SpeakDiff.Api.Services.Foundations.Users;
using SpeakDiff.Api.Services.Orchestrations;
using System.Net;
using Microsoft.AspNetCore.Authentication.BearerToken;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.OData;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Scalar.AspNetCore;


static void ConfigureServices(WebApplicationBuilder builder)
{
    // ── Brokers (talk to ONE external thing each: DB, clock, logger, Google) ──
    builder.Services.AddDbContext<StorageBroker>();
    builder.Services.AddHttpContextAccessor();
    builder.Services.AddScoped<IStorageBroker, StorageBroker>();
    builder.Services.AddScoped<IDateTimeBroker, DateTimeBroker>();
    builder.Services.AddScoped<ILoggingBroker, LoggingBroker>();
    builder.Services.AddScoped<IIdentityBroker, IdentityBroker>();

    // ── Foundation services (single-entity CRUD + validation) ────────────────
    builder.Services.AddScoped<ICompanyService, CompanyService>();
    builder.Services.AddScoped<IPositionService, PositionService>();
    builder.Services.AddScoped<IMockSessionService, MockSessionService>();
    builder.Services.AddScoped<IFeedbackInsightService, FeedbackInsightService>();
    builder.Services.AddScoped<ISessionTurnService, SessionTurnService>();
    builder.Services.AddScoped<IUserService, UserService>();

    // ── Orchestration services (multi-step / cross-broker flows) ─────────────
    builder.Services.AddScoped<IGoogleAuthService, GoogleAuthService>();

    // CORS: the frontend runs on a DIFFERENT origin than the API
    // (sardorbek.life serves only the API — no frontend files here), so the
    // browser enforces CORS on every fetch/XHR call. Without this, requests
    // fail at the browser level before the backend ever sees them — this is
    // exactly what a "CORS error" + "405 on preflight OPTIONS" in devtools
    // means: there was no middleware to answer the browser's OPTIONS
    // preflight at all.
    //
    // Origins are read from config ("Cors:AllowedOrigins", comma-separated)
    // rather than hard-coded, since dev/prod need different values (e.g.
    // http://localhost:4200 locally vs the real deployed frontend URL).
    // Deliberately NOT using AllowAnyOrigin(): this API is authenticated
    // (bearer tokens), and wildcard origin + credentials is a real
    // cross-site request risk — only specific, known origins are trusted.
    // If no origins are configured, the policy matches nothing (fails
    // closed), so a missing config value blocks cross-origin calls rather
    // than silently allowing them.
    string[] allowedOrigins = (builder.Configuration["Cors:AllowedOrigins"] ?? string.Empty)
        .Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);

    builder.Services.AddCors(options =>
    {
        options.AddPolicy("Frontend", policy =>
        {
            if (allowedOrigins.Length > 0)
            {
                policy.WithOrigins(allowedOrigins)
                    .AllowAnyHeader()
                    .AllowAnyMethod();
            }
        });
    });

    // Gemini transport broker: transient because each session needs its own socket.
    builder.Services.AddTransient<IGeminiBroker, GeminiBroker>();

    // Live interview orchestration: scoped, lives for one WebSocket request.
    builder.Services.AddScoped<ILiveInterviewService, LiveInterviewService>();

    builder.Services.AddSingleton<SessionAnalysisQueue>();
    builder.Services.AddHttpClient("GeminiText");
    builder.Services.AddHostedService<FeedbackAnalysisWorker>();

    builder.Services.AddIdentityApiEndpoints<ApplicationUser>()
        .AddRoles<IdentityRole<Guid>>()
        .AddEntityFrameworkStores<StorageBroker>()
        .AddDefaultTokenProviders();

    // Browsers cannot send an Authorization header on a WebSocket handshake,
    // so the bearer token for /api/session/live must travel as a query string
    // parameter instead. This teaches the Identity bearer handler to also
    // accept "?access_token=..." — but ONLY on that one route, so every other
    // endpoint still requires a real Authorization header.
    builder.Services.Configure<BearerTokenOptions>(
        IdentityConstants.BearerScheme,
        options =>
        {
            options.Events.OnMessageReceived = context =>
            {
                if (context.Request.Path.StartsWithSegments("/api/session/live")
                    && context.Request.Query.TryGetValue(
                        "access_token", out Microsoft.Extensions.Primitives.StringValues token))
                {
                    context.Token = token;
                }

                return Task.CompletedTask;
            };
        });
}

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddOpenApi();

// SECURITY: every MVC controller action requires an authenticated caller by
// default. This is scoped to controllers only (not app-wide), so it does NOT
// affect the Identity minimal-API endpoints from MapIdentityApi (login,
// register, etc. — those must stay reachable before a user has a token) or
// the OpenAPI/Scalar docs endpoints. Any endpoint that must be public for
// unauthenticated callers (e.g. GoogleAuthController.GoogleSignIn, which IS
// the login mechanism) opts out explicitly with [AllowAnonymous].
builder.Services.AddControllers(options =>
    options.Filters.Add(new AuthorizeFilter()))
    .AddOData(options =>
        options.Select()
            .Filter()
            .OrderBy()
            .Expand()
            .Count()
            .SetMaxTop(100));

ConfigureServices(builder);

var app = builder.Build();

app.MapOpenApi();
app.MapScalarApiReference();

// nginx runs on the SAME host as this container and terminates TLS, then
// proxies plain HTTP to Kestrel over loopback. Without this middleware,
// Kestrel would think every request is plain HTTP from 127.0.0.1 (nginx),
// not HTTPS from the real client — breaking anything that checks
// Request.IsHttps or the caller's real IP (redirect URLs, logging, rate
// limiting, etc.).
//
// KnownProxies is deliberately restricted to loopback: only forwarded
// headers from nginx on THIS machine are trusted. If this is ever wrong
// (e.g. behind an additional cloud load balancer), a client could spoof
// X-Forwarded-For/X-Forwarded-Proto and lie about its own IP/scheme.
var forwardedHeadersOptions = new ForwardedHeadersOptions
{
    ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto
};
forwardedHeadersOptions.KnownProxies.Add(IPAddress.Loopback);
forwardedHeadersOptions.KnownProxies.Add(IPAddress.IPv6Loopback);
app.UseForwardedHeaders(forwardedHeadersOptions);

// Applies any pending EF Core migrations on startup. Safe to run every time
// the app starts: EF tracks which migrations already ran in the
// __EFMigrationsHistory table, so this is a no-op once the schema is
// up to date.
//
// NOTE: this assumes a SINGLE backend instance/replica applies migrations.
// If this app is ever scaled to multiple replicas starting at once, migrate
// as a separate one-off step instead (e.g. `dotnet ef database update` run
// once before the replicas start), since concurrent CREATE TABLE/ALTER
// statements from several replicas racing at startup can fail or deadlock.
using (IServiceScope scope = app.Services.CreateScope())
{
    var storageBroker = scope.ServiceProvider.GetRequiredService<StorageBroker>();
    storageBroker.Database.Migrate();
}

app.UseMiddleware<GlobalErrorHandlingMiddleware>();
app.UseWebSockets();

// Must run before UseAuthentication/UseAuthorization: CORS middleware
// intercepts the browser's OPTIONS preflight and answers it directly, so
// the request never needs to reach (and be rejected by) the [Authorize]
// filter or an actual controller action.
app.UseCors("Frontend");

app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapIdentityApi<ApplicationUser>();
app.Run();
