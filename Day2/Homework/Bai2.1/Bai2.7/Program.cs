using System.Globalization;

namespace Bai2._7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;
            int a,b,c;
            a = NhapCanh("Nhập cạnh a:");
            b = NhapCanh("Nhập cạnh b:");
            c = NhapCanh("Nhập cạnh c:");

            Console.WriteLine(PhanLoaiTamGiac(a,b,c));

            string PhanLoaiTamGiac(int a, int b, int c) => (a, b, c) switch
            {
                ( <= 0, _, _) or (_, <= 0, _) or (_, _, <= 0) => "Không phải tam giác",
                var (x, y, z) when x + y <= z || x + z <= y || y + z <= x => "Không phải tam giác",
                var (x, y, z) when x == y && y == z => "Tam giác đều",
                var (x, y, z) when (x * x + y * y == z * z || x * x + z * z == y * y || y * y + z * z == x * x) && (x == y || x == z || y == z) => "Tam giác vuông cân", // không sảy ra đối với a,b,c nguyên
                var (x, y, z) when x * x + y * y == z * z || x * x + z * z == y * y || y * y + z * z == x * x => "Tam giác vuông",
                var (x, y, z) when x == y || x == z || y == z => "Tam giác cân",
                _ => "Tam giác thường"
            };

            int NhapCanh(string loiNhac)
            {
                Console.WriteLine(loiNhac);
                int d;
                while (!int.TryParse(Console.ReadLine(), out d))
                    Console.WriteLine("Nhập vào một số nguyên dương, nhập lại:");
                return d;
            }
        }
    }
}
