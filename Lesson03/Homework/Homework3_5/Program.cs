using System.Globalization;

Console.OutputEncoding = System.Text.Encoding.UTF8;
CultureInfo.CurrentCulture = new CultureInfo("vi-VN");
var nv1 = new NhanVien("NV001","Lưu Bị", 10_000_000, 3.5, NhanVien.ChucVu.GiamDoc);
var nv2 = new NhanVien("NV002", "Quan Vũ", 8_000_000, 2.5, NhanVien.ChucVu.TruongPhong);
var nv3 = new NhanVien("NV003", "Trương Phi", 5_000_000, 1.5, NhanVien.ChucVu.NhanVien);
Console.WriteLine($"Số lượng nhân viên: {NhanVien.SoLuong:N0}");
Console.WriteLine($"{"Mã NV",-10}|{"Họ tên",-20}|{"Lương cơ bản",-15}|{"Hệ số",-15}|{"Phụ cấp",-15}|{"Lương thực nhận"}");
Console.WriteLine(nv1.ToString());
Console.WriteLine(nv2.ToString());
Console.WriteLine(nv3.ToString());
Console.WriteLine($"Tổng lương: {NhanVien.TongLuong(nv1, nv2, nv3):C0}");
public class NhanVien
{
    public NhanVien() : this("NV001", "Lưu Bị") { }
    public NhanVien(string ma, string hoTen) : this(ma, hoTen, 0, 0, ChucVu.NhanVien) { }
    public NhanVien(string ma, string hoTen, double luongCoBan, double heSo, ChucVu chuVu)
    {
        this.Ma = ma;
        this.HoTen = hoTen;
        this.LuongCoBan = luongCoBan;
        this.HeSo = heSo;
        this.TenChucVu = chuVu;
        SoLuong++;
    }
    public string Ma { get; set; } = "";
    public string HoTen { get; set => field = value.Trim(); } = "";
    public double LuongCoBan { get; set => field = value > 0 ? value : 0; } = 0;
    public double HeSo { get; set => field = value > 0 ? value : 1; } = 1;
    public ChucVu TenChucVu { get; set; }
    public static int SoLuong { get; private set; }
    public double Luong => LuongCoBan * HeSo + PhuCap();
    public static double TongLuong(params NhanVien[] ds) => ds.Sum(nv => nv.Luong);
    public override string ToString() => $"{Ma,-10}|{HoTen,-20}|{LuongCoBan,-15:C0}|{HeSo,-15}|{PhuCap(),-15:C0}|{Luong:C0}";
    public double PhuCap() => TenChucVu switch
    {
        ChucVu.NhanVien => 500_000,
        ChucVu.TruongPhong => 1_500_000,
        ChucVu.GiamDoc => 3_000_000,
        _ => 0
    };
    public enum ChucVu { NhanVien = 1, TruongPhong, GiamDoc }

}