using System.ComponentModel.Design;
using System.Security.Cryptography;

namespace UhrAufgabe;

class Uhr
{
    private int stunden;
    private int minuten;
    private int weckstunde;
    private int weckminute;
    private bool weckeraktiv;
    public void SetzeZeit(int stunden, int minuten)
    {
        if (stunden < 24 && stunden >= 0 && minuten < 60 && minuten >= 0)
        {
            this.stunden = stunden;
            this.minuten = minuten;
            Console.WriteLine("der tag nur 24 stunden");
        }
    }
    public void ZeigeZeit()
    {
        Console.WriteLine($"Die aktuelle Zeit ist {stunden:D2}:{minuten:D2}");
    }
    public void Tick()
    {
        minuten++;
        if (minuten >= 60)
        {
            minuten = 0;
            stunden++;
            if (stunden >= 24)
            {
                stunden = 0;
            }

        }

        if (weckeraktiv)
        {
            if (weckstunde == stunden && weckminute == minuten)
            {
                Console.WriteLine("Wecker klingelt!");
            }
        }
    }

    public void Vorstellen(int n)

    {
        if (n < 0)
        {
            for (int i = 0; i < -n; i++)
            {
                Tick();
            }

        }
    }
    public void Stellwecker(int stunden, int minuten)
    {
        if (stunden < 24 && stunden >= 0 && minuten < 60 && minuten >= 0)
        {
            weckstunde = stunden;
            weckminute = minuten;
            weckeraktiv = true;
            Console.WriteLine($"Wecker auf {weckstunde:D2}:{weckminute:D2} gestellt.");
        }
        else
        {
            Console.WriteLine("Ungültige Weckerzeit. Bitte geben Sie eine gültige Zeit ein.");
        }
    }
    public void WeckerAusschalten()
    {
        weckeraktiv = false;
        Console.WriteLine("Wecker ausgeschaltet.");
        
    }
    public void Shlummern()
    {
        if (minuten < 55) 
        {
            Stellwecker(weckstunde, weckminute + 5);
        }
        else
        {
            Stellwecker((weckstunde + 1) % 24, (weckminute + 5) % 60);
            if (stunden > 23)
            {
                stunden = 0;
            }
            Stellwecker(weckstunde, weckminute + 5);
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Uhr uhr = new Uhr();
            uhr.SetzeZeit(23, 59);
            uhr.SetzeZeit(99, 5990);
            uhr.Stellwecker(999, 999);
            uhr.Stellwecker(23, 59);

            //uhr.Vorstellen(250);
            while (true)
            {
                uhr.ZeigeZeit();
                uhr.Tick();
                Thread.Sleep(1000); // 1 saniye bekle
            }

        }
    }
}