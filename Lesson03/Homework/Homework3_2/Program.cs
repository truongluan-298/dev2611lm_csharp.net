using System.Threading.Channels;

Console.OutputEncoding = System.Text.Encoding.UTF8;
var sv1 = new SinhVien { Ma = "SV001", HoTen = "Lưu Bị", NgaySinh = new DateTime(1945, 9, 2), Diem = 9 };
var sv2 = new SinhVien { Ma = "SV002", HoTen = "Tào Tháo", NgaySinh = new DateTime(1954, 5, 7), Diem = 7 };
var sv3 = new SinhVien { Ma = "SV003", HoTen = "Tôn Quyền", NgaySinh = new DateTime(1975, 4, 30), Diem = 5 };
Console.WriteLine($"{"Mã số",- 10}|{"Họ tên",-20}|{"Ngày sinh",-15}|{"Điểm",-10}|{"Xếp loại"}");
Console.WriteLine($"{sv1.Ma,-10}|{sv1.HoTen,-20}|{sv1.NgaySinh,-15:dd/MM/yyyy}|{sv1.Diem,-10}|{sv1.XepLoai()}");
Console.WriteLine($"{sv2.Ma,-10}|{sv2.HoTen,-20}|{sv2.NgaySinh,-15:dd/MM/yyyy}|{sv2.Diem,-10}|{sv2.XepLoai()}");
Console.WriteLine($"{sv3.Ma,-10}|{sv3.HoTen,-20}|{sv3.NgaySinh,-15:dd/MM/yyyy}|{sv3.Diem,-10}|{sv3.XepLoai()}");
public class SinhVien
{
    public required string Ma { get; init; }
    public string HoTen { get; set => field = value.Trim(); } = "";
    public DateTime NgaySinh { get; set; }
    public double Diem
    {
        get;
        set => field = value > 0 && value <= 10 ? value : throw new ArgumentOutOfRangeException(nameof(value), "Điểm phải từ 0 đến 10");
    }
    public int Tuoi => DateTime.Now.Year - NgaySinh.Year;
   
    public HocLuc XepLoai() =>
        Diem >= 8 ? HocLuc.Gioi :
        Diem >= 6.5 ? HocLuc.Kha :
        Diem >= 5 ? HocLuc.TrungBinh :
        HocLuc.Yeu;

    public enum HocLuc { Gioi = 1, Kha, TrungBinh, Yeu }
}