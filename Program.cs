using AutoKolcsonzo;
using System.Reflection.Metadata;

List<Auto> autok = new List<Auto>();

if (File.Exists("autok.txt"))
{
    foreach(string sor in File.ReadAllLines("autok.txt"))
    {
        if (!string.IsNullOrWhiteSpace(sor))
        {
            Auto auto = new Auto(sor);
            autok.Add(auto);
            Console.WriteLine(auto);
        }
    }
}

int osszKm = autok.Sum(a => a.FutottKm);
double atlagDij = autok.Average(a => a.NapiDij);
int minKm = autok.Min(a => a.FutottKm);
int maxBerlet = autok.Max(a => a.NapiDij);
int db = autok.Count(a => a.KategoriaEgyezik("teherautó"));
bool vanOlcso = autok.Any(a => a.NapiDij < 10000);

Console.WriteLine($"\nÖsszes megtett kilométer:{ osszKm:N0}Km");
Console.WriteLine($"Átlagos napi bérleti díj:{atlagDij:N0}Ft");
Console.WriteLine($"Legkevesebb futott kilométer:{minKm:N0}Km");
Console.WriteLine($"Legmagasabb napi bérleti díj:{ maxBerlet:N0}Ft");
Console.WriteLine($"Teherautók száma a flottában:{db:N0}db");
Console.WriteLine($"Van 10 000 Ft alatti napi díjú autó? {(vanOlcso ? "Igen" : "Nem")}");


//C rész
Console.Write("\nAdd meg a keresett kategóriát (pl. Személyautó, Teherautó, SUV): ");
string keresett = Console.ReadLine();

Console.Write("Hány napra szeretnél autót bérelni? ");

if (int.TryParse(Console.ReadLine(), out int napok) && napok > 0)
{
    bool talalat = false;
    foreach(Auto auto in autok)
    {
        if (auto.KategoriaEgyezik(keresett)==true)
        {
            talalat = true;
            int berletDij = auto.BerlesiDijKalkulator(napok);
            Console.WriteLine($"- {auto.Tipus} [{auto.Rendszam}]: {berletDij} Ft ({napok} napra)");
        }
    }
    if (talalat == false) Console.WriteLine("Nem található ilyen kategóriájú autó");
}
else Console.WriteLine("Nem megfelelő érték!");

//D rész szűrés, írás fájlba
List<string> teherauto = new List<string>();
foreach (Auto auto in autok)
{
    if (auto.KategoriaEgyezik("teherautó"))
    {
        teherauto.Add(auto.ToString());
    }
}
File.WriteAllLines("teherautok.txt", teherauto);
Console.WriteLine($"Sikeresen elmentve {teherauto.Count} db teherautó a 'teherautok.txt' fájlba");
