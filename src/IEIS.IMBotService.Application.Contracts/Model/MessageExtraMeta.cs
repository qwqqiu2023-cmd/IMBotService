using System;
using System.Collections.Generic;
using System.Text;

namespace IEIS.IMBotService.Application.Contracts.Model
{
    public class MessageExtraMeta
    {
        public string LocalPath { get; set; }
        public int MessageType { get; set; }
        public long FileId { get; set; }
        public string RemoteUri { get; set; }
        public string Name { get; set; }
    }
}
