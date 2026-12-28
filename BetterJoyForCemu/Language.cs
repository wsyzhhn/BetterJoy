using System;
using System.Collections.Generic;
using System.IO;
using System.Web.Script.Serialization;

namespace BetterJoyForCemu
{
    internal static class Language
    {
        private static readonly Dictionary<string, string> Strings = Load();

        private static Dictionary<string, string> Load()
        {
            try
            {
                string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "zh-CN.json");
                if (!File.Exists(path))
                    return new Dictionary<string, string>();

                string json = File.ReadAllText(path);
                return new JavaScriptSerializer().Deserialize<Dictionary<string, string>>(json)
                    ?? new Dictionary<string, string>();
            }
            catch
            {
                return new Dictionary<string, string>();
            }
        }

        internal static string Get(string key)
        {
            string value;
            return Strings.TryGetValue(key, out value) ? value : key;
        }
    }
}
