using System;
using System.Collections.Generic;
using System.Text;

namespace IEIS.IMBotService.Application.Contracts.Dto
{
    public class SendToBotDto
    {
        /// <summary>
        /// Text/Image/Mixed
        /// </summary>
        public string MessageType {  get; set; }
        /// <summary>
        /// 图片
        /// </summary>
        public List<ImageMedia> ImageAttachments { get; set; } 
        /// <summary>
        /// 发送的消息
        /// </summary>
        public string Text {  get; set; }
        /// <summary>
        /// 机器人id
        /// </summary>
        public string BotId {  get; set; }
        /// <summary>
        /// PC/APP
        /// </summary>
        public string Platform { get; set; }
        /// <summary>
        /// websocket连接的sessionID
        /// </summary>
        public string SessionId { get; set; }
    }
    public class ImageMedia
    {
        public string FileName { get; set; }
        public string ImageUri { get; set; }
        public string ContentType { get; set; } // image/png, image/jpeg, image/webp
        public long FileId {  get; set; }
        public int? Width {  get; set; }
        public int? Height { get; set; }
    }
}
