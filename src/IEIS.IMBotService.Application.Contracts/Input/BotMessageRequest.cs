using IEIS.ContentModel.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace IEIS.IMBotService.Application.Contracts.Input
{
    public class BotMessageRequest
    {
        public string ConversationId { get; set; }
        public string ReplyToMessageId { get; set; }
        public string SenderId {  get; set; }
        public string Text { get; set; }

        /// <summary>
        /// "final" | "progress" | "tool" | "error";
        /// </summary>
        public string ReplyKind {  get; set; }
        /// <summary>
        /// "plain_text" | "markdown" | "rich"
        /// </summary>
        public string ContentType { get; set; }
        public string Content { get; set; }
        public string PlainText { get; set; }
        public List<RichBlock> Blocks { get; set; }
    }
}
