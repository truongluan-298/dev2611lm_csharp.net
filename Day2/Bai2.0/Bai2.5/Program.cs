namespace Bai2._5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //1.Math
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine($"Math.Round(2.5) = {Math.Round(2.5)}");
            Console.WriteLine($"Math.Round(3.5) = {Math.Round(3.5)}");
            Console.WriteLine($"Math.Round(3.5, MidpointRounding.AwayFromZero) = {Math.Round(2.5, MidpointRounding.AwayFromZero)}");

            //2.Random
            Console.WriteLine("\nTung xúc xắc 5 lần");
            int tong = 0;
            for (int i = 0; i < 5; i++)
            {
                int mat = Random.Shared.Next(1, 7);
                tong += mat;
                Console.Write($"{mat} ");
            }
            Console.WriteLine($"=> tổng = {tong}");
            //3. DateTime và TimeSpan
            DateTime homNay = DateTime.Today;
            TimeSpan conLai = new DateTime(2027, 1, 1) - homNay;
            DateTime sau100 = homNay.AddDays(100);
            Console.WriteLine($"\n Hôm nay:{homNay:dd/MM/yyyy}");
        }
    }
}
