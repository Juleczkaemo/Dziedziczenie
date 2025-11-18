
using System.Diagnostics.CodeAnalysis;

namespace MauiApp5
{
    public partial class MainPage : ContentPage
    {
        public class Pojazd
        {
            public string marka;
            public string model;
            public int rokProdukcji;
            public decimal cenaDobowa;
            private int liczbaDni;

            public Pojazd(string marka, string model, int rokProdukcji,decimal cenaDobowa)
            {
                this.marka = marka;
                this.model = model;
                this.rokProdukcji = rokProdukcji;
                this.cenaDobowa = cenaDobowa;
            }

            public virtual string WyswietlInformacje()
            {
                return $"Marka: {marka}\n Model: {model}\n Rok produkcji: {rokProdukcji}\n Cena dobowa: {cenaDobowa}";
            }

            public virtual decimal ObliczKosztWypozyczenia(int liczbaDni)
            {
                return cenaDobowa * liczbaDni;
            }
        }

        public class Samochod : Pojazd
        {
            private int liczbaMiejsc;

            public Samochod(string marka, string model, int rokProdukcji, decimal cenaDobowa, int liczbaMiejsc)
                : base(marka, model, rokProdukcji, cenaDobowa)
            {
                this.liczbaMiejsc = liczbaMiejsc;
            }

            public override string WyswietlInformacje()
            {
                return base.WyswietlInformacje() + $"\nLiczba miejsc: {liczbaMiejsc}";
            }

            public override decimal ObliczKosztWypozyczenia(int liczbaDni)
            {
                decimal koszt = base.ObliczKosztWypozyczenia(liczbaDni);

                if (liczbaMiejsc > 5) koszt += 50 * liczbaDni;
                return cenaDobowa * liczbaDni;

                return koszt;
            }
        }

        public class Motocykl : Pojazd
        {
            private int pojemnoscSilnika;

            public Motocykl(string marka, string model, int rokProdukcji, decimal cenaDobowa, int pojemnoscSilnika)
                : base(marka, model, rokProdukcji, cenaDobowa)
            {
                this.pojemnoscSilnika = pojemnoscSilnika;
            }

            public override string WyswietlInformacje()
            {
                return base.WyswietlInformacje() + $"\nPojemnosc silnika: {pojemnoscSilnika} cm3";
            }

            public override decimal ObliczKosztWypozyczenia(int liczbaDni)
            {
                decimal koszt = base.ObliczKosztWypozyczenia(liczbaDni);

                if (pojemnoscSilnika > 600) koszt += 30 * liczbaDni;

                return koszt;
            }
        }

        public MainPage()
        {
            InitializeComponent();
        }

        private void ZaladujPojazdy(object? sender, EventArgs e)
        {
            List<Pojazd> pojazdy = new()
            {
                new Samochod("Toyota", "Corolla", 2020, 120, 50),
                new Samochod("Forg", "S-Max", 2018, 150, 70),
                new Motocykl("Yamaha", "MT-07", 2020, 90, 67),
                new Motocykl("Honda", "CB500F", 2020, 80, 66)
            };
            Wynik.Text = "";
            decimal suma = 0;
            foreach (var p in pojazdy)
            {
                decimal koszt = p.ObliczKosztWypozyczenia(7); 
                Wynik.Text += p.WyswietlInformacje() + $"\n Koszt na 7 dni: {koszt} zl";
                suma += koszt;
            }
            Wynik.Text += $"\n Suma wszystkich pojazdow: {suma} zl";

        }
    }
}
