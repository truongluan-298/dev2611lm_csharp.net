using System.Globalization;

namespace Lab3_0
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            CultureInfo.CurrentCulture = new CultureInfo("vi-VN");

            HocVien hv1 = new HocVien();
            var hv2 = new HocVien();
            HocVien hv3 = new();
            var hv4 = new HocVien { Ma = "HV01", HoTen = "Trương Luân", Diem = 9.5 };
            hv1.Ma = "HV00";
            hv1.HoTen = "Chưa đặt tên";
            Console.WriteLine(hv1);
            Console.WriteLine(hv4);
            Console.WriteLine($"Xếp loại của {hv4.HoTen}:{hv4.XepLoai()}");

            var hv5 = hv4;
            hv5.HoTen = "Trần Bình";
            Console.WriteLine($"hv4.HoTen = {hv4.HoTen}");
            Console.WriteLine($"hv2 == hv3 ? {hv2 == hv3}");
            try
            {
                hv4.Diem = 11;
            }
            catch (ArgumentOutOfRangeException Ex)
            {

                Console.WriteLine($"Lỗi: tham số {Ex.ParamName} không hợp lệ");
            }
            HocVien? hvNull = null;
            Console.WriteLine($"[{hvNull?.HoTen}]");
        }
    }
}
