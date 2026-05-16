


namespace ArakCli
{
    public class Program
    {
        public static List<Arak> arak = new List<Arak>();
        static void Main(string[] args)
        {
            Beolvasas();
            Kiir();
            Feladat3();
            Feladat5();
            

        }



        private static void Feladat5()
        {
            Arak legnagyobbEmelkedes = arak.OrderByDescending(t => t.December - t.Januar).First();
            int emelkedes = legnagyobbEmelkedes.December - legnagyobbEmelkedes.Januar;

            Console.WriteLine($"A legnagyobb emelkedés terméke: {legnagyobbEmelkedes.Megnevezes}, az emelkedés összege: {emelkedes} Ft");
        }

        private static void Feladat3()
        {
            Console.WriteLine("Kérem adja meg a termék kódját! ");
            // Ha a kod string lenne:
            // string kod = Console.ReadLine()!;
            // Arak keresett = arak.FirstOrDefault(t => t.Kod.ToString() == kod);

            int kod = int.Parse(Console.ReadLine()!);
            Arak keresett = arak.FirstOrDefault(t => t.Kod == kod);
            if (keresett == null)
            {
                Console.WriteLine("Nincs ilyen termék a listában!");
            }
            else
            {
                Console.WriteLine($"Termék neve: {keresett.Megnevezes}, átlagára 2024-ben: {(keresett.Januar + keresett.December) / 2.0:F1}");
            }
 

        }

        private static void Kiir()
        {
            Console.WriteLine($"Az állományban {arak.Count} ár található.");
        }

        public static void Beolvasas()
        {

            StreamReader sr = new StreamReader("Arak2024.txt");
            sr.ReadLine();
            while (!sr.EndOfStream)
            {

                Arak arakak = new Arak(sr.ReadLine());
                arak.Add(arakak);

            }
        }
    }
}
