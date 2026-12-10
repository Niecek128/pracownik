using System;
using System.Collections.Generic;
using System.Text;

namespace Praca_big
{
    public class Praca
    {
        public Praca(string imie, string nazwisko, int wiek, string stanowisko, bool zatrudnienie)
        {
            Imie = imie;
            Nazwisko = nazwisko;
            Wiek = wiek;
            Stanowisko = stanowisko;
            Zatrudnienie = zatrudnienie;
        }

        public string Imie { get; set; }
        public string Nazwisko { get; set; }
        public int Wiek { get; set; }
        public string Stanowisko { get; set; }
        public bool Zatrudnienie { get; set; }


    }
}
