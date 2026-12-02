Console.OutputEncoding = System.Text.Encoding.UTF8;
var a = new PhanSo(1, 2);
var b = new PhanSo(1, 3);
Console.WriteLine($"{a} + {b} = {a + b}");
Console.WriteLine($"{a} - {b} = {a - b}");
Console.WriteLine($"{a} * {b} = {a * b}");
Console.WriteLine($"{a} / {b} = {a / b}");

Console.WriteLine($"{a} > {b} ? {a > b}");
Console.WriteLine($"{a} < {b} ? {a < b}");
Console.WriteLine($"{a} >= {b} ? {a >= b}");
Console.WriteLine($"{a} <= {b} ? {a <= b}");

Console.WriteLine($"2/4 == 1/2 ? {new PhanSo(2, 4) == a}");
Console.WriteLine($"a == b ? {a == b}");
Console.WriteLine(new PhanSo(1, -2));
Console.WriteLine(new PhanSo(2, 4) + new PhanSo(2, 4));

try
{
    _ = new PhanSo(1, 0);
}
catch (ArgumentException ex)
{

    Console.WriteLine($"Lỗi: tham số {ex.ParamName}");
}

PhanSo[] ds = new PhanSo[3];

// Nhập 3 phân số
for (int i = 0; i < 3; i++)
{
    Console.Write($"Nhập phân số thứ {i + 1} (tu/mau): ");

    while (!PhanSo.TryParse(Console.ReadLine()??"", out ds[i]))
    {
        Console.Write("Phân số không hợp lệ, nhập lại: ");
    }
}

// Tìm phân số lớn nhất
PhanSo max = ds[0];

// Tính tổng
PhanSo tong = ds[0];

for (int i = 1; i < 3; i++)
{
    if (ds[i] > max)
        max = ds[i];

    tong = tong + ds[i];
}

// Xuất kết quả
Console.WriteLine($"Phân số lớn nhất: {max}");
Console.WriteLine($"Tổng 3 phân số: {tong}");

public readonly record struct PhanSo
{
    public int Tu { get; }
    public int Mau { get; }
    public PhanSo(int tu, int mau)
    {
        if (mau == 0) throw new ArgumentException("Mẫu số phải khác 0", nameof(mau));
        int g = UocChungLonNhat(Math.Abs(tu), Math.Abs(mau));
        if (mau < 0) { tu = -tu; mau = -mau; }
        Tu = tu / g;
        Mau = mau / g;
    }
    public static PhanSo operator +(PhanSo x, PhanSo y) => new(x.Tu * y.Mau + y.Tu * x.Mau, x.Mau * y.Mau);
    public static PhanSo operator -(PhanSo x, PhanSo y) => new(x.Tu * y.Mau - y.Tu * x.Mau, x.Mau * y.Mau);
    public static PhanSo operator *(PhanSo x, PhanSo y) => new(x.Tu * y.Tu, x.Mau * y.Mau);
    public static PhanSo operator /(PhanSo x, PhanSo y) => new(x.Tu * y.Mau, x.Mau * y.Tu);
    public static bool operator >(PhanSo x, PhanSo y) => (long)x.Tu * y.Mau > (long)y.Tu * x.Mau;

    public static bool operator <(PhanSo x, PhanSo y) => (long)x.Tu * y.Mau < (long)y.Tu * x.Mau;

    public static bool operator >=(PhanSo x, PhanSo y) => (long)x.Tu * y.Mau >= (long)y.Tu * x.Mau;

    public static bool operator <=(PhanSo x, PhanSo y) => (long)x.Tu * y.Mau <= (long)y.Tu * x.Mau;
    public static explicit operator double(PhanSo p) => checked((double)(p.Tu / p.Mau));
    public static bool TryParse(string s, out PhanSo ketQua)
    {
        ketQua = default;

        if (string.IsNullOrWhiteSpace(s))
            return false;

        string[] parts = s.Split('/');

        if (parts.Length != 2)
            return false;

        if (!int.TryParse(parts[0].Trim(), out int tu))
            return false;

        if (!int.TryParse(parts[1].Trim(), out int mau))
            return false;

        if (mau == 0)
            return false;

        ketQua = new PhanSo(tu, mau);
        return true;
    }
    public override string ToString() => Mau == 1 ? $"{Tu}" : $"{Tu}/{Mau}";
    private static int UocChungLonNhat(int a, int b)
    {
        while (b != 0)
            (a, b) = (b, a % b);
        return a;
    }
}