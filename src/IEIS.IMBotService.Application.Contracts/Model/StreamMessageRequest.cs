using System;
using System.Collections.Generic;
using System.Text;

namespace IEIS.IMBotService.Application.Contracts.Model
{
    public class StreamMessageRequest
    {
        public string ConversationId { get; set; }
        public string ReplyToMessageId { get; set; }
        public string SenderId { get; set; }
        public string StreamId {  get; set; }
        public int Sequence {  get; set; }
        public string StreamKind {  get; set; }
        public bool? Done { get; set; }
        public string Text {  get; set; }
        public string Delta {  get; set; }
        /// <summary>
        /// "plain_text" | "markdown" | "rich"
        /// </summary>
        public string ContentType { get; set; }
        public string Content { get; set; }
        public string PlainText { get; set; }
        public object Metadata { get; set; }
    }
}
