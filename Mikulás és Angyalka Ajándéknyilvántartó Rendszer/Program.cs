using Mikulás_és_Angyalka_Ajándéknyilvántartó_Rendszer;

List<Ajandek> adatok = new List<Ajandek>();

if (File.Exists("ajandekok.txt"))
{
    foreach(string sor in File.ReadAllLines("ajandekok.txt"))
    {
        if (!string.IsNullOrWhiteSpace(sor))
        {
            Ajandek ajandek = new Ajandek(sor);
            adatok.Add(ajandek);
            Console.WriteLine(ajandek.ToString());
        }
    }

}
else Console.WriteLine("A file nem létezik!");

int osszDb = adatok.Sum(o => o.KeszletDb);
double atlagAr = adatok.Average(a => a.EgysegAr);
int legOl = adatok.Min(o => o.EgysegAr);
int legNa = adatok.Max(n => n.KeszletDb);
int jatek = adatok.Count(j => j.KategoriaEgyezik("játék"));
bool felett = adatok.Any(f => f.EgysegAr > 20000);

Console.WriteLine("\nRaktárstatisztikák");
Console.WriteLine($" Összes ajándék a raktárban: {osszDb} db");
Console.WriteLine($"Átlagos egységár: {atlagAr:N0} Ft");
Console.WriteLine($"Legolcsóbb ajándék ára: {legOl:N0} Ft");
Console.WriteLine($"Legnagyobb készletmennyiség: {legNa} db");
Console.WriteLine($"Játék kategóriájú termékek száma: {jatek} db");
Console.WriteLine($"Van 20 000 Ft feletti ajándék? { (felett ? "Igen" : "Nem")}");

Console.WriteLine("\nKategória kereső");
Console.Write("Add meg a keresett ajándék kategóriát (pl. Játék, Ruházat, Édesség, Könyv: ");
string keresKateg = Console.ReadLine();
bool talalat = false;
foreach (Ajandek ajandek in adatok)
{
    if (ajandek.KategoriaEgyezik(keresKateg))
    { 
        Console.WriteLine($"[{ajandek.Kod}] {ajandek.Megnevezes} -> Teljes készletérték: {ajandek.KeszletErtek():N0} Ft");
        talalat = true;
    }
}

if (!talalat)
{
    Console.WriteLine("Nincs ilyen kategóriájú ajándék a raktárban.");
}

List<string> ki = new List<string>();
foreach (Ajandek ajandek in adatok)
{
    if (ajandek.KeszletDb >= 60)
    {
        ki.Add(ajandek.ToString());
    }
}
int kidb= ki.Count;
File.WriteAllLines("boseges_keszlet.txt", ki);
Console.WriteLine($"\nSikeresen elmentve {kidb} db legalább 60 darabos készletű ajándék a 'boseges_keszlet.txt' fájlba");

