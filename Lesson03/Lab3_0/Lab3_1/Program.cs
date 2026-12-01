using System.Globalization;

Console.OutputEncoding = System.Text.Encoding.UTF8;
CultureInfo.CurrentCulture = new CultureInfo("vi-VN");
var sp = new SanPham { Ma = "SP01", Ten = "   Chuột không dây   ", Gia = 250_000m };

Console.WriteLine($"Mã: {sp.Ma}");
Console.WriteLine($"Tên: {sp.Ten}");
Console.WriteLine($"Giá: {sp.Gia:N0}");
Console.WriteLine($"Có giá? {sp?.Gia}");
Console.WriteLine($"Ngày tạo: {sp.NgayTao:dd/MM/yyyy}");
sp.TangSoLuong(5);
sp.TangSoLuong(-3);
Console.WriteLine($"Số lượng: {sp.SoLuong}");
sp.Ten = "  Bàn phím cơ  ";
Console.WriteLine($"Tên mới:{sp.Ten}");
public class SanPham
{
    public required string Ma { get; init; }
    public string Ten { get; set => field = value.Trim(); } = "";
    public decimal Gia { get; set; }
    public int SoLuong { get; private set; }
    public DateTime NgayTao { get; } = DateTime.Now;
    public bool CoGia => Gia > 0;
    public void TangSoLuong(int n)
    {
        if (n > 0) SoLuong += n;
    }
}