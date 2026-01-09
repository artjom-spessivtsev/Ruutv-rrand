namespace Ruutvõrrand
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Ruutvõrrand");

            //ax2 + bx + c

            //kasutaja pead saama sisestada väätuseid a,b ja c

            {
                Console.Write("Sisesta a: ");
                double a = double.Parse(Console.ReadLine());

                Console.Write("Sisesta b: ");
                double b = double.Parse(Console.ReadLine());

                Console.Write("Sisesta c: ");
                double c = double.Parse(Console.ReadLine());

                double d = Discriminant(a, b, c);

                Console.WriteLine($"Diskrimineeriv = {d}");
            }

            static double Discriminant(double a, double b, double c)
            {
                return b * b - 4 * a * c;
            }
        }

    }
}
