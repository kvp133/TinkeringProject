using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tinkering.Utils
{
    public class CUtils
    {
        public string GenerateRandomNumber(int length)
        {
            Random rnd = new Random();
            if (length <= 0)
                throw new AggregateException("Number must be than zero");
            int start = (int)Math.Pow(10, length-1);
            int end = (int)Math.Pow(10, length - 1);
            return rnd.Next(start, end+1).ToString();
        }

		public static string EncodeBase64(string plainText)
		{
			if (plainText == null) return string.Empty;
			var bytes = Encoding.UTF8.GetBytes(plainText);
			return Convert.ToBase64String(bytes);
		}

		public static string EncodeBase64(byte[] data)
		{
			if (data == null || data.Length == 0) return string.Empty;
			return Convert.ToBase64String(data);
		}
        public static string DecodeBase64(string base64String)
        {
            if (string.IsNullOrEmpty(base64String)) return string.Empty;
            var bytes = Convert.FromBase64String(base64String);
            return Encoding.UTF8.GetString(bytes);
        }

        public static byte[] DecodeBase64ToBytes(string base64String)
        {
            if (string.IsNullOrEmpty(base64String)) return Array.Empty<byte>();
            return Convert.FromBase64String(base64String);
        }

        public static class SafeFormatter
        {
            public static string Html(string template, params object[] args)
            {
                // 1) Escape tất cả dấu ngoặc để không bị string.Format hiểu nhầm
                var escaped = template.Replace("{", "{{").Replace("}", "}}");

                // 2) Mở lại các placeholder dạng {0}, {1}... mà bạn thật sự muốn format
                for (int i = 0; i < args.Length; i++)
                {
                    escaped = escaped.Replace("{{" + i + "}}", "{" + i + "}");
                }

                // 3) Format
                return string.Format(CultureInfo.InvariantCulture, escaped, args);
            }
        }
    }
}
