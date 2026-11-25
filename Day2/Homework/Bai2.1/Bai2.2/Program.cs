using System.Globalization;

namespace Bai2._2
{
    internal class Program
    {
        /// <summary>
        /// Bài 2.2 Nhập thông tin nhân viên
        /// </summary>
        /// <param name="args"></param>
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            var vn = new CultureInfo("vi-VN");
            Console.WriteLine("Nhập mã số:");
            string? id = Console.ReadLine();

            Console.WriteLine("Nhập họ tên:");
            string? name = Console.ReadLine();
            Console.WriteLine("Nhập địa chỉ:");
            string? address = Console.ReadLine();
            Console.WriteLine("Nhập ngày sinh (dd/MM/yyyy): ");
            DateTime birthday;
            while (!DateTime.TryParseExact(Console.ReadLine(), "dd/MM/yyyy", vn, DateTimeStyles.None, out birthday))
                Console.WriteLine("Ngày sinh không hợp lệ, nhập lại:");

            double salary, bonus;
            Console.WriteLine("Nhập tiền lương:");
            while (!double.TryParse(Console.ReadLine(), NumberStyles.Float, vn, out salary) || salary < 0)
                Console.WriteLine("Nhập giá trị phải là số lớn hơn 0, nhập lại:");
            Console.WriteLine("Nhập tiền thưởng:");
            while (!double.TryParse(Console.ReadLine(), NumberStyles.Float, vn, out bonus) || bonus < 0)
                Console.WriteLine("Nhập giá trị phải là số lớn hơn 0, nhập lại:");
            Console.WriteLine("===== THÔNG TIN NHÂN VIÊN ====");
            Console.WriteLine($"{"ID",-10}|{"NAME",-20}|{"ADDRESS",-20}|{"BIRTH DAY",-15}|{"SALARY",-15}|{"BONUS",-15}|{"TOTAL",-15}");
            Console.WriteLine($"{id,-10}|{name,-20}|{address,-20}|{birthday, -15:dd/MM/yyyy}|{salary.ToString("N0", vn),-15}|{bonus.ToString("N0", vn),-15}|{(salary + bonus).ToString("N0", vn),-15}");
        }
    }
}
