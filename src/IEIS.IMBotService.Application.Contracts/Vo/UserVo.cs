using System;
using System.Collections.Generic;
using System.Text;

namespace IEIS.IMBotService.Application.Contracts.Vo
{
    public class UserVo
    {
        /// <summary>
        /// 登录名
        /// </summary>
        public string UserName { get; set; }
        /// <summary>
        /// 名字
        /// </summary>
        public string Name {  get; set; }
        /// <summary>
        /// 邮箱
        /// </summary>
        public string Email { get; set; }
        /// <summary>
        /// 手机号
        /// </summary>
        public string PhoneNumber {  get; set; }
        /// <summary>
        /// 真实姓名
        /// </summary>
        public string GivenName {  get; set; }
        /// <summary>
        /// id
        /// </summary>
        public long UserId {  get; set; }
        /// <summary>
        /// 性别
        /// </summary>
        public string Sex {  get; set; }
        /// <summary>
        /// 工号
        /// </summary>
        public string JobNo {  get; set; }
    }
}
