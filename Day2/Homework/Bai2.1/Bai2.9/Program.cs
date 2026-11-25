using System.Globalization;

namespace Bai2._9
{
    internal class Program
    {
        /// <summary>
        /// Bài 2.9: Nhập tiền gửi, lãi suất, số tháng gửi=> Tiền gốc, lãi hàng tháng và cuối kỳ
        /// </summary>
        /// <param name="tienGui">Tiền gửi</param>
        /// <param name="laiSuat">Lãi suất</param>
        /// <param name="soThang">Số tháng</param>
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;
            var vn = new CultureInfo("vi-VN");
            decimal tienGui;
            decimal laiSuat;
            int soThang;
            decimal tienLai = 0;
            Console.WriteLine("Nhập số tiền gửi:");
            while (!decimal.TryParse(Console.ReadLine(), NumberStyles.Float, vn, out tienGui) || tienGui < 0)
                Console.WriteLine("Nhập tiền gửi > 0, nhập lại:");
            Console.WriteLine("Nhập lãi suất:");
            while (!decimal.TryParse(Console.ReadLine(), NumberStyles.Float, vn, out laiSuat) || laiSuat < 0)
                Console.WriteLine("Nhập lãi suất > 0, nhập lại:");
            Console.WriteLine("Nhập số tháng gửi:");
            while (!int.TryParse(Console.ReadLine(), out soThang) || soThang < 0)
                Console.WriteLine("Nhập số tháng gửi > 0, nhập lại:");
            decimal laiSuatThang = (laiSuat / 12) / 100;

            Console.WriteLine($"{"Tháng", -20} | {"Tiền gốc + lãi",-20} | {"Tiền lãi tháng",-20}");
            for (int i = 1; i <= soThang; i++)
            {
                Console.WriteLine($"{i,-20} | {tienGui.ToString("C2", vn), -20} | {(tienGui * laiSuatThang).ToString("C2", vn), -20}");
                tienGui += tienGui * laiSuatThang;
                tienLai += tienGui * laiSuatThang;
            }
            Console.WriteLine($"Số dư cuối kỳ: {tienGui.ToString("C2", vn)}; tiền lãi cuối kỳ: {tienLai.ToString("C2", vn)}");
        }
    }
}
