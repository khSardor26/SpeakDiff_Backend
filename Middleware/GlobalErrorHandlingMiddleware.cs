// ---------------------------------------------------------------
// Copyright (c) Coalition of Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Threading.Tasks;
using SpeakDiff.Api.Models.Common.Exceptions;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace SpeakDiff.Api.Middleware
{
    public class GlobalErrorHandlingMiddleware
    {
        private readonly RequestDelegate next;
        private readonly ILogger<GlobalErrorHandlingMiddleware> logger;

        public GlobalErrorHandlingMiddleware(
            RequestDelegate next,
            ILogger<GlobalErrorHandlingMiddleware> logger)
        {
            this.next = next;
            this.logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await this.next(context);
            }
            catch (Exception exception)
            {
                this.logger.LogError(exception, exception.Message);
                await HandleExceptionAsync(context, exception);
            }
        }

        private static Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            int statusCode = ResolveStatusCode(exception);

            context.Response.ContentType = "application/json";
            context.Response.StatusCode = statusCode;

            string payload = JsonSerializer.Serialize(new
            {
                statusCode,
                title = exception.Message,
                type = exception.GetType().Name,
                errors = ExtractErrors(exception)
            });

            return context.Response.WriteAsync(payload);
        }

        private static int ResolveStatusCode(Exception exception)
        {
            switch (exception)
            {
                case ValidationException _:
                    return StatusCodes.Status400BadRequest;

                case NotFoundException _:
                    return StatusCodes.Status404NotFound;

                case ServiceException _:
                default:
                    return StatusCodes.Status500InternalServerError;
            }
        }

        private static Dictionary<string, List<string>> ExtractErrors(Exception exception)
        {
            if (exception.Data.Count == 0)
            {
                return null;
            }

            var errors = new Dictionary<string, List<string>>();

            foreach (object key in exception.Data.Keys)
            {
                if (key is string stringKey && exception.Data[key] is List<string> messages)
                {
                    errors[stringKey] = messages;
                }
            }

            return errors.Count > 0 ? errors : null;
        }
    }
}
