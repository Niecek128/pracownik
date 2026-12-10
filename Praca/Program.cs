using Praca_big;
using System.Text.Json;
using System.IO;
Praca Pracownik1 = new("Grzegorz", "Brzęczyszczykiewicz", 52, "brak", false);
string json = JsonSerializer.Serialize(Pracownik1);
File.WriteAllText("./pracownik.json", json);
string json1 = File.ReadAllText("./pracownik.json");
Praca Pracownik3 = JsonSerializer.Deserialize<Praca>(json1);
Console.WriteLine(Pracownik2.Imie + " " + Pracownik2.Nazwisko);