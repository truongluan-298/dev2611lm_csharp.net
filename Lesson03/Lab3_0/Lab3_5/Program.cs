using System.Threading.Channels;

Console.OutputEncoding = System.Text.Encoding.UTF8;
_ = new DemHocVien("An");
_ = new DemHocVien("Binh");

DemHocVien.InSoLuong();
Console.WriteLine("Trước khi dùng cấu hình");
//Console.WriteLine(CauHinh.TenApp);
//Console.WriteLine(CauHinh.TenApp);
//Console.WriteLine($"Đã khơi động:{CauHinh.KhoiDong <= DateTime.Now}");
public class DemHocVien
{
    public static int SoLuong { get; private set; }
    public string Ten { get; }
    public DemHocVien(string ten)
    {
        this.Ten = ten;
        SoLuong++;
    }
    public static void InSoLuong() => Console.WriteLine($"InSoLuong: {SoLuong}");
}
public static class CauHinh
{
    public static readonly string TenApp;
    public static readonly DateTime KhoiDong;
    static CauHinh()
    {
        Console.WriteLine("[constructor tĩnh đã chạy]");
        TenApp = "QuanLyHocVien";
        KhoiDong = DateTime.Now;
    }
}