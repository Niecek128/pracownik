try
{
    if (File.Exists("./praca.txt"))
    {
        File.AppendAllText("./praca.txt", "Jan Kowalski ");
    }
    else
    {
        File.WriteAllText("./praca.txt", "");
    }
    Console.WriteLine();
    string text = File.ReadAllText("./praca.txt");
    Console.WriteLine(text);
}
catch (FileNotFoundException ex)
{
    Console.WriteLine($"Nie znaleziono pliku.\nKod błędu{ex.Message}");
}