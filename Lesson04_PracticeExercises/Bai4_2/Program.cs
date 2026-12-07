
using System.Globalization;
using System.Threading.Tasks.Sources;
Console.OutputEncoding = System.Text.Encoding.UTF8;
CultureInfo.CurrentCulture = new CultureInfo("vi-VN");

HinhHoc[] dsHinh =
    {
        new HinhTron(20),
        new HinhChuNhat(20,30),
        new HinhTamGiac(6,7,9),
        new HinhTron(12),
        new HinhChuNhat(12,14),
        new HinhTamGiac(10,12,14)
    };
// Tìm hình có diện tích nhỏ nhất
HinhHoc min = dsHinh[0];

// Tìm hình có diện tích lớn nhất
HinhHoc max = dsHinh[0];

foreach (HinhHoc h in dsHinh)
{
    if (h.DienTich() < min.DienTich())
        min = h;

    if (h.DienTich() > max.DienTich())
        max = h;
}

Console.WriteLine("Hình có diện tích nhỏ nhất:");
min.HienThi();

Console.WriteLine("\nHình có diện tích lớn nhất:");
max.HienThi();

// Sắp xếp giảm dần theo diện tích
Array.Sort(dsHinh);

Console.WriteLine("\nDanh sách hình sau khi sắp xếp giảm dần:");

foreach (HinhHoc h in dsHinh)
{
    h.HienThi();
}

public abstract class HinhHoc : IComparable<HinhHoc>
{
    public string Ten { get; set; }

    protected HinhHoc(string ten)
    {
        Ten = ten;
    }

    public abstract double ChuVi();

    public abstract double DienTich();

    public virtual void HienThi()
    {
        Console.WriteLine($"-Tên hình: {Ten} -Chu vi: {ChuVi():F2} -Diện tích: {DienTich():F2}");
    }
    public int CompareTo(HinhHoc? other)
    {
        if (other == null)
            return -1;

        return other.DienTich().CompareTo(this.DienTich());
    }
}
public class HinhTron : HinhHoc
{
    public double BanKinh { get; set; }
    public HinhTron(double banKinh) : base("Hình tròn")
    {
        BanKinh = banKinh;
    }
    public override double ChuVi() => 2 * Math.PI * BanKinh;
    public override double DienTich() => Math.PI * BanKinh * BanKinh;
}
public class HinhChuNhat : HinhHoc
{
    public double ChieuDai { get; set; }
    public double ChieuRong { get; set; }
    public HinhChuNhat(double chieuDai, double chieuRong) : base("Hình chữ nhật")
    {
        (ChieuDai, ChieuRong) = (chieuDai, chieuRong);
    }
    public override double ChuVi() => 2 * (ChieuDai + ChieuRong);
    public override double DienTich() => ChieuDai * ChieuRong;
}
public class HinhTamGiac : HinhHoc
{
    public double CanhA { get; set; }
    public double CanhB { get; set; }
    public double CanhC { get; set; }
    public HinhTamGiac(double canhA, double canhB, double canhC) : base("Hình tam giác")
    {
        // Kiểm tra cạnh phải lớn hơn 0
        if (canhA <= 0 || canhB <= 0 || canhC <= 0)
            throw new ArgumentException("Các cạnh phải lớn hơn 0");

        // Kiểm tra điều kiện tạo thành tam giác
        if (canhA + canhB <= canhC || canhA + canhC <= canhB || canhB + canhC <= canhA)
            throw new ArgumentException("Ba cạnh không tạo thành tam giác");
        (CanhA, CanhB, CanhC) = (canhA, canhB, canhC);
    }
    public override double ChuVi() => CanhA + CanhB + CanhC;
    public override double DienTich()
    {
        double p = ChuVi() / 2;

        return Math.Sqrt(
            p * (p - CanhA) * (p - CanhB) * (p - CanhC)
        );
    }
}