using System.Security.Cryptography.X509Certificates;

class TV
{
    public bool switcheedOn; // class içindeki değişkenler. Public ile değişkenler class dışından da erişilebilir olur.
    public int volume; // class içindeki değişkenler. Public ile değişkenler class dışından da erişilebilir olur.

    public void SwitchOn() // sonucu ekrana yazdıran metod
    {
        switcheedOn = true; // metodu çağırır ve sonucu değişkene atar
        Console.WriteLine($"Der Fernseher ist eingeschaltet."); // sonucu ekrana yazdırır
    }

    public void SwitchOff() // sonucu ekrana yazdıran metod
    {
        switcheedOn = false; // metodu çağırır ve sonucu değişkene atar
        Console.WriteLine($"Der Fernseher ist ausgeschaltet."); // sonucu ekrana yazdırır
    }

    public bool IsSwitchedOn() // sonucu döndüren metod
    {
        return switcheedOn; // return ile sonucu döndürür
    }

    public void VolumeUp() // sonucu ekrana yazdıran metod
    {
        if (volume < 100)

        {
            volume++; // metodu çağırır ve sonucu değişkene atar
        }

    }

    public void VolumeDown() // sonucu ekrana yazdıran metod
    {
        if (volume > 0)
        {
            volume--; // metodu çağırır ve sonucu değişkene atar
        }
    }

    public void GetInfo() // sonucu ekrana yazdıran metod
    {
        string status = switcheedOn ? "eingeschaltet" : "ausgeschaltet"; // burada switcheedOn değişkeni true ise "eingeschaltet", false ise "ausgeschaltet" olarak status değişkenine atar.
        Console.WriteLine($"Fernseher {status}: Lautstärke: {volume}"); // burada status değişkeni ve volume değişkeni ekrana yazdırılır.
    }

    public int channel = 1; // class içindeki değişkenler. Public ile değişkenler class dışından da erişilebilir olur.

    public void SetChannel(int newChannel) // sonucu ekrana yazdıran metod
    {
        if (newChannel >= 1 && newChannel <= 100) // burada newChannel değişkeni 1 ile 100 arasında ise channel değişkenine atar.
        {
            channel = newChannel; // channel değişkenine newChannel değişkenini atar.
            Console.WriteLine($"Kanal auf {channel} eingestellt."); // ekrana yazdırır.
        }
        else
        {
            Console.WriteLine("Ungültiger Kanal. Bitte wählen Sie einen Kanal zwischen 1 und 100."); // ekrana yazdırır.
        }

     
    }

    class Program
    {
        static void Main(string[] args) // main metodu
        {
            TV tv1 = new TV(); // class örneği oluşturur
            tv1.SwitchOn(); // metodu çağırır ve sonucu ekrana yazdırır
            tv1.VolumeUp(); // metodu çağırır ve sonucu ekrana yazdırır
            tv1.VolumeUp(); // metodu çağırır ve sonucu ekrana yazdırır
            tv1.GetInfo(); // metodu çağırır ve sonucu ekrana yazdırır

            TV tv2 = new TV(); // class örneği oluşturur
            tv2.SwitchOff(); // metodu çağırır ve sonucu ekrana yazdırır
            tv2.VolumeDown(); // metodu çağırır ve sonucu ekrana yazdırır
            tv2.GetInfo(); // metodu çağırır ve sonucu ekrana yazdırır
            tv2.SetChannel(5); // metodu çağırır ve sonucu ekrana yazdırır
            tv2.GetInfo(); // metodu çağırır ve sonucu ekrana yazdırır






        }

    }

}
