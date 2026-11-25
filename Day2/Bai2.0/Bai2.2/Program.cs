using System.Globalization;

namespace Bai2._2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            var vn = new CultureInfo("vi-VN");
            Console.WriteLine("Nhập một số nguyên:");
            string? s = Console.ReadLine();
            if (int.TryParse(s, out int n))
                Console.WriteLine($"Bình phương: {n*n}");
            else
                Console.WriteLine("Giá trị không hợp lệ");
            try
            {
                int a = int.Parse("12x");
                Console.WriteLine(a);
            }
            catch (FormatException ex)
            {

                Console.WriteLine($"Pasre ném lỗi: {ex.GetType().Name}");
            }

            Console.WriteLine(Inv(double.Parse("3,5", vn)));
            string Inv(double v) => v.ToString(CultureInfo.InvariantCulture);
            Console.WriteLine("Nhấn một phím để tiếp tục:");
            ConsoleKeyInfo phim = Console.ReadKey(intercept:true);

            Console.WriteLine($"\n Bạn nhấn:{phim.Key}, {phim.KeyChar}, {phim.Modifiers}");

            Console.WriteLine($"Convert.ToInt32(4.45) = {Math.Round(4.45,MidpointRounding.AwayFromZero)}");
            Console.WriteLine($"Convert.ToInt32(4.5) = {Math.Round(4.5, MidpointRounding.ToZero)}");
        }
    }
}
