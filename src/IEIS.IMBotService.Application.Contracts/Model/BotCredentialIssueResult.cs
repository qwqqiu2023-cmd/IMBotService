using System;
using System.Collections.Generic;
using System.Text;

namespace IEIS.IMBotService.Application.Contracts.Model
{
    public sealed class BotCredentialIssueResult
    {
        public string AppId { get; init; } = default!;
        public string AppSecretPlainText { get; init; } = default!;
        public string AppSecretHash { get; init; } = default!;
        public string AppSecretSalt { get; init; } = default!;
    }
}
