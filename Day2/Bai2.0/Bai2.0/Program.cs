using System.Globalization;
using System.Runtime.Intrinsics.Arm;

namespace Bai2._0
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            var vn = new CultureInfo("vi-VN");
            Console.WriteLine("Nhập mã số:");
            string? id = Console.ReadLine();

            Console.WriteLine("Nhập họ tên:");
            string? name = Console.ReadLine();

            Console.WriteLine("Nhập ngày sinh (dd/MM/yyyy): ");
            DateTime birthday;
            while (!DateTime.TryParseExact(Console.ReadLine(),"dd/MM/yyyy", vn, DateTimeStyles.None, out birthday))
                Console.WriteLine("Ngày sinh không hợp lệ, nhập lại:");
            double mark1 = NhapDiem("Nhập điểm môn 1: ");
            double mark2 = NhapDiem("Nhập điểm môn 2: ");
            double mark3 = NhapDiem("Nhập điểm môn 3: ");

            double average = (mark1 + mark2 + mark3) / 3;

            Console.WriteLine("\n === THÔNG TIN SINH VIÊN ===");
            Console.WriteLine($"Mã số :{id}");
            Console.WriteLine($"Họ và tên :{name}");
            Console.WriteLine($"Ngày sinh : {birthday:dd/MM/yyyy}");
            Console.WriteLine($"Điểm 1 :{Dp(mark1)}, Điểm 2: {Dp(mark2)}, Điểm 3: {Dp(mark3)}");
            Console.WriteLine($"Điểm trung bình :{average}");

            double NhapDiem(string loiNhac)
            {
                Console.WriteLine(loiNhac);
                double d;
                while (!double.TryParse(Console.ReadLine(), NumberStyles.Float, vn, out d) || d < 0 || d > 10)
                    Console.WriteLine("Điểm phải là số từ 0 đến 10, nhập lại:");
                return d;
            }
            string Dp(double x) => x.ToString("F2", vn);
        }
    }
}
