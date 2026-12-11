using Ajandeknyilvantarto;
using System.Text;


string fajlNev = "ajandekok.txt";
if (!File.Exists(fajlNev))
{
    Console.WriteLine($"Hiba: A '{fajlNev}' fájl nem található");
    return;
}
List<Ajandek> ajandekok = new List<Ajandek>();
string[] sorok = File.ReadAllLines(fajlNev);
foreach(string sor in sorok)
{
    if (string.IsNullOrWhiteSpace(sor))
    {
        ajandekok.Add(new Ajandek(sor));
    }
}
Console.WriteLine("Karácsonyi ajándéknyilvántartó");
foreach(Ajandek ajandek in ajandekok)
{
    Console.WriteLine(ajandek.ToString());
}
Console.WriteLine("\nRaktárstatisztikák");

int osszesDarab = ajandekok.Sum(x => x.KeszletDb);
Console.WriteLine($"Összes ajándék a raktárban: {osszesDarab} db");

double atlagEgysegar = ajandekok.Average(x => x.Egysegar);
Console.WriteLine($"Átlagos egységár: {atlagEgysegar:N0} Ft");

int legolcsobbAr = ajandekok.Min(x => x.Egysegar);
Console.WriteLine($"Legolcsóbb ajándék ára: {legolcsobbAr:N0} Ft");

int legnagyobbKeszlet = ajandekok.Max(x => x.KeszletDb);
Console.WriteLine($"Legnagyobb készletmennyiség: {legnagyobbKeszlet} db");

int jatekDb = ajandekok.Count(x => x.KategoriaEgyezik("Játék"));
Console.WriteLine($"Játék kategóriájú termékek száma: {jatekDb} db");

bool vanHuszEzerFeletti = ajandekok.Any(x => x.Egysegar > 20000);
Console.WriteLine($"Van 20 000 Ft feletti ajándék? {(vanHuszEzerFeletti ? "Igen" : "Nem")}");

Console.WriteLine("\nKategória kereső");
Console.Write("Add meg a keresett ajándék kategóriát: ");
string keresettKategoria = Console.ReadLine() ?? "";

List<Ajandek> talalatok = ajandekok
    .Where(a => a.KategoriaEgyezik(keresettKategoria))
    .ToList();

if (talalatok.Count > 0)
{
    foreach (Ajandek a in talalatok)
    {
        Console.WriteLine($"- [{a.Kod}] {a.Megnevezes} -> Teljes készletérték: {a.KeszletErtek():N0} Ft");
    }
}
else
{
    Console.WriteLine("Nincs ilyen kategóriájú ajándék a raktárban.");
}

Console.WriteLine();

// D) Szűrés és fájlba írás
string kimenetiFajl = "boseges_keszlet.txt";
List<string> bosegesLista = ajandekok
    .Where(a => a.KeszletDb >= 60)
    .Select(a => a.ToString())
    .ToList();

File.WriteAllLines(kimenetiFajl, bosegesLista, Encoding.UTF8);

Console.WriteLine($"Sikeresen elmentve {bosegesLista.Count} db legalább 60 darabos készletű ajándék a '{kimenetiFajl}' fájlba.");
        
