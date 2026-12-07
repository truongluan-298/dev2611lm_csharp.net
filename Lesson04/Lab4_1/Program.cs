Console.OutputEncoding = System.Text.Encoding.UTF8;
var c = new Cho { Ten = "Lu" };
c.An();
c.Sua();

Console.WriteLine("Tạo QuanLy:");
var q = new QuanLy("An",5);
Console.WriteLine(q.MoTa());
Console.WriteLine($"{q is NhanVien} | {q.GetType().Name} | {q.GetType().BaseType?.Name}");
var k = new KhachVip("Bình", 120);
Console.WriteLine($"{k.Ten}:{k.Diem} điểm");
public class DongVat
{
    public string Ten { get; set; } = "";
    protected int _tuoi = 3;
    public void An() => Console.WriteLine($"{Ten} đang ăn");
}
public class Cho: DongVat
{
    public void Sua() => Console.WriteLine($"{Ten}({_tuoi} tuổi) : gâu gâu");
}
public class NhanVien
{
    public string Ten { get; }
    public NhanVien (string ten)
    {
        Ten = ten;
        Console.WriteLine($"[NhanVien({ten})]");
    }
    public virtual string MoTa() => $"Nhân viên {Ten}";
}
public class QuanLy: NhanVien
{
    public int SoNguoi { get; }
    public QuanLy(string ten, int soNguoi) : base(ten)
    {
        this.SoNguoi = soNguoi;
        Console.WriteLine($"  [QuanLy({soNguoi})]");
    }
    public override string MoTa()
    {
        return base.MoTa() + $", quản lý {SoNguoi} người";
    }
}
public class Khach(string ten)
{
    public string Ten { get; } = ten;
}
public class KhachVip(string ten, int diem) : Khach(ten)
{
    public int Diem { get; } = diem;
}