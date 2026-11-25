namespace Bai2._8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;
            int n;
            Console.WriteLine("Nhập số n:");
            while (!int.TryParse(Console.ReadLine(), out n) || n < 0 || n >9)
                Console.WriteLine("Nhập vào một số từ 1 đến 9, nhập lại:");
            for (int i = 1; i <= n; i++)
            {
                // In khoảng trắng
                for (int j = 1; j <= n - i; j++)
                {
                    Console.Write("  ");
                }

                // Nửa bên trái và đỉnh
                for (int j = 0; j < i; j++)
                {
                    Console.Write(((i + j) % 10) + " ");
                }

                // Nửa bên phải
                for (int j = i - 2; j >= 0; j--)
                {
                    Console.Write(((i + j) % 10) + " ");
                }

                Console.WriteLine();
            }
        }
    }
}
