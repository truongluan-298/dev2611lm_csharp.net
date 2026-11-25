namespace Bai2._1
{
    internal class Program
    {
        /// <summary>
        /// Bài 2.1: Tính tổng hiệu tích thương 2 số thực, làm tròn 2 số thập phân
        /// </summary>
        /// <param name="a">Nhập số a</param>
        /// <param name="b">Nhập số b</param>
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;
            double a, b;
            Console.WriteLine("Nhập a:");
            while (!double.TryParse(Console.ReadLine(), out a))
                Console.WriteLine("Giá trị không hợp lệ, nhập lại:");
            Console.WriteLine("Nhập b:");
            while (!double.TryParse(Console.ReadLine(), out b))
                Console.WriteLine("Giá trị không hợp lệ, nhập lại:");
            Console.WriteLine($"a + b = {Math.Round(a + b, 2)}");
            Console.WriteLine($"a - b = {Math.Round(a - b, 2)}");
            Console.WriteLine($"a * b = {Math.Round(a * b, 2)}");
            if (b == 0)
                Console.WriteLine("Không thể chia cho 0");
            else
                Console.WriteLine($"a / b = {Math.Round(a / b, 2)}");
        }
    }
}
