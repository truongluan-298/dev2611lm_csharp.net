namespace Bai2._6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;
            int soHang;
            Console.WriteLine("Nhập số hàng:");
            while (!int.TryParse(Console.ReadLine(), out soHang) || soHang < 0)
                Console.WriteLine("Nhập vào một số nguyên dương, nhập lại:");
            Console.WriteLine("In tam giác vuông:");
            for (int i = 1; i <= soHang; i++)
            {
                for (int j = 1; j <= i; j++)
                    Console.Write("* ");

                Console.WriteLine();
            }
            Console.WriteLine("In tam giác vuông ngược:");
            for (int i = soHang; i >= 1; i--)
            {
                for (int j = 1; j <= i; j++)
                    Console.Write("* ");

                Console.WriteLine();
            }
            Console.WriteLine("In tam giác cân:");
            for (int i = 1; i <= soHang; i++)
            {
                for (int j = 1; j <= soHang + i - 1; j++)
                    Console.Write(j >= soHang - i + 1 ? "* " : "  ");

                Console.WriteLine();
            }
        }
    }
}
