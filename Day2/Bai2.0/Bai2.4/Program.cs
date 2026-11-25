using System.Text;

namespace Bai2._4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;
            string s = "   Xin chao .NET";
            Console.WriteLine($"[{s.Trim()}]");
            Console.WriteLine(s.Trim().Length);
            Console.WriteLine(s.Trim().ToUpper());
            Console.WriteLine("Xin chao".Substring(4, 4));
            string[] t = "An, Bình, Chi".Split(',');
            Console.WriteLine(t[1]);
            string r = s.Replace("Xin", "Chào");
            Console.WriteLine($"[{r}]");
            Console.WriteLine(string.IsNullOrWhiteSpace("    "));
            Console.WriteLine(s.Trim()[0]);
            var sb = new StringBuilder();
            for (int i = 1; i <= 3; i++)
            {
                sb.Append(i).Append(',');
            }
            Console.WriteLine(sb);
            string a = "an", b = "AN";
            Console.WriteLine(a==b);
            Console.WriteLine(string.Equals(a,b,StringComparison.OrdinalIgnoreCase));
            Console.WriteLine(string.Compare("a", "b", StringComparison.Ordinal) < 0);
            Console.WriteLine("\n Nhập họ tên:");
            string?raw = Console.ReadLine();
            if(string.IsNullOrWhiteSpace(raw))
            {
                Console.WriteLine("Họ tên rỗng.");
                return;
            }    
            //1. Tách từ
            string[] tu = raw.Split(" ", StringSplitOptions.RemoveEmptyEntries);
            var ten = new StringBuilder();
            foreach (var w in tu)
            {
                // 2.Viết hoa chữ cái đầu, các chữ sau viết thường
                ten.Append(char.ToUpper(w[0])).Append(w[1..].ToLower()).Append(' ');
            }
            //3. Xóa dấu cách thừa ở cuối
            string chuan = ten.ToString().TrimEnd();
            Console.WriteLine($"Họ tên chuẩn hóa {chuan}");
            Console.WriteLine($"Số từ {tu.Length}, độ dài: {chuan.Length}");
        }
    }
}