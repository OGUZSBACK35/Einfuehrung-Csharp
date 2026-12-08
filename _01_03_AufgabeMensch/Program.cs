
class Mensch
{
    public string Name { get; set; } // class içindeki değişkenler. Public ile değişkenler class dışından da erişilebilir olur.
    public string Geschlecht { get; set; } // class içindeki değişkenler. Public ile değişkenler class dışından da erişilebilir olur.
    public int Groesse { get; set; } = 0; // class içindeki değişkenler. Public ile değişkenler class dışından da erişilebilir olur.
    public int Gewicht { get; set; } = 0; // class içindeki değişkenler. Public ile değişkenler class dışından da erişilebilir olur.
    public int PosX { get; set; } = 0;
    public int PosY { get; set; } = 0;
    public int Energievorrat { get; set; } = 100; // class içindeki değişkenler. Public ile değişkenler class dışından da erişilebilir olur.
    public int Alter { get; set; } // class içindeki değişkenler. Public ile değişkenler class dışından da erişilebilir olur.
    public Mensch(string name, int alter) // constructor metodu. Bu metod, class'ın bir örneği oluşturulduğunda çağrılır ve Name ve Alter değişkenlerini başlatır.
    {
        Name = name; // Name değişkenini başlatır.
        Alter = alter; // Alter değişkenini başlatır.
    }
    public void Begruessung() // sonucu ekrana yazdıran metod
    {
        Console.WriteLine($"Hallo, mein Name ist {Name} und ich bin {Alter} Jahre alt. {Geschlecht}, {Groesse} cm, {Gewicht} kg. {PosX}, {PosY}, {Energievorrat}");
    }

    public void Bewegen(int x, int y)
    {
        int kosten = Math.Abs(x) + Math.Abs(y);

        if (Energievorrat >= kosten)
        {
            PosX += x;
            PosY += y;
            Energievorrat -= kosten;
            Console.WriteLine($"{Name} bewegt sich zu ({PosX}, {PosY}). Energie: {Energievorrat}");
        }
        else
        {
            Console.WriteLine($"Nicht genug Energie fuer {Name}. Benoetigt: {kosten}, verfuegbar: {Energievorrat}");
        }
    }

    public void essen(int menge)
    {
        Energievorrat += menge;
        if (Energievorrat > 100)
        {
           int ueberschuss = Energievorrat -100;
           Energievorrat = 100 - ueberschuss;
           Console.WriteLine($"{Name} hat zu viel gegessen und Energie verloren. Neue Energie: {Energievorrat}");
        }
        else
        {
            Console.WriteLine($"{Name} isst {menge} Energie. Neue Energie: {Energievorrat}");
        }
    }

    static void Main(string[] args)
    {
        Mensch m1 = new Mensch("Tim", 25);
        m1.Geschlecht = "Maennlich";
        m1.Groesse = 180;
        m1.Gewicht = 75;

        bool aktiv = true;



        while (aktiv)
        {
            Console.WriteLine("\n--- Menue ---");
            Console.WriteLine("1. Begruessung / Details anzeigen");
            Console.WriteLine("2. Bewegen");
            Console.WriteLine("3. Essen");
            Console.WriteLine("0. Beenden");
            Console.Write("Auswahl: ");

            string eingabe = Console.ReadLine();

            switch (eingabe)
            {
                case "1":
                    m1.Begruessung();
                    break;

                case "2":
                    Console.Write("X-Richtung: ");
                    int x = Convert.ToInt32(Console.ReadLine());
                    Console.Write("Y-Richtung: ");
                    int y = Convert.ToInt32(Console.ReadLine());
                    m1.Bewegen(x, y);
                    break;

                case "3":
                    Console.Write("Energiemenge: ");
                    int menge = Convert.ToInt32(Console.ReadLine());
                    m1.essen(menge);
                    break;

                case "0":
                    aktiv = false;
                    Console.WriteLine("Programm beendet.");
                    break;

                default:
                    Console.WriteLine("Ungueltige Eingabe.");
                    break;
            } 
        }
    }
}
