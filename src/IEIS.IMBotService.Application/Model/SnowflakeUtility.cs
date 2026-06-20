using NewLife.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace IEIS.IMBotService.Application.Model
{
    public static class SnowflakeUtility
    {
        private static Snowflake snowflake = new Snowflake();

        static SnowflakeUtility()
        {
            snowflake.StartTimestamp = new System.DateTime(2021, 01, 01);
        }

        public static long NewId()
        {
            return snowflake.NewId();
        }

        public static long GetId(DateTime dateTime)
        {
            return snowflake.GetId(dateTime);
        }
    }
}
