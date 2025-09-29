using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Web;

namespace cbbAres.ws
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

    public static class CastExtension
    {
        public static T Cast<T>(this Object myobj)
        {
            Type objectType = myobj.GetType();
            Type target = typeof(T);
            var x = Activator.CreateInstance(target, false);
            var z = from source in objectType.GetMembers().ToList()
                    where source.MemberType == MemberTypes.Property
                    select source;
            var d = from source in target.GetMembers().ToList()
                    where source.MemberType == MemberTypes.Property
                    select source;
            List<MemberInfo> members = d.Where(memberInfo => d.Select(c => c.Name)
               .ToList().Contains(memberInfo.Name)).ToList();
            PropertyInfo propertyInfo;
            object value;
            foreach (var memberInfo in members)
            {
                propertyInfo = typeof(T).GetProperty(memberInfo.Name);
                value = myobj.GetType().GetProperty(memberInfo.Name).GetValue(myobj, null);
               
                    propertyInfo.SetValue(x, value, null);
            }
            return (T)x;
        }
    }
}