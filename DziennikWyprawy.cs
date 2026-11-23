class DziennikWyprawy {
    private const int LICZBA_POKOI = 4;
    private const int MAKS_WPISOW = 3;

    private bool[] _odwiedzone = new bool[LICZBA_POKOI];

    private string[] _wpisy = new string[MAKS_WPISOW];

    public int LiczbaWpisow {get; private set;}

    public DziennikWyprawy() {
        Reset();
    }

    public void Reset() {
        for (int i = 0; i < _odwiedzone.Length; i++) {
            _odwiedzone[i] = false;
        }

        _odwiedzone[0] = true;

        for (int i = 0; i <_wpisy.Length; i++) {
            _wpisy[i] = "";
        }

        LiczbaWpisow = 0;
    }

    public void Odwiedz (int numer) {
        if (numer < 1 || numer > 4) {
            return;
        }

        _odwiedzone[numer - 1] = true;
    }

    public bool CzyOdwiedzono (int numer) {
        if (numer < 1 || numer > 4) {
            return false;
        }

        return _odwiedzone[numer - 1];
    }

    public int LiczbaOdwiedzonych {
        get {
            int wynik = 0;

            for (int i = 0; i < _odwiedzone.Length; i++) {
                if (_odwiedzone[i]) {
                    wynik++;
                }
            }

            return wynik;
        }
    }

    public void DodajWpis(string? tresc) {
        if (tresc == null) {
            return;
        }

        string oczyszczony = tresc.Trim();

        if (oczyszczony == "") {
            return;
        }

        if (LiczbaWpisow < MAKS_WPISOW) {
            _wpisy[LiczbaWpisow] = oczyszczony;
            LiczbaWpisow++;
        } else {
            for (int i = 0; i < _wpisy.Length - 1; i++) {
                _wpisy[i] = _wpisy[i + 1];
            }

            _wpisy[MAKS_WPISOW - 1] = oczyszczony;
        }
    }

    public string PobierzWpis(int indeks) {
        if (indeks < 0 || indeks >= LiczbaWpisow) {
            return "";
        }
        
        return _wpisy[indeks];
    }
}