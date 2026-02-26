using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Globalization;

namespace KENO
{
    internal class NapiKeno
    {
        public int ev { get; }
        public int het { get; }
        public int nap { get; }
        public string huzasDatum { get; }
        public List<int> huzottSzamok { get; }

        public NapiKeno(string sor)
        {
            var mezok = sor.Split(';');

            ev = int.Parse(mezok[0]);
            het = int.Parse(mezok[1]);
            nap = int.Parse(mezok[2]);
            huzasDatum = mezok[3];

            huzottSzamok = new List<int>();

            for (int i = 4; i < mezok.Length; i++)
            {
                if (int.TryParse(mezok[i], out int szam))
                    huzottSzamok.Add(szam);
            }
        }

        public int TalalatSzam(List<int> tippek)
        {
            return tippek.Count(t => huzottSzamok.Contains(t));
        }

        public bool Helyes
        {
            get
            {
                return huzottSzamok.Count == 20 &&
                       huzottSzamok.Distinct().Count() == 20;
            }
        }
    }

    class Program
    {
        static void Main()
        {
            Console.WriteLine("6. feladat Állomáyn beolvasása sikeres!");

            List<NapiKeno> huzasok = new List<NapiKeno>();
            int hibasDb = 0;

            foreach (var sor in File.ReadAllLines("Huzasok.csv").Skip(1))
            {
                var nk = new NapiKeno(sor);

                if (nk.Helyes)
                    huzasok.Add(nk);
                else
                    hibasDb++;
            }

            
            Console.WriteLine($"7. feladat Hibás sorok száma: {hibasDb}");

            Console.WriteLine("9. feladat Nyereméy számitása");

            var utolso = huzasok
                .OrderBy(h => DateTime.ParseExact(h.huzasDatum, "yyyy.MM.dd", CultureInfo.InvariantCulture))
                .Last();

            List<int> tippek;

            while (true)
            {
                Console.Write("Kérem a tippjét! Vesszővel elválasztva sorolja fel a számokat: ");
                string input = Console.ReadLine() ?? "";

                tippek = new List<int>();
                bool jo = true;

                foreach (var x in input.Split(',', StringSplitOptions.RemoveEmptyEntries))
                {
                    if (int.TryParse(x.Trim(), out int szam))
                        tippek.Add(szam);
                    else
                        jo = false;
                }

                if (jo && tippek.Count >= 1 && tippek.Count <= 10)
                    break;

                Console.WriteLine("A játéktípus 1..10 lehet!");
            }

            int fogad;
            while (true)
            {
                Console.Write("Kérem a fogadási összeget! : ");
                if (int.TryParse(Console.ReadLine(), out fogad) &&
                    fogad >= 200 && fogad <= 1000)
                    break;

                Console.WriteLine("Hibás összeg!");
            }

            int szorzo = Szorzo(utolso, tippek);
            int nyeremeny = fogad * szorzo;

            

            if (nyeremeny == 0)
                Console.WriteLine("Sajnos nem nyert!");
            else
                Console.WriteLine($"Nyereménye: {nyeremeny} Ft");

            Console.WriteLine();
            Console.WriteLine("10. feladat");
            Console.WriteLine("8-as játé 2020-ban, tét:4X [17,28,32,44,54,63,72,75]");

            var fixTippek = new List<int> { 17, 28, 32, 44, 54, 63, 72, 75 };
            int fixTet = 4;
            int napiAr = 200 * fixTet;

            var ev2020 = huzasok.Where(h => h.ev == 2020).ToList();

            long osszNyert = 0;

            foreach (var nap in ev2020)
            {
                int sz = Szorzo(nap, fixTippek);

                if (sz > 0)
                {
                    int ny = napiAr * sz;
                    osszNyert += ny;
                    Console.WriteLine($"{nap.huzasDatum} - {ny} Ft");
                }
            }

            long osszKolt = (long)ev2020.Count * napiAr;

            Console.WriteLine($"Összesen {osszKolt} Ft-ot költött Kenóra");
            Console.WriteLine($"Összesen {osszNyert} Ft-ot nyert");
            
        }

        static int Szorzo(NapiKeno keno, List<int> tippek)
        {
            Dictionary<string, int> nyeroParok = new Dictionary<string, int>()
            {
                {"10-10",1000000}, {"10-9",8000}, {"10-8",350}, {"10-7",30}, {"10-6",3}, {"10-5",1}, {"10-0",2},
                {"9-9",100000}, {"9-8",1200}, {"9-7",100}, {"9-6",12}, {"9-5",3}, {"9-0",1},
                {"8-8",20000}, {"8-7",350}, {"8-6",25}, {"8-5",5}, {"8-0",1},
                {"7-7",5000}, {"7-6",60}, {"7-5",6}, {"7-4",1}, {"7-0",1},
                {"6-6",500}, {"6-5",20}, {"6-4",3}, {"6-0",1},
                {"5-5",200}, {"5-4",10}, {"5-3",2},
                {"4-4",100}, {"4-3",2},
                {"3-3",15}, {"3-2",1},
                {"2-2",6},
                {"1-1",2}
            };

            int jatekTipus = tippek.Count;
            int talalat = keno.TalalatSzam(tippek);
            string kulcs = $"{jatekTipus}-{talalat}";

            if (nyeroParok.TryGetValue(kulcs, out int szorzo))
                return szorzo;

            return 0;
        }
    }
}
