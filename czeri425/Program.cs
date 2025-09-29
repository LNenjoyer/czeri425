using System.Security.Cryptography;

namespace czeri425
{
    internal class Program
    {
        //****
        //nazwa funkcji: 
        //opis funkcji:
        //parametry:
        //zwracany typ i opis:
        //autor: Patryk Szykuła
        //****
        static void Main(string[] args)
        {
            //****
            //nazwa funkcji: rnd 
            //opis funkcji: generuje liczby            
            //autor: Patryk Szykuła
            //****
            Random rnd = new Random();
            Console.WriteLine("Ile wygenerować losowań?");
            //****
            //nazwa funkcji: brak
            //opis funkcji: zczytuje liczbe wybraną przez urzytkownika
            //zwracany typ i opis: int
            //autor: Patryk Szykuła
            //****
            int n = Convert.ToInt32(Console.ReadLine());
            //****
            //nazwa funkcji: tablica
            //opis funkcji: tablica 2-u wymiarowa
            //parametry: n , 6
            //zwracany typ i opis: tablica 2-u wymiarowa intów
            //autor: Patryk Szykuła
            //****
            int[,] tablica = new int[n, 6];
            //****
            //nazwa funkcji: brak
            //opis funkcji: nadaje każdemu polu wartość inną niż 0, potrzebne wy poprawnie sprawdzić czy liczby sie nie powtarzają
            //autor: Patryk Szykuła
            //****
            for (int i = 0; i < n; i++)
            {          
                for (int j = 0; j < 6; j++)
                {
                    tablica[i, j] = j + 100;
                }   
            }

            //****
            //nazwa funkcji: brak
            //opis funkcji: losuje liczbe w zakresie od 1 do 49 i później sprawdza czy w danym wierszu  liczby sie nie powtzrzają, jeżeli tak to powtarza losowanie tej liczyby w tym wierszu do skutku
            //autor: Patryk Szykuła
            //****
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
            //****
            //nazwa funkcji: brak
            //opis funkcji: segreguje liczby w kolejności od najmniejszej do największej w danym wierszu
            //autor: Patryk Szykuła
            //****
            for (int i = 0; i < n; i++)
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
            //****
            //nazwa funkcji: wypisywanie
            //opis funkcji: wypisuje wylosowane liczby i do którego losowania należały
            //parametry:
            //zwracany typ i opis:
            //autor: Patryk Szykuła
            //****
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
            //****
            //nazwa funkcji: wpisywanie
            //opis funkcji: wpisuje do tablicy na odpowiednią pozycje ilość liczb która wystąpiła całkowicie w wszystkich losowaniach 
            //autor: Patryk Szykuła
            //****
            for (int j = 0; j < n; j++)
            {
                for (int k = 0; k < 6; k++)
                {
                    tab[tablica[j, k]-1]++;
                }
            }
            //****
            //nazwa funkcji: wypisywanie 2
            //opis funkcji: wypisuje ilość wylosowania danej liczby łącznie we wszystkich losowaniach
            //autor: Patryk Szykuła
            //****
            for (int i = 0; i < 49; i++)
            {
                Console.WriteLine($"Wystąpienia liczb {i+1}: {tab[i]}");
            }
            
        }
    }
}
