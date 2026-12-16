using System.Text;

namespace ConsoleApp1
{
    /// <summary>
    /// PLC 赋值语句转换逻辑：
    /// 1. 将 ":=" 替换为制表符；
    /// 2. 按行拆分，截取第一个分号之前的内容（去掉行尾注释）；
    /// 3. 按制表符拆成字段、去除首尾空白后用逗号连接。
    /// </summary>
    public static class PlcConverter
    {
        public static string Convert(string? input)
        {
            if (string.IsNullOrEmpty(input))
            {
                return string.Empty;
            }

            // 与原控制台逻辑一致：先把 ":=" 替换为制表符
            string replaced = input.Contains(":=")
                ? input.Replace(":=", "\t")
                : input;

            // 同时兼容 \r\n 与 \n 换行
            string[] lines = replaced.Split(
                new[] { "\r\n", "\n" },
                StringSplitOptions.None);

            var result = new StringBuilder();

            foreach (string rawLine in lines)
            {
                int semicolonIndex = rawLine.IndexOf(';');
                if (semicolonIndex < 0)
                {
                    // 没有分号的行（如纯注释行）跳过
                    continue;
                }

                string codePart = rawLine.Substring(0, semicolonIndex);

                // 按制表符拆分字段并去除首尾空白，再用逗号连接
                string[] fields = codePart.Split('\t');
                for (int i = 0; i < fields.Length; i++)
                {
                    fields[i] = fields[i].Trim();
                }

                string csvLine = string.Join(",", fields);

                // 分号前没有任何有效内容（如单独的 ";"）时跳过
                if (csvLine.Length == 0)
                {
                    continue;
                }

                result.AppendLine(csvLine);
            }

            return result.ToString();
        }
    }
}
