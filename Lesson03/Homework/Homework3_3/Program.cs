using System.Threading.Channels;

Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.WriteLine(ToanHoc.Tong(1, 2, 4));
Console.WriteLine(ToanHoc.UocChungLonNhat(8, 28));
Console.WriteLine(ToanHoc.BoiChungNhoNhat(8, 12));
Console.WriteLine(ToanHoc.LaNguyenTo(8));
ToanHoc.Chia(7, 3, out int thuong, out int du);
Console.WriteLine($"7:3 = {thuong} dư {du}");
bool chia = ToanHoc.TryChia(7, 0, out double ketqua);
Console.WriteLine($"7: 0 = {(chia ? ketqua : "Không chia được cho 0")}");

public static class ToanHoc
{
    public static int Tong(params int[] so) => so.Sum();
    public static int UocChungLonNhat(int a, int b) => b != 0 ? UocChungLonNhat(b, a % b) : a;
    public static int BoiChungNhoNhat(int a, int b) => a == 0 || b == 0 ? 0 : Math.Abs(a / UocChungLonNhat(b, a) * b);
    public static bool LaNguyenTo(int n)
    {
        if (n < 2) return false;
        for (int i = 2; i <= Math.Sqrt(n); i++)
            if (n % i == 0) return false;
        return true;
    }
    public static void Chia(int a, int b, out int thuong, out int du)
    {
        if (b == 0)
            throw new DivideByZeroException();
        thuong = a / b;
        du = a % b;
    }
    public static bool TryChia(int a, int b, out double ketqua)
    {
        ketqua = b == 0 ? 0 : (double)a / b;
        return b != 0;
    }
}