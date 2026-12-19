namespace VanocniDilna;

class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("Veselé Vánoce!");
        Nacteni();
        Console.WriteLine(Vypis());
        PocetDarku();
    }
    static List <Dárek> pranicka = new List<Dárek>();
    

    static void Nacteni()
    {
        Dárek dárek = null;
        do
        {
            Console.WriteLine("Co Ježíšek nadělí?");
            string nazev = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(nazev)) break;
            Console.WriteLine("Kolik to stojí v korunách?");
            if (double.TryParse(Console.ReadLine(), out var cena) && cena > 0)
            {
                dárek = new Dárek(nazev, cena);
                pranicka.Add(dárek);
            }
        } while (string.IsNullOrWhiteSpace(dárek.Nazev) == false && dárek.Cena > 0);
    }

    static string Vypis()
    {
        string vypis = "";
        int poradi = 0;
        foreach (Dárek dárek in pranicka)
        {
            poradi++;
            vypis += $"{poradi}. {dárek.Nazev}  {dárek.Cena} Kč \n";
        }
        return vypis;
    }

    static void PocetDarku()
    {
        Console.WriteLine($"Dárků je {pranicka.Count}");
        Console.WriteLine("vyska stromecku?");
        Stromecek();
        Console.WriteLine("Enter pro konec ..............");
        Console.ReadLine();
    }

    static void Stromecek()
    {
        int vyska = Int32.Parse(Console.ReadLine());
        if (vyska > 1)
        {
            for (int i = 0; i < vyska; i++)
            {
                for (int j = 0; j < vyska - i - 1; j++)
                {
                    Console.Write(" ");
                }
            
                for (int k = 0; k < 2 * i + 1; k++)
                {
                    Console.Write("*");
                }

                Console.WriteLine();
            }
            for (int j = 0; j < vyska - 1; j++)
            {
                Console.Write(" ");
            }
            Console.WriteLine("|");
        }
        else
        {
            throw new ArgumentException("Spatna vyska");
        }
        
    }
}