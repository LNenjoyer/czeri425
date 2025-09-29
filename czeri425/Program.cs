using System.Security.Cryptography;

namespace czeri425
{
    internal class Program
    {
        
        static void Main(string[] args)
        {
            Random rnd = new Random();
            Console.WriteLine("Ile wygenerować losowań?");
            int n = Convert.ToInt32(Console.ReadLine());
            int[,] tablica = new int[n, 6];

            for (int i = 0; i < n; i++)
            {          
                for (int j = 0; j < 6; j++)
                {
                    tablica[i, j] = j + 100;
                }   
            }


            for (int i = 0;i < n; i++)
            {
                for (int j = 0;j < 6; j++)
                {
                    tablica[i, j] = rnd.Next(1, 49);
                    for (int k = 0;k < 6; k++)
                    {
                        if(tablica[i, j] == tablica[i, k] && k != j)
                        {
                            tablica[i, j] = j + 100;
                            j--;
                        }
                    }
                }
            }
            for(int i = 0; i < n; i++)
            {
                int[] tempRow = new int[tablica.GetLength(1)];
                for (int col = 0; col < tablica.GetLength(1); col++)
                {
                    tempRow[col] = tablica[i, col];
                }
                Array.Sort(tempRow);

                for (int col = 0; col < tablica.GetLength(1); col++)
                {
                    tablica[i, col] = tempRow[col];
                }
            }
            var s = "";
            for (int i = 0; i < n; i++)
            {
                
                s+=$"Losowanie   {i+1}: ";
                for (int j = 0; j < 6; j++)
                {
                    s+=$"{ tablica[i, j]}\t";
                }
                s+="\n";
            }
            Console.WriteLine(s);
            int[] tab = new int[49];
            
            for (int j = 0; j < n; j++)
            {
                for (int k = 0; k < 6; k++)
                {
                    tab[tablica[j, k]-1]++;
                }
            }
            for (int i = 0; i < 49; i++)
            {
                Console.WriteLine($"Wystąpienia liczb {i+1}: {tab[i]}");
            }
            
        }
    }
}
