using System;
using System.Collections.Generic;
using System.Text;

namespace IEIS.IMBotService.Application.Contracts.Vo
{
    public class BotAccessTokenResponse
    {
        public string AccessToken { get; set; } = string.Empty;
        public long ExpiresIn { get; set; }
        public string TokenType { get; set; } = "Bearer";
    }
}
