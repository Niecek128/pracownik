using Praca_big;
using System.Text.Json;
using System.IO;
Praca Pracownik1 = new("Grzegorz", "Brzęczyszczykiewicz", 52, "brak", false);
Praca Pracownik2 = new("Jan", "Kowalski", 23, "programista", true);
List<Praca> pracownicy = new List<Praca>();
pracownicy.Add(Pracownik1);
pracownicy.Add(Pracownik2);
string json = JsonSerializer.Serialize(Pracownik1);
File.WriteAllText("./pracownik.json", json);
string json1 = File.ReadAllText("./pracownik.json");
Praca Pracownik3 = JsonSerializer.Deserialize<Praca>(json1);
Console.WriteLine(Pracownik2.Imie + " " + Pracownik2.Nazwisko);
string json_lista = File.ReadAllText("pracownik.json");
List<Praca> lista_pracownikow = JsonSerializer.Deserialize<List<Praca>>(json_lista);
foreach (Praca item in lista_pracownikow)
{
    Console.WriteLine($"Imię:{item.Imie}\n" +
        $"Nazwisko: {item.Nazwisko}\n" +
        $"Wiek: {item.Wiek}\n" +
        $"Stanowisko: {item.Stanowisko}\n" +
        (item.Zatrudnienie ? "Tak" : "Nie")
        );
    Console.WriteLine("======================");
    Console.WriteLine("Update:");
    ReadHouse("pracownik.json");
    lista_pracownikow[0].Wiek = 34;
    File.WriteAllText("pracownicy.json", JsonSerializer.Serialize(lista_pracownikow));

    Console.WriteLine("Delete:");
    ReadHouse("pracownik.json");
    lista_pracownikow.RemoveAt(1);
    File.WriteAllText("pracownik.json", JsonSerializer.Serialize(lista_pracownikow));
    ReadHouse("pracownik.json");
}
void ReadHouse (string lokalizacja)
{
    Console.WriteLine("========Pracownicy========");
    try
    {



    }
    catch
    {
    }
}