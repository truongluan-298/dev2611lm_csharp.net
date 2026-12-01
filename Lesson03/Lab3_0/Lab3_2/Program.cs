using System.Globalization;

Console.OutputEncoding = System.Text.Encoding.UTF8;
CultureInfo.CurrentCulture = new CultureInfo("vi-VN");
var mt = new MayTinh();
Console.WriteLine(mt.Cong(1,2));
Console.WriteLine(mt.Cong(1.5, 2));
Console.WriteLine(mt.Cong(1, 2, 3));
mt.InKetQua(2.5,4);
var (thuong, du) = mt.Chia(17, 5);
Console.WriteLine($"17 chia 5 được {thuong} dư {du}");
var kq = mt.Chia(20, 6);
Console.WriteLine($"17 chia 5 được {kq.Thuong} dư {kq.Du}");
Nguoi? nguoi = null;
Console.WriteLine($"[{nguoi?.HoTen}]");
nguoi?.HoTen = "An";
Console.WriteLine(nguoi is null ? "nguoi vẫn null": nguoi.HoTen);
nguoi = new Nguoi();
nguoi?.HoTen = "An";
Console.WriteLine(nguoi?.HoTen);
public class MayTinh
{
    public int Cong(int a, int b) => a + b;
    public double Cong(double a, double b) => a + b;
    public int Cong(int a, int b, int c) => a + b + c;
    public void InKetQua(double a, double b)
    {
        Console.WriteLine($"{a} + {b} = {Cong(a, b)}");
    }
    public (int Thuong, int Du) Chia(int a, int b) => (a / b, a % b);
}
public class Nguoi
{
    public string HoTen { get; set; } = "";
}