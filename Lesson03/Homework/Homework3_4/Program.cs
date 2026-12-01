using System.Threading.Channels;
/// Class dùng để lưu trữ các giá trị cần theo dõi danh tính, dữ liệu giống nhau nhưng vẫn là 2 đối tượng khác nhau như sinh viên, nhân viên,...
/// Record dùng để lưu giá trị chỉ quan tâm đến dữ liệu, so sánh dữ liệu 2 bản ghi như địa chỉ,...
///

Console.OutputEncoding = System.Text.Encoding.UTF8;
var sv1 = new SinhVien { Ma = "SV001", HoTen = "Lưu Bị", NgaySinh = new DateTime(1945, 9, 2), Diem = 9 };
var sv2 = sv1;
var sv3 = sv1 with { Diem = 5 };
Console.WriteLine(sv1 == sv2);
Console.WriteLine(sv1 == sv3);
Console.WriteLine(sv1.Equals(sv2));
Console.WriteLine(ReferenceEquals(sv1,sv2));

var (ma, ten, ngaySinh, diem, hocluc) = sv1;


Console.WriteLine($"{"Mã số",-10}|{"Họ tên",-20}|{"Ngày sinh",-15}|{"Điểm",-10}|{"Xếp loại"}");
Console.WriteLine(sv1.ToString());
Console.WriteLine(sv2.ToString());
Console.WriteLine(sv3.ToString());
Console.WriteLine($"{ma,-10}|{ten,-20}|{ngaySinh,-15:dd/MM/yyyy}|{diem,-10}|{hocluc}");
public record SinhVien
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

    public override string ToString() => $"{Ma,-10}|{HoTen,-20}|{NgaySinh,-15:dd/MM/yyyy}|{Diem,-10}|{XepLoai()}";

    public void Deconstruct(out string ma,out string hoTen, out DateTime ngaySinh, out double diem, out HocLuc hocluc) => (ma, hoTen, ngaySinh, diem, hocluc) = (Ma, HoTen, NgaySinh, Diem, XepLoai());
    public HocLuc XepLoai() =>
        Diem >= 8 ? HocLuc.Gioi :
        Diem >= 6.5 ? HocLuc.Kha :
        Diem >= 5 ? HocLuc.TrungBinh :
        HocLuc.Yeu;

    public enum HocLuc { Gioi = 1, Kha, TrungBinh, Yeu }

}