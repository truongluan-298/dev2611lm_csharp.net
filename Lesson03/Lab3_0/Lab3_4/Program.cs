Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.WriteLine(Thu.Ba);
Console.WriteLine((int)Thu.Ba);
Thu t = Enum.Parse<Thu>("Tu");
Console.WriteLine(t);
Console.WriteLine(Enum.IsDefined(t));
Console.WriteLine(Enum.TryParse<Thu>("Sau", out var khac));
Console.WriteLine(Enum.IsDefined((Thu)9));
foreach (Thu x in Enum.GetValues<Thu>())
    Console.WriteLine($"{x} = {(int)x}");
Console.WriteLine(MoTa(Thu.Nam));

var q = Quyen.Doc | Quyen.Ghi;
Console.WriteLine("no flag");
Console.WriteLine(q);
Console.WriteLine(q.HasFlag(Quyen.Ghi));
Console.WriteLine(q.HasFlag(Quyen.Xoa));
q |= Quyen.Xoa;
q &= ~Quyen.Ghi;
Console.WriteLine(q);

static string MoTa(Thu ngay) => ngay switch
{
    Thu.Hai or Thu.Ba => "Đầu tuần",
    Thu.Tu => "Giữa tuần",
    _ => "Cuối tuần"
};

enum Thu { Hai = 2, Ba, Tu, Nam}
[Flags]
enum Quyen {  Khong = 0, Doc = 1, Ghi = 2, Xoa = 4}