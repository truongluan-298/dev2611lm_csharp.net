using System.Globalization;

Console.OutputEncoding = System.Text.Encoding.UTF8;
CultureInfo.CurrentCulture = new CultureInfo("vi-VN");
var tk1 = new TaiKhoan { SoTk = "0123456789" , chuTaiKhoan = "Lưu Bị"};
//tk1.NapTien(1_000_000m);
//bool ok1 = tk1.RutTien(300_000m);
//bool ok2 = tk1.RutTien(2_000_000m);
//bool ok3 = tk1.NapTien(-300_000m);
//Console.WriteLine($"[{tk1.chuTaiKhoan}] - Rút 300.000:{ok1}; rut 2.000.000: {ok2}; nap -300.000: {ok3}");
//Console.WriteLine($"[{tk1.chuTaiKhoan}] - Số dư: {tk1.SoDu:N0} đ");

var tk2 = new TaiKhoan { SoTk = "9876543210", chuTaiKhoan = "Quan Vũ" };
//var soTien = 500_000m;
//var kq = tk1.ChuyenKhoan(tk2, soTien);
//Console.WriteLine($"[{kq.thongbao}][{tk1.chuTaiKhoan}] chuyển khoản đến [{tk2.chuTaiKhoan}] số tiền {soTien:N0} đ: {(kq.thanhcong ? "Thành công" : "Thất bại")}");
//Console.WriteLine($"[{tk2.chuTaiKhoan}] - Số dư: {tk2.SoDu:N0} đ");
//Console.WriteLine($"[{tk1.chuTaiKhoan}] - Số dư: {tk1.SoDu:N0} đ");

TaiKhoan.laiSuatChung = 10;

TaiKhoan tkHienTai = tk1;

int chon;

do
{
    Console.WriteLine($"\n===== TÀI KHOẢN: {tkHienTai.SoTk} =====");
    Console.WriteLine("1. Xem thông tin tài khoản");
    Console.WriteLine("2. Nạp tiền");
    Console.WriteLine("3. Rút tiền");
    Console.WriteLine("4. Chuyển khoản");
    Console.WriteLine("5. Đổi tài khoản");
    Console.WriteLine($"6. Tính tiền lãi({TaiKhoan.laiSuatChung}%/năm)");
    Console.WriteLine("0. Thoát");
    Console.Write("Lựa chọn: ");

    if (!int.TryParse(Console.ReadLine(), out chon))
        continue;

    switch (chon)
    {
        case 1:
            tkHienTai.HienThi();
            break;

        case 2:
            Console.Write("Nhập số tiền nạp: ");
            if (decimal.TryParse(Console.ReadLine(), out decimal tienNap))
                Console.WriteLine(tkHienTai.NapTien(tienNap));
            break;

        case 3:
            Console.Write("Nhập số tiền rút: ");
            if (decimal.TryParse(Console.ReadLine(), out decimal tienRut))
                Console.WriteLine(tkHienTai.RutTien(tienRut));
            break;

        case 4:
            TaiKhoan tkDen = tkHienTai == tk1 ? tk2 : tk1;

            Console.Write("Nhập số tiền chuyển: ");
            if (decimal.TryParse(Console.ReadLine(), out decimal tienChuyen))
            {
                var kq = tkHienTai.ChuyenKhoan(tkDen, tienChuyen);
                Console.WriteLine(kq.thongbao);
            }
            break;

        case 5:
            tkHienTai = tkHienTai == tk1 ? tk2 : tk1;
            Console.WriteLine($"Đã đổi sang tài khoản {tkHienTai.SoTk}");
            break;
        case 6:
            Console.Write("Nhập số tháng: ");
            if (int.TryParse(Console.ReadLine(), out int soThang) && soThang > 0)
            {
                Console.WriteLine($"Tiền lãi sau {soThang} là: {tkHienTai.TinhLai(soThang):C0}");
            }
            break;

        case 0:
            Console.WriteLine("Kết thúc chương trình!");
            break;

        default:
            Console.WriteLine("Lựa chọn không hợp lệ!");
            break;
    }

} while (chon != 0);

NhatKy.Ghi("Kết thúc chương trình");
public class TaiKhoan
{
    public required string SoTk { get; init; }
    public required string chuTaiKhoan { get; init; }
    public decimal SoDu { get; private set; }
    public static decimal laiSuatChung { get; set; }
    public bool NapTien(decimal tien)
    {
        if (tien <= 0) return false;
        SoDu += tien;
        NhatKy.Ghi($"{chuTaiKhoan} Nạp {tien:C0}");
        return true;
    }
    public bool RutTien(decimal tien)
    {
        if (!TryRut(tien, out string tb))
        {
            Console.WriteLine(tb);
            return false;
        }    
        SoDu -= tien;
        NhatKy.Ghi($"{chuTaiKhoan} Rút {tien:C0}");
        return true;
    }
    public bool TryRut(decimal tien, out string loi)
    {
        loi = "";
        if (tien <= 0)
        {
            loi = "Số tiền không hợp lệ";
            return false;
        }

        if (tien > SoDu)
        {
            loi = "Số dư không đủ";
            return false;
        }

        return true;
    }
    public (bool thanhcong, string thongbao) ChuyenKhoan(TaiKhoan den, decimal tien)
    {
        if (den == null)
            return (false, "Tài khoản nhận không hợp lệ");

        if (den == this)
            return (false, "Không thể chuyển khoản cho chính mình");

        if (!TryRut(tien, out string tb))
            return (false, tb);

        SoDu -= tien;
        den.SoDu += tien;

        return (true, "Chuyển khoản thành công");
    }

    public void HienThi() => Console.WriteLine($"[{SoTk}][{chuTaiKhoan}] - Số dư: {SoDu:C0}");
    public decimal TinhLai(int soThang) => laiSuatChung / 12 / 100 * SoDu * soThang;
}
file class NhatKy
{
    public static void Ghi(string s) => Console.WriteLine($"[LOG] {s}");
}