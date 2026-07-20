// ---------------------------------------------------------------
// Copyright (c) Coalition of Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Extensions.Logging;

namespace SpeakDiff.Api.Brokers.Loggings
{
    public class LoggingBroker : ILoggingBroker
    {
        private readonly ILogger<LoggingBroker> logger;

        public LoggingBroker(ILogger<LoggingBroker> logger) =>
            this.logger = logger;

        public void LogInformation(string message) =>
            this.logger.LogInformation(message);

        public void LogTrace(string message) =>
            this.logger.LogTrace(message);

        public void LogDebug(string message) =>
            this.logger.LogDebug(message);

        public void LogWarning(string message) =>
            this.logger.LogWarning(message);

        public void LogError(Exception exception) =>
            this.logger.LogError(exception, BuildMessage(exception));

        public void LogCritical(Exception exception) =>
            this.logger.LogCritical(exception, BuildMessage(exception));

        // Validation exceptions carry the failing field reasons in exception.Data
        // (added via Xeption.UpsertDataList). The default message alone
        // ("Something is invalid.") hides them, so we append the field details
        // here — that way the console shows exactly WHICH field failed and why.
        private static string BuildMessage(Exception exception)
        {
            if (exception.Data.Count == 0)
            {
                return exception.Message;
            }

            var parts = new List<string>();

            foreach (DictionaryEntry entry in exception.Data)
            {
                string value = entry.Value is IEnumerable<string> messages
                    ? string.Join(", ", messages)
                    : entry.Value?.ToString();

                parts.Add($"{entry.Key}: {value}");
            }

            return $"{exception.Message} [{string.Join(" | ", parts)}]";
        }
    }
}
