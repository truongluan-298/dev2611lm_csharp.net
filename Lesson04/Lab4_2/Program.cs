Console.OutputEncoding = System.Text.Encoding.UTF8;
Cha x = new Con();
Con y = new Con();

x.ChaoHoi();
y.ChaoHoi();
((Cha)y).ChaoHoi();
x.Noi();
y.Noi();
public class Cha
{
    public void ChaoHoi() => Console.WriteLine("Cha chào");
    public virtual void Noi() => Console.WriteLine("Cha nói");
}
public class Con: Cha
{
    public new void ChaoHoi() => Console.WriteLine("Con chào");
    public override void Noi() => Console.WriteLine("con nói");
}