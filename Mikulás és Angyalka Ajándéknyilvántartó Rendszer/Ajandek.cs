using System;
using System.Collections.Generic;
using System.Text;

namespace Mikulás_és_Angyalka_Ajándéknyilvántartó_Rendszer
{
    internal class Ajandek
    {
        public string Kod { get; set; }
        public string Megnevezes { get; set; }
        public string Kategoria { get; set; }
        public int EgysegAr { get; set; }
        public int KeszletDb { get; set; }

        public Ajandek(string sor)
        {
            string[] adatok = sor.Split(';');
            Kod = adatok[0];
            Megnevezes = adatok[1];
            Kategoria = adatok[2];
            EgysegAr = int.Parse(adatok[3]);
            KeszletDb = int.Parse(adatok[4]);
        }
        public int KeszletErtek()
        {
            return EgysegAr * KeszletDb;
        }
        public bool KategoriaEgyezik(string keresettKategoria)
        {
            return Kategoria.ToUpper() == keresettKategoria.ToUpper();
        }
        public override string ToString()
        {
            return $"[{Kod}] {Megnevezes} ({Kategoria}) - Ár: {EgysegAr} Ft | Készlet: {KeszletDb} db";
        }
    }
}
