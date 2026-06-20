using System;
using System.Collections.Generic;
using System.Text;

namespace IEIS.IMBotService.Application.Contracts.Model
{
    public class BotInboundMessage
    {
        /// <summary>
        /// 当前收到的消息是发给哪个 bot 的
        /// </summary>
        public string BotAppId { get; set; }
        /// <summary>
        /// 平台会话标识
        /// </summary>
        public string ConversationId { get; set; }
        public string ThreadId { get; set; }
        /// <summary>
        /// 平台消息标识
        /// </summary>
        public string MessageId { get; set; }
        public string ReplyToMessageId { get; set; }
        /// <summary>
        /// 发送者
        /// </summary>
        public string SenderId { get; set; }
        public string SenderName { get; set; }
        /// <summary>
        /// 会话类型
        /// "dm" | "group"
        /// </summary>
        public string ChatType { get; set; }
        /// <summary>
        /// 文本正文
        /// </summary>
        public string Text { get; set; }
        /// <summary>
        /// 时间戳，ISO 字符串优先
        /// </summary>
        public string Timestamp { get; set; }
        /// <summary>
        /// 是否 @ 了 bot
        /// </summary>
        public bool? MentionedBot { get; set; }
        /// <summary>
        /// 用户token
        /// </summary>
        public string UserToken { get; set; }
        /// <summary>
        /// text/image/mixed/file/audio/video
        /// </summary>
        public string MessageType {  get; set; }
        public List<BotInboundMedia> Media {  get; set; }
        public List<BotInboundMedia> Attachments {  get; set; }
    }
    public class BotInboundMedia
    {
        public string Type { get; set; } = "image"; // image | file | audio | video
        public string Url { get; set; }             // 推荐短期签名 URL
        public string MediaUrl {  get; set; }//
        public string DownloadUrl { get; set; }
        public string Path {  get; set; }
        public string LocalPath {  get; set; }
        public string FileId { get; set; }          // 私有文件时推荐
        public string ContentType { get; set; }     // image/png, image/jpeg, image/webp
        public string MimeType {  get; set; }
        public string FileName { get; set; }
        public long Size { get; set; }
        public string Caption { get; set; }  //说明
    }
}
