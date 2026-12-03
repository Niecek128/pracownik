try
{
    if (File.Exists("./praca.txt"))
    {
        File.WriteAllText("./praca.txt", "");
    }
    else
    {
        File.WriteAllText("./praca.txt", "");
    }
    Console.ReadLine();
    string text = File.ReadAllText("./praca.txt");
    Console.Read(text);
}
catch (FileNotFoundException ex)
{
    Console.WriteLine($"Nie znaleziono pliku.\nKod błędu{ex.Message}");
}