// Uppgift 1.5.6
// Läs in ålder och om personen har biljett (ja/nej). Skriv Välkommen om åldern är minst 18 och svaret är ja. Annars skriv Nekad.

int alder = int.Parse(Console.ReadLine());
string biljett = Console.ReadLine();
if (alder >= 18 && biljett == "ja") {
    Console.WriteLine("Välkommen");
}
else {
    Console.WriteLine("Nekad");
}
