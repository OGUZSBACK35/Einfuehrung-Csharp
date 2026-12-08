class Papier // class tanımlaması
{
    public double Leange; // class içindeki değişkenler. Public ile değişkenler class dışından da erişilebilir olur.
    public double Breite; // class içindeki değişkenler. Public ile değişkenler class dışından da erişilebilir olur.

    public double FlaecheBerechnen() // sonucu döndüren metod
    {
        return Leange * Breite; // return ile sonucu döndürür
    }

    public void FleacheAusgeben() // sonucu ekrana yazdıran metod
    {
        double flaechem2 = FlaecheBerechnen() / 10000; // metodu çağırır ve sonucu değişkene atar
        Console.WriteLine($"Das Papier mit der Länge {Leange:F1} cm und Breite {Breite:F1} cm hat eine Fläche von {flaechem2:F2} m²."); // sonucu ekrana yazdırır
    }
}
class Program
{
    static void Main(string[] args) // main metodu
    {
        Papier p1 = new Papier(); // class örneği oluşturur
        p1.Leange = 21; // class içindeki değişkenlere değer atar
        p1.Breite = 29.7; // class içindeki değişkenlere değer atar
        p1.FleacheAusgeben(); // metodu çağırır ve sonucu ekrana yazdırır

        Papier p2 = new Papier(); // class örneği oluşturur
        p2.Leange = 10; // class içindeki değişkenlere değer atar
        p2.Breite = 15; // class içindeki değişkenlere değer atar
        p2.FleacheAusgeben(); // metodu çağırır ve sonucu ekrana yazdırır
    }
}

// class nesne üretmek icin kalip (papier)
// objekt (new) kaliptan cikan gercek nesne (p1, p2)
// nokta (.) nesnenin icindeki özelliklere (leange, breite) 
// ve metortlara (flaecheBerechnen, flaecheAusgeben) erismek icin kullanilir