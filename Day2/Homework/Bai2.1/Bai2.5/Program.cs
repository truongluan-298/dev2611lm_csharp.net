using System.Text;

namespace Bai2._5
{
    internal class Program
    {
        /// <summary>
        /// Bài 2.5: nhập điểm quy đổi ra xếp loại, điểm trung bình, số lượng theo xếp loại
        /// </summary>
        /// <param name="args"></param>
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            var dsDiem = new StringBuilder();
            double[] demloai = new double[5];
            string[] tenLoai = ["Xuất sắc", "Giỏi", "Khá", "Trung bình", "Yếu"];
            Console.WriteLine("Nhập điểm(0-10) - nhấn q để kết thúc:");
            string? nhap;
            double tong = 0;
            int dem = 0;
            while (true)
            {
                double diem;
                nhap = Console.ReadLine();

                if (nhap == "q") break;

                if (!double.TryParse(nhap, out diem) || diem < 0 || diem > 10)
                {
                    Console.WriteLine("Số điểm phải nhập từ 0 đến 10, nhập lại:");
                    continue;
                }
                tong += diem;
                dem++;
                demloai[XepLoai(diem)]++;
                dsDiem.Append(nhap + ", ");
            }
            //Xóa dấu , dư
            if (dsDiem.Length >= 2) dsDiem.Length -= 2;

            Console.WriteLine($"Số điểm đã nhập: {dsDiem}");
            Console.WriteLine($"Điểm trung bình: {tong/dem}");
            for(int i = 0; i < 5; i++)
            {
                Console.WriteLine($"Số lượng xếp loại {tenLoai[i]} = {demloai[i]}");
            }
            int XepLoai(double diem) => diem switch
            {
                >= 9 => 0,
                >= 8 => 1,
                >= 6.5 => 2,
                >= 5 => 3,
                _ => 4
            };
        }
    }
}
