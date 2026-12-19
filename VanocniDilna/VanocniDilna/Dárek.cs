namespace VanocniDilna;

public class Dárek
{
    private string _nazev;
    private double _cena;

    public double Nazev { get; set; }

    public double Cena
    {
        get;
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

}