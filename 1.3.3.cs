// Uppgift 1.3.3
// Fråga efter antal varor och styckpris som heltal. Skriv ut totalpriset. Anta giltig inmatning.

Console.Write("Antal: ");
int antal = int.Parse(Console.ReadLine());
Console.Write("Styckpris: ");
int pris = int.Parse(Console.ReadLine());
Console.WriteLine("Totalt: " + antal * pris);
