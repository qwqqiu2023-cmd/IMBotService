using System;
using System.Collections.Generic;
using System.Text;

namespace IEIS.IMBotService.Application.Contracts.Input
{
    public class BotSetEnableInput
    {
        public long Id { get; set; }
        public bool IsEnabled {  get; set; }
    }
}
