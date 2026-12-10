namespace ConsoleAppFactorielle
{
    internal class Program
    {
        // Retourne la factorielle de nb
        static int Factorielle(int nb)
        {
            int i;
            int resultat = 1;
            for (i = 2; i <= nb; i++)
            {
                resultat = resultat * i;
            }
            return resultat;
        }

        static void Main(string[] args)
        {
            int n;
            Console.WriteLine("Entrez un entier (négatif pour arrêter) : ");
            n = Convert.ToInt32(Console.ReadLine());
            while (n >= 0)
            {
                Console.WriteLine("{0}! = {1}", n, Factorielle(n));
                Console.WriteLine("Entrez un entier (négatif pour arrêter) : ");
                n = Convert.ToInt32(Console.ReadLine());
            }
        }
    }
}
