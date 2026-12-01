using System.Globalization;

Console.OutputEncoding = System.Text.Encoding.UTF8;
CultureInfo.CurrentCulture = new CultureInfo("vi-VN");

var A = new Diem2D(0, 0);
var B = new Diem2D(4, 0);
var C = new Diem2D(0, 3);
Console.WriteLine(Diem2D.LaTamGiac(A, B, C)? $"Diện tích tam giác là: {Diem2D.DienTich(A, B, C):N2}; Chu vi tam giác là: {Diem2D.ChuVi(A, B, C):N2}"
    : "Ba điểm không tạo thành tam giác!");

public readonly record struct Diem2D(double X, double Y)
{
    public static Diem2D operator +(Diem2D a, Diem2D b)
       => new(a.X + b.X, a.Y + b.Y);
    public static Diem2D operator -(Diem2D a, Diem2D b)
        => new(a.X - b.X, a.Y - b.Y);
    public double KhoangCach(in Diem2D khac)
        => Math.Sqrt(Math.Pow(X - khac.X, 2) + Math.Pow(Y - khac.Y, 2));
    public Diem2D TrungDiem(in Diem2D khac)
        => new((X + khac.X) / 2, (Y + khac.Y) / 2);
    public double DoDai => Math.Sqrt(X * X + Y * Y);
    public static double ChuVi(Diem2D A, Diem2D B, Diem2D C)
    => A.KhoangCach(B) + B.KhoangCach(C) + C.KhoangCach(A);
    public static double DienTich(Diem2D A, Diem2D B, Diem2D C)
    {
        double a = B.KhoangCach(C);
        double b = A.KhoangCach(C);
        double c = A.KhoangCach(B);
        double s = (a + b + c) / 2;

        return Math.Sqrt(s * (s - a) * (s - b) * (s - c));
    }
    public static bool LaTamGiac(Diem2D A, Diem2D B, Diem2D C)
    => A.KhoangCach(B) + B.KhoangCach(C) > C.KhoangCach(A)
    && A.KhoangCach(B) + C.KhoangCach(A) > B.KhoangCach(C)
    && B.KhoangCach(C) + C.KhoangCach(A) > A.KhoangCach(B);
}