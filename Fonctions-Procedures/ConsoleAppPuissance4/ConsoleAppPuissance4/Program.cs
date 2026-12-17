namespace ConsoleAppPuissance4
{
    internal class Program
    {

        // Renvoie vrai si 4 pions sont alignés en diagonale montante vers la droite (/)
        static bool DiagonaleDroiteAlign(int[,] gameTab)
        {
            int lignes = gameTab.GetLength(0);
            int colonnes = gameTab.GetLength(1);

            // Départ en bas à gauche de la diagonale
            for (int i = 3; i < lignes; i++)
            {
                for (int j = 0; j <= colonnes - 4; j++)
                {
                    int pion = gameTab[i, j];
                    if (pion != 0
                        && pion == gameTab[i - 1, j + 1]
                        && pion == gameTab[i - 2, j + 2]
                        && pion == gameTab[i - 3, j + 3])
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        // Renvoie vrai si 4 pions sont alignés en diagonale montante vers la gauche (\)
        static bool DiagonaleGaucheAlign(int[,] gameTab)
        {
            int lignes = gameTab.GetLength(0);
            int colonnes = gameTab.GetLength(1);

            // Départ en bas à droite de la diagonale
            for (int i = 3; i < lignes; i++)
            {
                for (int j = 3; j < colonnes; j++)
                {
                    int pion = gameTab[i, j];
                    if (pion != 0
                        && pion == gameTab[i - 1, j - 1]
                        && pion == gameTab[i - 2, j - 2]
                        && pion == gameTab[i - 3, j - 3])
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        // Renvoie vrai si 4 pions sont alignés verticalement
        static bool VerticalAlign(int[,] gameTab)
        {
            bool result = false;

            for (int i = 0; i < gameTab.GetLength(0) - 3; i++)
            {
                for (int j = 0; j < gameTab.GetLength(1); j++)
                {
                    if (gameTab[i, j] != 0 &&
                        gameTab[i, j] == gameTab[i + 1, j] &&
                        gameTab[i, j] == gameTab[i + 2, j] &&
                        gameTab[i, j] == gameTab[i + 3, j])
                    {
                        result = true;
                    }
                }
            }
            return result;

        }

        // Renvoie vrai si 4 pions sont alignés horizontalement
        static bool HorizontalAlign(int[,] gameTab)
        {
            bool result = false;

            for (int j = 0; j < gameTab.GetLength(1) - 3; j++)
            {
                for (int i = 0; i < gameTab.GetLength(0); i++)
                {
                    if (gameTab[i, j] != 0 &&
                        gameTab[i, j] == gameTab[i, j + 1] &&
                        gameTab[i, j] == gameTab[i, j + 2] &&
                        gameTab[i, j] == gameTab[i, j + 3])
                    {
                        result = true;
                    }
                }
            }
            return result;
        }

        // Ajoute un pion du joueur -player- dans la colonne -colonne- du jeu
        static void PlayColumn(int[,] tab, int colonne, int player)
        {
            for (int i = tab.GetLength(0) - 1; i >= 0; i--)
            {
                if (tab[i, colonne] == 0)
                {
                    tab[i, colonne] = player;
                    break;
                }
            }

        }
            // Renvoie vrai si une colonne est pleine
            static bool IsFull(int[,] tab, int colonne)
            {
                for (int i = tab.GetLength(0) - 1; i >= 0; i--)
                {
                    if (tab[i, colonne] == 0)
                    {
                        return false;
                    }
                }
                return true;
            }

        // Passe au joueur suivant
        static int NextPlayer(int player)
        {
            if (player == 1)
            {
                return 2;
            }
            else
            {
                return 1;
            }
        }


        static void DisplayGame(int[,] tab)
        {
            for (int i = 0; i < tab.GetLength(0); i++)
            {
                Console.WriteLine("+---+---+---+---+---+---+---+");
                Console.Write("|  ");

                for (int j = 0; j < tab.GetLength(1); j++)
                {
                    Console.Write(PlayerToChar(tab[i, j]));
                    Console.Write("|  ");

                }
                Console.WriteLine();
            }
            Console.WriteLine("+---+---+---+---+---+---+---+");
            Console.WriteLine("  1   2   3   4   5   6   7");
        }

        static char PlayerToChar(int player)
        {
            if (player == 1)
            {
                return 'X';
            }
            else if (player == 2)
            {
                return 'O';
            }
            else
            {
                return ' ';
            }
        }

        static void NewGame(int[,] tab)
        {

            for (int i = 0; i < tab.GetLength(0); i++)
            {

                for (int j = 0; j < tab.GetLength(1); j++)
                {
                    tab[i, j] = 0;
                }

            }
        }


        static void Main(string[] args)
        {
            int[,] gameTab = new int[6, 7];

            int player = 2;
            int numColonne;

            NewGame(gameTab);
            do
            {
                Console.Clear();
                player = NextPlayer(player);
                DisplayGame(gameTab);
                Console.WriteLine($"Joueur {player}, choisissez une colonne (1-7) : ");
                numColonne = int.Parse(Console.ReadLine()) - 1;

                while (numColonne < 0 || numColonne > 6 || IsFull(gameTab, numColonne))
                {
                    Console.WriteLine($"Colonne invalide ou pleine. Joueur {player}, choisissez une autre colonne (1-7) : ");
                    numColonne = int.Parse(Console.ReadLine()) - 1;
                }
                PlayColumn(gameTab, numColonne, player);
                Console.Clear();
                DisplayGame(gameTab);

            }
            while (!HorizontalAlign(gameTab) && !VerticalAlign(gameTab) && !DiagonaleDroiteAlign(gameTab) && !DiagonaleGaucheAlign(gameTab));

            Console.WriteLine(  $"Bravo  joueur {player}, vous avez gagné!");

        }
    }
}
