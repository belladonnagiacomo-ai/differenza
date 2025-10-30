namespace differenza
{
    internal class Program
    {
        static int sommaQ(int a, int b)
        {
            int m = 0;
            for (int i = a; i <= b; i++)
            {

                m = m + (i * i);
                
            }
            return m;
        }
        static int somma(int a, int b)
        {
            int s = 0, q = 0;
            for (int i = a; i <= b; i++)
            {
                s = s + i;

            }
            q = s * s;
            return q;
        }
        static int differenza(int a, int b)
        {
            int d = 0;
            if (sommaQ(a, b) > somma(a, b))
            {
                d = sommaQ(a, b) - somma(a, b);
            }
            else
            {
                d = somma(a, b) - sommaQ(a, b);
            }

                return d;
        }
        static void Main(string[] args)
        {
            Console.WriteLine("dammi l'inizio dell'intervallo");
            int a = Convert.ToInt32 (Console.ReadLine());
            Console.WriteLine("dammi la fine dell'intervallo");
            int b = Convert.ToInt32 (Console.ReadLine());
            sommaQ(a, b);
            somma(a, b);
            Console.WriteLine("la differenza e:" + differenza(a, b));
        }
    }
}
