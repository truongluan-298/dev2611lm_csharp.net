
using System.Text;

namespace Bai2._10
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;          

            var dsSo = new StringBuilder();
            //a. Số hoàn hảo
            for (int i = 1; i < 10000; i++)
            {
                if(SoHoanHao(i))
                    dsSo.Append(i + ", ");
            }
            if (dsSo.Length >= 2) dsSo.Length -= 2;
            Console.WriteLine($"Danh sách số hoàn hảo < 10.000: {dsSo}");
            dsSo.Clear();
            //b. Số Armstrong
            for (int i = 100; i < 1000; i++)
            {
                if (SoArmstrong(i))
                    dsSo.Append(i + ", ");
            }
            if (dsSo.Length >= 2) dsSo.Length -= 2;
            Console.WriteLine($"Danh sách số Armstrong có 3 chữ số: {dsSo}");
            dsSo.Clear();

            //c. ƯCLN - BCNN
            int a,b;
            Console.WriteLine("Nhập số a:");
            while (!int.TryParse(Console.ReadLine(), out a))
                Console.WriteLine("Nhập vào một số nguyên, nhập lại:");

            Console.WriteLine("Nhập số b:");
            while (!int.TryParse(Console.ReadLine(), out b) || b==0)
                Console.WriteLine("Nhập vào một số nguyên khác 0, nhập lại:");

            Console.WriteLine($"ƯCLN({a},{b}) = {UCLN(a,b)}, BCNN({a},{b}) = {BCNN(a,b)}");

            bool SoHoanHao(int so)
            {
                int tong = 0;
                for (int i = 1; i <= so / 2; i++)
                {
                    if (so % i == 0)
                        tong += i;
                }
                if (tong != so) return false;

                return true;
            }

            bool SoArmstrong(int so)
            {
                int tong = 0;
                int temp = so;
                while(temp > 0)
                {
                    tong += (int)Math.Pow((temp % 10), 3);
                    temp /= 10;
                }
                if (tong != so) return false;

                return true;
            }
            int UCLN(int a, int b)
            {
                if (b == 0)
                    return Math.Abs(a);

                return UCLN(b, a % b); // Thuật toán Euclid UCLN(a,b) = UCLN(b,a%b)
            }
            int BCNN(int a, int b)
            {
                if (a == 0 || b == 0)
                    return 0;

                return Math.Abs(a / UCLN(a, b) * b);// BCNN = (a*b)/UCLN(a,b) thực hiện chia trước để hạn chế tràn số
            }
        }
    }
}
