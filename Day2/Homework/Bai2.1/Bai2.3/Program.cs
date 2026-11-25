using System.Globalization;

namespace Bai2._3
{
    internal class Program
    {
        /// <summary>
        /// Bài 2.3: Nhập tháng, năm in ra số ngày
        /// </summary>
        /// <param name="thang">Tháng</param>
        /// <param name="nam">Năm</param>
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            int nam,thang;
            Console.WriteLine("Nhập năm:");
            while (!int.TryParse(Console.ReadLine(), out nam))
                Console.WriteLine("Nhập vào năm là một số nguyên, nhập lại:");

            Console.WriteLine("Nhập tháng:");
            while (!int.TryParse(Console.ReadLine(), out thang) || thang < 1 || thang > 12)
                Console.WriteLine("Phải nhập tháng là số từ 1 đến 12, nhập lại");

            Console.WriteLine($"Tháng {thang}/{nam} có {SoNgay(thang,nam)} ngày");

            //Hàm kiểm tra năm nhuận
            bool Nhuan(int nam) => (nam % 4 == 0 && nam % 100 != 0) || (nam % 400 == 0);
            //Hàm tính số ngày của tháng
            int SoNgay(int thang, int nam) => thang switch
            {
                2 => Nhuan(nam) ? 29 : 28,
                4 or 6 or 9 or 11 => 30,
                _ => 31
            };
        }
    }
}
