namespace Wyprawa.Core;

public class Gra {
    private DziennikWyprawy _dziennik = new DziennikWyprawy();

    public int EnergiaPoczatkowa { get; }
    public int Pokoj { get; private set; }
    public int Energia { get; private set; }
    public bool Karta { get; private set; }
    public bool Bezpiecznik { get; private set; }
    public bool Zasilanie { get; private set; }
    public bool Koniec { get; private set; }
    public bool Wygrana { get; private set; }

    public int LiczbaOdwiedzonych {
        get {
            return _dziennik.LiczbaOdwiedzonych;
        }
    }

    public int LiczbaWpisow {
        get {
            return _dziennik.LiczbaWpisow;
        }
    }

    private string[] _nazwyPokoi = {
        "Recepcja", "Magazyn", "Serwerownia", "Wyjscie"
    };

    public Gra(int energiaPoczatkowa = 10) {
        EnergiaPoczatkowa = energiaPoczatkowa < 1 ? 10 : energiaPoczatkowa;
        Start();
    }

    public void Start() {
        Pokoj = 1;
        Energia = EnergiaPoczatkowa;

        Karta = false;
        Bezpiecznik = false;
        Zasilanie = false;
        Koniec = false;
        Wygrana = false;

        _dziennik.Reset();
    }

    private void ZakonczTure() {
        if (Energia > 0) {
            Energia--;
        }

        if (Wygrana) {
            Koniec = true;
        } else if (Energia <= 0) {
            Koniec = true;
        }
    }

    public bool CzyMoznaIsc(string? kierunek) {
        if (Koniec || Energia <= 0) {
            return false;
        }

        if (kierunek == "prawo") {
            return Pokoj < 4;
        }

        if (kierunek == "lewo") {
            return Pokoj > 1;
        }

        return false;
    }

    public WynikOperacji Idz(string? kierunek) {
        if (!CzyMoznaIsc(kierunek)) {
            return new WynikOperacji(false, "Nie mozna przejsc w tym kierunku.");
        }

        if (kierunek == "prawo") {
            Pokoj++;
        } else {
            Pokoj--;
        }

        _dziennik.Odwiedz(Pokoj);
        _dziennik.DodajWpis($"Ruch do pokoju {Pokoj}");

        ZakonczTure();

        return new WynikOperacji(true, $"Przeszedles do pokoju {Pokoj}. Pozostala energia: {Energia}");
    }

    public bool CzyMoznaWykonac(string? co) {
        if (Koniec || Energia <= 0) {
            return false;
        }

        switch (co) {
            case "karta":
                return Pokoj == 1 && !Karta;

            case "bezpiecznik":
                return Pokoj == 2 && !Bezpiecznik && !Zasilanie;

            case "napraw":
                return Pokoj == 3 && Bezpiecznik && !Zasilanie;

            case "wyjdz":
                return Pokoj == 4 && Karta && Zasilanie;

            default:
                return false;
        }
    }

    public WynikOperacji Akcja(string? co) {
        if (!CzyMoznaWykonac(co)) {
            return new WynikOperacji(false, "Nie mozna wykonac tej akcji.");
        }

        string komunikat;

        switch (co) {
            case "karta":
                Karta = true;
                _dziennik.DodajWpis("Zabrano karte");
                komunikat = "Zabierasz karte.";
                break;

            case "bezpiecznik":
                Bezpiecznik = true;
                _dziennik.DodajWpis("Zabrano bezpiecznik");
                komunikat = "Zabrano bezpiecznik.";
                break;

            case "napraw":
                Bezpiecznik = false;
                Zasilanie = true;
                _dziennik.DodajWpis("Naprawiono zasilanie");
                komunikat = "Naprawiono zasilanie.";
                break;

            case "wyjdz":
                Wygrana = true;
                _dziennik.DodajWpis("Udane wyjscie");
                komunikat = "WYGRANA! Drzwi otwarte. Weekend uratowany.";
                break;

            default:
                return new WynikOperacji(false, "Nieznana akcja.");
        }

        ZakonczTure();

        return new WynikOperacji(true, $"{komunikat} Pozostala energia: {Energia}");
    }

    public bool CzyOdwiedzono(int numer) {
        return _dziennik.CzyOdwiedzono(numer);
    }

    public string PobierzWpis(int indeks) {
        return _dziennik.PobierzWpis(indeks);
    }

    public string NazwaPokoju(int numer) {
        if (numer < 1 || numer > 4) {
            return "Nieznany pokoj";
        }

        return _nazwyPokoi[numer - 1];
    }
}
