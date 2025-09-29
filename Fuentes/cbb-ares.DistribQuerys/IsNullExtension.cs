using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace cbb_ares.DistribQuerys
{
  
    public static class IsNullExtension
    {
        public static T IsNull<T>(this T v1, T defaultValue)
        {
            if (v1 is DBNull)
                return defaultValue;
            else if (v1 == null)
                return defaultValue;
            else
                return v1;
        }
    }
}