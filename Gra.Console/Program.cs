
using Wyprawa.Core;

Gra gra = new Gra();

StartKomunikat();

while (true)
{
    Console.Write("> ");

    string? wejscie = Console.ReadLine();

    if (wejscie == null)
    {
        Console.WriteLine("Koniec wejscia. Zamykam program.");
        break;
    }

    string polecenie = wejscie.Trim().ToLowerInvariant();

    if (polecenie == "koniec")
    {
        Console.WriteLine("Do zobaczenia!");
        break;
    }

    if (polecenie == "")
    {
        Console.WriteLine("Wpisz polecenie albo pomoc.");
        continue;
    }

    switch (polecenie)
    {
        case "start":
            gra.Start();
            StartKomunikat();
            break;

        case "pomoc":
            Pomoc();
            break;

        case "status":
            Status();
            break;

        case "lewo":
            PokazWynik(gra.Idz("lewo"));
            break;

        case "prawo":
            PokazWynik(gra.Idz("prawo"));
            break;

        case "karta":
        case "bezpiecznik":
        case "napraw":
        case "wyjdz":
            PokazWynik(gra.Akcja(polecenie));
            break;

        case "mozliwe":
            Mozliwe();
            break;

        case "mapa":
            Mapa();
            break;

        case "odkrycia":
            Odkrycia();
            break;

        case "dziennik":
            Dziennik();
            break;

        case "opis":
            Opis();
            break;

        default:
            Console.WriteLine("Nieznane polecenie. Wpisz pomoc.");
            break;
    }
}

void StartKomunikat()
{
    Console.WriteLine("UCIECZKA Z SERWEROWNI: PIATEK, 16:59.");
    Console.WriteLine("Administrator napisal: u mnie dziala. Drzwi twierdza inaczej.");
    Console.WriteLine("Masz " + gra.Energia + " energii. Wpisz pomoc.");
    Opis();
}

void PokazWynik(WynikOperacji wynik)
{
    Console.WriteLine(wynik.Komunikat);

    if (wynik.UdaloSie)
        Console.WriteLine("Pokoj: " + gra.Pokoj);
}

void Mozliwe()
{
    bool cosMozna = false;

    Console.WriteLine("Dostepne czynnosci:");

    if (gra.CzyMoznaIsc("lewo"))
    {
        Console.WriteLine("- lewo");
        cosMozna = true;
    }

    if (gra.CzyMoznaIsc("prawo"))
    {
        Console.WriteLine("- prawo");
        cosMozna = true;
    }

    string[] akcje =
    {
        "karta", "bezpiecznik", "napraw", "wyjdz"
    };

    foreach (string akcja in akcje)
    {
        if (gra.CzyMoznaWykonac(akcja))
        {
            Console.WriteLine("- " + akcja);
            cosMozna = true;
        }
    }

    if (!cosMozna)
        Console.WriteLine("Brak dostepnych czynnosci.");
}

void Status()
{
    Console.WriteLine("Pokoj: " + gra.Pokoj);
    Console.WriteLine("Nazwa: " + gra.NazwaPokoju(gra.Pokoj));
    Console.WriteLine("Energia: " + gra.Energia + "/" + gra.EnergiaPoczatkowa);
    Console.WriteLine("Odkryte pokoje: " + gra.LiczbaOdwiedzonych + "/4");
    Console.WriteLine("Karta: " + gra.Karta);
    Console.WriteLine("Bezpiecznik: " + gra.Bezpiecznik);
    Console.WriteLine("Zasilanie: " + gra.Zasilanie);
    Console.WriteLine("Koniec: " + gra.Koniec);
    Console.WriteLine("Wygrana: " + gra.Wygrana);
}

void Mapa()
{
    for (int i = 1; i <= 4; i++)
    {
        Console.Write($"{i}. {gra.NazwaPokoju(i)} - ");

        Console.Write(gra.CzyOdwiedzono(i) ? "Odkryty" : "Nieodkryty");

        if (i == gra.Pokoj)
            Console.Write(" <-- jestes tutaj");

        Console.WriteLine();
    }
}

void Odkrycia()
{
    Console.WriteLine("Odkryte pokoje:");

    for (int i = 1; i <= 4; i++)
    {
        if (gra.CzyOdwiedzono(i))
            Console.WriteLine(i + ". " + gra.NazwaPokoju(i));
    }

    Console.WriteLine("Liczba odkrytych pokoi: " + gra.LiczbaOdwiedzonych + "/4");
}

void Dziennik()
{
    Console.WriteLine("Ostatnie czynnosci:");

    if (gra.LiczbaWpisow == 0)
    {
        Console.WriteLine("Historia jest pusta.");
        return;
    }

    for (int i = 0; i < gra.LiczbaWpisow; i++)
        Console.WriteLine((i + 1) + ". " + gra.PobierzWpis(i));
}

void Opis()
{
    Console.WriteLine("Jestes w: " + gra.NazwaPokoju(gra.Pokoj));

    switch (gra.Pokoj)
    {
        case 1:
            Console.WriteLine(gra.Karta
                ? "Karty nie ma na biurku"
                : "Karta jest na biurku");
            break;

        case 2:
            Console.WriteLine(gra.Bezpiecznik || gra.Zasilanie
                ? "Bezpiecznika nie ma na polce"
                : "Bezpiecznik jest na polce");
            break;

        case 3:
            Console.WriteLine(gra.Zasilanie
                ? "Zasilanie jest wlaczone"
                : "Zasilanie jest wylaczone");
            break;

        case 4:
            Console.WriteLine(gra.Karta ? "Masz karte" : "Nie masz karty");
            Console.WriteLine(gra.Zasilanie
                ? "Zasilanie jest wlaczone"
                : "Zasilanie jest wylaczone");
            break;
    }
}

void Pomoc()
{
    Console.WriteLine("POLECENIA:");
    Console.WriteLine("start - nowa gra");
    Console.WriteLine("status - stan gry");
    Console.WriteLine("mapa - mapa budynku");
    Console.WriteLine("opis - opis pokoju");
    Console.WriteLine("odkrycia - odkryte pokoje");
    Console.WriteLine("dziennik - historia czynnosci");
    Console.WriteLine("mozliwe - pokaz dostepne ruchy i akcje");
    Console.WriteLine("lewo, prawo - ruch");
    Console.WriteLine("karta - zabierz karte");
    Console.WriteLine("bezpiecznik - zabierz bezpiecznik");
    Console.WriteLine("napraw - napraw zasilanie");
    Console.WriteLine("wyjdz - otworz drzwi");
    Console.WriteLine("koniec - zamknij program");
}
