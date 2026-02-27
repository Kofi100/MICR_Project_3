using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace BusinessLogic
{
    public static class SessionExtensions
    {
        public static void SetObject<T>(this ISession session, string key, T value)
        {
            string valueStr = JsonConvert.SerializeObject(value);
            byte[] valueByte = Encoding.UTF8.GetBytes(valueStr);
            session.Set(key, valueByte);
        }

        public static T? GetObject<T>(this ISession session, string key)
        {
            var hasValue = session.TryGetValue(key, out var value);
            if (hasValue == false)
            {
                return default(T);
            }
            string valueStr = Encoding.UTF8.GetString(value);
            return value == null ? default(T) : JsonConvert.DeserializeObject<T>(valueStr);
        }
    }
}
