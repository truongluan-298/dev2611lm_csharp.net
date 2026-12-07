
ThuLai thu = new ThuLai();
thu.MoTa();
thu.Keu();
((ThuAnThit)thu).Keu();
public abstract class DongVat
{
    public abstract void MoTa();
    public abstract void Keu();
}
public class ThuAnThit : DongVat
{
    public override void MoTa()
    {
        Console.WriteLine("Day la thu an thit");
    }
    public override void Keu()
    {
        Console.WriteLine("Thu an thit keu");
    }
}
public class ThuAnCo : DongVat
{
    public override void MoTa()
    {
        Console.WriteLine("Day la thu an co");
    }
    public override void Keu()
    {
        Console.WriteLine("Thu an co keu");
    }
}
public class SuTu : ThuAnThit
{
    public override void MoTa()
    {
        Console.WriteLine("Day la Su tu");
    }
    public override void Keu()
    {
        Console.WriteLine("Su tu keu");
    }
}
sealed class Cop : ThuAnThit
{
    public override void MoTa()
    {
        Console.WriteLine("Day la Cop");
    }
    public override void Keu()
    {
        Console.WriteLine("Cop keu");
    }
}
public class Tho : ThuAnCo
{
    public override void MoTa()
    {
        Console.WriteLine("Day la Tho");
    }
    public override void Keu()
    {
        Console.WriteLine("Tho keu");
    }
}
public class Huou : ThuAnCo
{
    public override void MoTa()
    {
        Console.WriteLine("Day la Huou");
    }
    public override void Keu()
    {
        Console.WriteLine("Huou keu");
    }
}
public class ThuLai : ThuAnThit
{
    public new void MoTa()
    {
        Console.WriteLine("Day la ThuLai");
    }
    public new void Keu()
    {
        Console.WriteLine("ThuLai keu");
    }
}