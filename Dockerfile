# syntax=docker/dockerfile:1

# ---------------------------------------------------------------------------
# Stage 1: build & publish
# Uses the full SDK image (has the compiler, NuGet, etc.) — this stage is
# thrown away after publishing, so its size doesn't matter.
# ---------------------------------------------------------------------------
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy only the csproj first and restore. Docker caches this layer, so
# `dotnet restore` only re-runs when the csproj actually changes (i.e. a
# package was added/removed) — not on every code edit. This is the single
# biggest win for rebuild speed in a .NET Dockerfile.
COPY SpeakDiff.Api.csproj .
RUN dotnet restore SpeakDiff.Api.csproj

# Now copy the rest of the source and publish.
COPY . .
RUN dotnet publish SpeakDiff.Api.csproj \
    -c Release \
    -o /app/publish \
    --no-restore

# ---------------------------------------------------------------------------
# Stage 2: runtime
# Uses the much smaller ASP.NET runtime image (no SDK/compiler) — this is
# the image that actually ships and runs in production.
# ---------------------------------------------------------------------------
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

# Npgsql's connection negotiation loads libgssapi_krb5 (GSSAPI/Kerberos
# support) even though this app authenticates to Postgres with a plain
# username/password. The minimal aspnet runtime image doesn't ship it, so
# every connection attempt would otherwise log "cannot open shared object
# file" — harmless here, but noisy and worth installing properly rather than
# leaving a startup warning in production logs.
USER root
RUN apt-get update \
    && apt-get install -y --no-install-recommends libgssapi-krb5-2 \
    && rm -rf /var/lib/apt/lists/*

# Run as a non-root user. The base image already ships an "app" user
# (uid 64198 on recent .NET images) for exactly this purpose — using it
# instead of root limits the blast radius if the container is ever
# compromised.
USER app

COPY --from=build /app/publish .

# Nginx on the host terminates TLS and reverse-proxies plain HTTP to this
# container, so Kestrel only needs to listen on one HTTP port. 8080 is the
# .NET container convention for a non-root process (ports < 1024 need root).
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "SpeakDiff.Api.dll"]
