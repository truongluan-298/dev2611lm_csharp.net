using System.Globalization;

Console.OutputEncoding = System.Text.Encoding.UTF8;
CultureInfo.CurrentCulture = new CultureInfo("vi-VN");
var m = new MayTinh();
Console.WriteLine(m.Cong(1,2));
Console.WriteLine(m.Cong(1.5, 2.5));
Console.WriteLine(m.Cong(1, 2, 3));
Console.WriteLine(m.Cong("a", "b"));
Console.WriteLine(m.Cong(1, 2.5));
var a = new SanPham("Bút");
var b = new SanPham("Vở", 10_000m, 5);
Console.WriteLine(a);
Console.WriteLine(b);
public class MayTinh
{
    public int Cong(int a, int b) => a + b;
    public double Cong(double a, double b) => a + b;
    public int Cong(int a, int b, int c) => a + b + c;
    public string Cong(string a, string b) => a + b;
}
public class SanPham
{
    public string Ten {  get;  }
    public decimal Gia { get; }
    public int SoLuong { get; }
    public SanPham(string ten) : this(ten, 0m) { }
    public SanPham(string ten, decimal gia) : this(ten, gia, 1) { }
    public SanPham(string ten, decimal gia, int soLuong)
    {
        (Ten, Gia, SoLuong) = (ten, gia, soLuong);
    }
    public override string ToString() => $"{Ten} : {Gia:N0} đ x {SoLuong}";
}