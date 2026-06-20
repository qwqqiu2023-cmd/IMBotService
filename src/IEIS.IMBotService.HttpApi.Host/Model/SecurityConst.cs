namespace IEIS.IMBotService.HttpApi.Host.Model
{
    /// <summary>
    /// 
    /// </summary>
    public class SecurityConst
    {
        /// <summary>
        /// 用户权限缓存Key
        /// </summary>
        public const string USER_PERMISSIONS = "USER_PERMISSIONS_USERID_{0}";

        /// <summary>
        /// 用户令牌验证结果缓存KEY
        /// </summary>
        public const string USER_TOKEN_OUTCOME = "c:IdentityServer4.UserTokenOutcome:{0}";

        /// <summary>
        /// 用户客户端令牌缓存KEY
        /// </summary>
        public const string USER_CLIENT_TOKEN = "c:IdentityServer4.UserClientToken:{0}_{1}";

        /// <summary>
        /// 客户端持久令牌缓存Key
        /// </summary>
        public const string CLIENT_LASTING_TOKEN = "c:IdentityServer4.ClientLastingToken:{0}";
    }
}
