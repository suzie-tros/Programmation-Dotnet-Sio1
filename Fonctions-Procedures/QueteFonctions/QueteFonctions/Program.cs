namespace QueteFonctions
{
    internal class Program
    {

        static int ExperienceRequise(int niveau)
        {
            int experience = 20 * niveau * niveau + 30 * niveau + 50;
            return experience;
        }
       







        static void Main(string[] args)
        {
            int leNiveau = 1;

            Console.WriteLine("Saisie du niveau : ");
            leNiveau = int.Parse(Console.ReadLine());

            Console.WriteLine("Experience requise : {0}", ExperienceRequise(leNiveau)   );
        }
    }
}
