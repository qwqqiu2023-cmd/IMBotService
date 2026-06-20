using System;
using System.Collections.Generic;
using System.Text;

namespace IEIS.IMBotService.Application
{
    public static class SecurityClaimTypes
    {
        public const string TokenType = "token_type";
        public const string AppId = "bot_app_id";
        public const string Id = "id";
        public const string UserName = "name";
        public const string Name = "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name";
    }
}
