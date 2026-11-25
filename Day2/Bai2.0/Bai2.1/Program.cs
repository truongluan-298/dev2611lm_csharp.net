using System.Globalization;

namespace Bai2._1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            var vn = new CultureInfo("vi-VN");
            var us = new CultureInfo("en-US");
            double gia = 12345454.23;
            DateTime luc = new DateTime(2026, 11, 23, 19, 13, 0);
            Console.WriteLine(string.Format(us, "N2 (en-US) : {0:N2}", gia));
            Console.WriteLine(string.Format(vn, "N2 (vi-VN) : {0:N2}", gia));
            Console.WriteLine(string.Format(vn, "C0 (vi-VN) : {0:C0}", gia));
            Console.WriteLine(string.Format(us, "P1 (en-US) : {0:P1}", 0.256));
            Console.WriteLine(string.Format(vn, "P1 (vi-VN) : {0:P1}", 0.256));
            Console.WriteLine($"{luc:dd/MM/yyyy HH:mm}");

            //căn lề
            string ten = "Luân";
            int tuoi = 34;
            Console.WriteLine($"[{ten,-10}]|[{tuoi,10}]");

            string raw = """
                Dòng 1
                Dòng 2 có "dấu nháy"
                """;
            Console.WriteLine(raw);
            Console.WriteLine("Kết quả hợp lệ (stdout)");
            Console.Error.WriteLine("có lỗi giả lập (stderr)");
        }
    }
}
