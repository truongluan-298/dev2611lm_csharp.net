
using System.Globalization;
using System.Threading.Tasks.Sources;
Console.OutputEncoding = System.Text.Encoding.UTF8;
CultureInfo.CurrentCulture = new CultureInfo("vi-VN");

List<NhanVien> danhSach = new()
    {
        new NhanVienCoDinh("NV001","Lưu Bị",4_000_000m, 3_000_000m),
        new NhanVienTheoGio("NV002", "Quan Vũ", 50_000m, 200),
        new NhanVienThucTap("NV003", "Trương Phi", 4_000_000m)
    };
decimal tongLuong = 0;
decimal luongCaoNhat = 0;
NhanVien? nv_luongCaoNhat = null;
foreach (var nv in danhSach)
{
    decimal luong = nv.TinhLuong();
    if (nv is NhanVienCoDinh)
        Console.WriteLine($"{nv.MaNV,-10} {nv.HoTen,-15} {"Cố định",-15}{luong:C0}");
    else if(nv is NhanVienTheoGio)
        Console.WriteLine($"{nv.MaNV,-10} {nv.HoTen,-15} {"Theo giờ",-15}{luong:C0}");
    else 
        Console.WriteLine($"{nv.MaNV,-10} {nv.HoTen,-15} {"Thực tập",-15}{luong:C0}");
    tongLuong += luong;
    if(luong>luongCaoNhat)
    {
        luongCaoNhat = luong;
        nv_luongCaoNhat = nv;
    }    
}
Console.WriteLine($"Tổng quỹ lương:{ tongLuong:C0}");
Console.WriteLine($"Cao nhât:{nv_luongCaoNhat?.HoTen}");

public abstract class NhanVien
{
    public string MaNV { get; set; } = "";
    public string HoTen { get; set; } = "";
    protected NhanVien(string maNV, string hoTen)
    {
        MaNV = maNV;
        HoTen = hoTen;
    }
    public abstract decimal TinhLuong();
}
public class NhanVienCoDinh : NhanVien
{
    public decimal LuongCoBan { get; set; }
    public decimal PhuCap { get; set; }
    public NhanVienCoDinh(string maNV, string hoTen, decimal luongCoBan, decimal phuCap) : base(maNV, hoTen)
    {
        (LuongCoBan, PhuCap) = (luongCoBan, phuCap);
    }
    public override decimal TinhLuong() => LuongCoBan + PhuCap;
}
public class NhanVienTheoGio : NhanVien
{
    public decimal GioCong { get; set; }
    public decimal DonGia { get; set; }
    public NhanVienTheoGio(string maNV, string hoTen, decimal gioCong, decimal donGia) : base(maNV, hoTen)
    {
        (GioCong, DonGia) = (gioCong, donGia);
    }
    public override decimal TinhLuong() => GioCong > 160 ? GioCong * DonGia + (GioCong - 160) * DonGia * 1.5m : GioCong * DonGia;
}
public class NhanVienThucTap : NhanVien
{
    public decimal LuongCoBan { get; set; } = 4_000_000;
    public NhanVienThucTap(string maNV, string hoTen, decimal luongCoBan) : base(maNV, hoTen)
    {
        LuongCoBan = luongCoBan;
    }
    public override decimal TinhLuong() => LuongCoBan;
}