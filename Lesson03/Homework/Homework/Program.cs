namespace Homework
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;
            double chieuDai, chieuRong;
            Console.WriteLine("Nhập chiều dài:");
            while (!double.TryParse(Console.ReadLine(), out chieuDai) || chieuDai <=0)
                Console.WriteLine("Nhập chiều dài là số > 0, nhập lại:");
            Console.WriteLine("Nhập chiều rộng:");
            while (!double.TryParse(Console.ReadLine(), out chieuRong) || chieuRong <= 0)
                Console.WriteLine("Nhập chiều rộng là số > 0, nhập lại:");
            var hinhChuNhat = new HinhChuNhat(chieuDai,chieuRong);
            Console.WriteLine(hinhChuNhat.ToString());
        }
    }
}
