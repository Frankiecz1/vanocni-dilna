namespace VanocniDilna;

public class Dárek
{
    private string _nazev;
    private double _cena;

    public string Nazev { get; set; }

    public double Cena
    {
        get{return _cena;}
        set
        {
            if (value > 0)
            {
                _cena = value;
            }
            else
            {
                throw new ArgumentException("Spatna cena");
            }
        }
    }

    public Dárek(string nazev, double cena)
    {
            Nazev = nazev;
            Cena = cena;
    }
    
    

}