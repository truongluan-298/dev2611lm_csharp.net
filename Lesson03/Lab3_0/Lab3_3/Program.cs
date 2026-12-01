using System.Globalization;

Console.OutputEncoding = System.Text.Encoding.UTF8;
CultureInfo.CurrentCulture = new CultureInfo("vi-VN");
var tk = new TaiKhoan { SoTk = "0123456789" };
tk.NapTien(1_000_000m);
bool ok1 = tk.RutTien(300_000m);
bool ok2 = tk.RutTien(2_000_000m);
bool ok3 = tk.NapTien(-300_000m);
Console.WriteLine($"Rút 300.000:{ok1}; rut 2.000.000: {ok2}; nap -300.000: {ok3}");
Console.WriteLine($"Số dư: {tk.SoDu:N0} đ");
NhatKy.Ghi("Kết thúc chương trình");
public class TaiKhoan
{
    public required string SoTk {  get; init; }
    public decimal SoDu { get; private set; }
    public bool NapTien(decimal tien)
    {
        if (tien <= 0) return false;
        SoDu += tien;
        NhatKy.Ghi($"Nạp {tien:N0}");
        return true;
    }
    public bool RutTien(decimal tien)
    {
        if (tien <= 0 || tien > SoDu) return false;
        SoDu -= tien;
        NhatKy.Ghi($"Rút {tien:N0}");
        return true;
    }
}
file class NhatKy
{
    public static void Ghi(string s) => Console.WriteLine($"[LOG] {s}");
}