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
    static List <string> pranicka = new List<string>();

    static void Nacteni()
    {
        string prani;
        do
        {
            Console.WriteLine("Co Ježíšek nadělí?");
            prani = Console.ReadLine();
            if (prani.IsWhiteSpace() == false)
            {
                pranicka.Add(prani);
            }
        } 
        while (!prani.IsWhiteSpace());
    }

    static string Vypis()
    {
        string vypis = "";
        int poradi = 0;
        foreach (string s in pranicka)
        {
            poradi++;
            Console.WriteLine($"{poradi}. {s}");
        }
        return vypis;
    }

    static void PocetDarku()
    {
        Console.WriteLine($"Dárků je {pranicka.Count}");
        Console.WriteLine("Enter pro konec .............");
        Console.ReadLine();
    }
}