namespace IEIS.IMBotService.HttpApi.Host.Filters
{
    /// <summary>
    /// 返回结果
    /// </summary>
    public class Result
    {
        /// <summary>
        /// 返回代码
        /// </summary>
        public virtual string Code { get; set; } = "200";
        /// <summary>
        /// 是否成功
        /// </summary>

        public virtual bool Success { get; set; } = true;
        /// <summary>
        /// 提示消息
        /// </summary>

        public virtual string Message { get; set; }
        /// <summary>
        /// 详情
        /// </summary>

        public virtual string Details { get; set; }
        /// <summary>
        /// 数据
        /// </summary>

        public virtual dynamic Data { get; set; }
    }
}
