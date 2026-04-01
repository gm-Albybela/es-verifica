using System;

namespace EserciziProgrammazione
{
    internal class Program
    {
       
        static bool HaRigheIdentiche(int[,] tabella)
        {
            int righe = tabella.GetLength(0);
            int colonne = tabella.GetLength(1);

            for (int r1 = 0; r1 < righe; r1++)
            {
                for (int r2 = r1 + 1; r2 < righe; r2++)
                {
                    bool uguali = true;

                    for (int c = 0; c < colonne; c++)
                    {
                        if (tabella[r1, c] != tabella[r2, c])
                        {
                            uguali = false;
                        }
                    }

                    if (uguali == true)
                    {
                        return true;
                    }
                }
            }

            return false;
        }

       
        static string ConfrontaPosizione(int[,] matrice, int rigaTarget, int colTarget)
        {
            int rigaTrovata = -1;
            int colTrovata = -1;

            for (int r = 0; r < matrice.GetLength(0); r++)
            {
                for (int c = 0; c < matrice.GetLength(1); c++)
                {
                    if (matrice[r, c] == 1)
                    {
                        rigaTrovata = r;
                        colTrovata = c;
                    }
                }
            }

            if (rigaTarget == rigaTrovata && colTarget == colTrovata)
            {
                return "trovato";
            }

            if (rigaTrovata < rigaTarget)
            {
                return "alto";
            }
            else if (rigaTrovata > rigaTarget)
            {
                return "basso";
            }
            else
            {
                return "stessa riga";
            }
        }

       
        static void CercaDoppi(char[,] scacchiera, int rigaScelta)
        {
            int limite = scacchiera.GetLength(1);

            for (int x = 0; x < limite; x++)
            {
                for (int y = x + 1; y < limite; y++)
                {
                    if (scacchiera[rigaScelta, x] == scacchiera[rigaScelta, y])
                    {
                        Console.WriteLine("le lettere sono le stesse nelle posizioni " + x + " e " + y);
                    }
                }
            }
        }

        static void Main(string[] args)
        {
            int[,] dati1 = { { 1, 1, 1, 0 }, { 1, 1, 0, 1 }, { 1, 0, 1, 1 }, { 1, 1, 1, 0 } };
            int[,] dati2 = { { 0, 0, 0, 0 }, { 0, 0, 0, 0 }, { 1, 0, 1, 1 }, { 0, 0, 0, 0 } };
            char[,] lettere = {
                { 'M', 'U', 'T', 'U', 'S' },
                { 'D', 'E', 'D', 'I', 'T' },
                { 'N', 'O', 'M', 'E', 'N' },
                { 'C', 'O', 'C', 'I', 'S' }
            };

            Console.WriteLine("--- ESERCIZIO 1 ---");
            Console.WriteLine("Esistono righe doppie? " + HaRigheIdentiche(dati1));

            Console.WriteLine("--- ESERCIZIO 2 ---");
            Console.WriteLine("Posizione: " + ConfrontaPosizione(dati2, 4, 3));

            Console.WriteLine("--- ESERCIZIO 3 ---");
            CercaDoppi(lettere, 0);
        }
    }
}