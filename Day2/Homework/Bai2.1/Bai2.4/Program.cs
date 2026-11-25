using System.Text;

namespace Bai2._4
{
    internal class Program
    {
        /// <summary>
        /// Bài 2.4 Nhập giây quy đổi ra Ngày giờ:phút:giây
        /// </summary>
        /// <param name="args"></param>
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            int giay;
            Console.WriteLine("Nhập giây:");
            while (!int.TryParse(Console.ReadLine(), out giay)|| giay < 0)
                Console.WriteLine("Nhập vào một số nguyên dương, nhập lại:");
            Console.WriteLine($"{giay} giây = {giay/ 86400 :D2} ngày {giay % 86400/3600:D2}:{giay % 3600 / 60:D2}:{giay % 60:D2}");
        }
    }
}
