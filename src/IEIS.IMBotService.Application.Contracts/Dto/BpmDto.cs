using System;
using System.Collections.Generic;
using System.Text;

namespace IEIS.IMBotService.Application.Contracts.Dto
{
    public class BpmDto
    {
        public string Keyword {  get; set; }
        public string FormId {  get; set; }
        public string StartTime {  get; set; }
        public string EndTime { get; set; }
    }
}
