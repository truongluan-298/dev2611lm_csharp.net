namespace Bai2._11
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;
            string? doanVan;
            Console.WriteLine("Nhập vào đoạn văn bản:");
            doanVan = Console.ReadLine();
            string[]? tu = doanVan?.Split(' ');
            int chuHoa = 0, chuThuong = 0, chuSo = 0, khoangTrang = 0, kyTuKhac = 0;
            string tuDaiNhat = "";
            int doDai = 0;
            foreach (var chu in doanVan??"")
            {
                switch (chu)
                {
                    case char c when char.IsUpper(c): chuHoa++; break;
                    case char c when char.IsLower(c): chuThuong++; break;
                    case char c when char.IsDigit(c): chuSo++; break;
                    case char c when char.IsWhiteSpace(c): khoangTrang++; break;
                    default: kyTuKhac++; break;
                }
            }
            foreach (var item in tu??Array.Empty<string>())
            {
                if(doDai < item.Length)
                {
                    doDai = item.Length;
                    tuDaiNhat = item;
                }    
            }
            Console.WriteLine($"Số ký tự: {doanVan?.Length}");
            Console.WriteLine($"Số từ {tu?.Length}");
            Console.WriteLine($"Chữ hoa: {chuHoa}");
            Console.WriteLine($"Chữ thường: {chuThuong}");
            Console.WriteLine($"Chữ số: {chuSo}");
            Console.WriteLine($"Khoảng trắng: {khoangTrang}");
            Console.WriteLine($"Kỹ tự khác: {kyTuKhac}");
            Console.WriteLine($"Từ dài nhất: {tuDaiNhat}");
        }
    }
}
