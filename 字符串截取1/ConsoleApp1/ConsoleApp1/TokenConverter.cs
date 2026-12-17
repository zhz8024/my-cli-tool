using System.Text;

namespace ConsoleApp1;

/// <summary>
/// 从 PLC 赋值文本中提取“信号地址 / 描述”映射。
/// 逻辑与原控制台 Program.cs 保持一致：
/// 1) “:=”替换为制表符；
/// 2) 以 // 开头的注释行，用下一行第一个“]”前的地址回填注释；
/// 3) 非注释行去掉行内 // 之后的内容；
/// 4) 去掉行尾分号；以 M 开头的行交换前两列；
/// 5) 每行按制表符拆分，取前两列作为 name/address。
/// </summary>
public static class TokenConverter
{
    public static (string Text, List<Person> Persons) Convert(string? raw)
    {
        string str = (raw ?? string.Empty).Replace(":=", "\t");

        // 统一换行，兼容 \r\n、\n、\r
        string[] parts = str.Replace("\r\n", "\n").Replace('\r', '\n').Split('\n');

        // 注释地址回填 + 行内注释剥离
        for (int i = 0; i < parts.Length; i++)
        {
            if (parts[i].StartsWith("//"))
            {
                if (i + 1 < parts.Length)
                {
                    int intTemp = parts[i + 1].IndexOf("\t");
                    if (intTemp != -1)
                    {
                        string temp2 = parts[i + 1].Substring(0, intTemp);
                        int intTemp1 = temp2.IndexOf("]");
                        string temp3 = temp2.Substring(0, intTemp1 + 1);
                        string temp4 = temp3 + "\t";
                        parts[i] = parts[i].Replace("//", temp4);
                    }
                }
            }
            else
            {
                int index = parts[i].IndexOf("//");
                if (index != -1)
                {
                    parts[i] = parts[i].Substring(0, index);
                }
            }
        }

        // 去分号 + M 开头行交换前两列
        for (int j = 0; j < parts.Length; j++)
        {
            if (parts[j].EndsWith(";"))
            {
                parts[j] = parts[j].Substring(0, parts[j].Length - 1);
            }

            if (parts[j].StartsWith("M"))
            {
                string[] temp = parts[j].Split('\t');
                if (temp.Length > 1)
                {
                    parts[j] = temp[1] + "\t" + temp[0];
                }
            }
        }

        List<Person> persons = new List<Person>();
        StringBuilder sb = new StringBuilder();

        foreach (string part in parts)
        {
            sb.AppendLine(part);

            string[] strings = part.Split('\t');
            if (strings.Length > 1)
            {
                persons.Add(new Person(strings[0], strings[1]));
            }
        }

        return (sb.ToString(), persons);
    }
}

/// <summary>
/// 导出 Excel 时使用的记录类型，属性名与原程序保持一致（name/address）。
/// </summary>
public class Person
{
    public string name { get; set; }

    public string address { get; set; }

    public Person(string name, string address)
    {
        this.name = name;
        this.address = address;
    }
}
