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