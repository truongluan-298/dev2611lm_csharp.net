Console.OutputEncoding = System.Text.Encoding.UTF8;
var dh = new DonHang();
((IVanChuyen)dh).Huy();
((IThanhToan)dh).Huy();
public interface IVanChuyen
{
    void TinhCuocPhi(double kg, double km);
    void Huy();
}
public interface IThanhToan
{
    void ThanhToan(decimal soTien);
    void Huy();
}
public class DonHang: IVanChuyen, IThanhToan
{
    public void TinhCuocPhi(double kg, double km)
    {
        double cuocPhi = 5000 * kg * km;
        Console.WriteLine($"Cước phí là: {cuocPhi:C0}");
    }
    public void ThanhToan(decimal soTien)
    {
        Console.WriteLine($"Đã thanh toán số tiền: {soTien:C0}");
    }
    void IVanChuyen.Huy() => Console.WriteLine("Hủy vận chuyển");
    void IThanhToan.Huy() => Console.WriteLine("Hủy thanh toán");
}