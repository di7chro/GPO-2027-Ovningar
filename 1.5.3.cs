// Uppgift 1.5.3
// Läs in ett provresultat 0–50. Skriv VG vid minst 40, G vid minst 25, annars U. Anta giltigt intervall.

int poang = int.Parse(Console.ReadLine());
if (poang >= 40) {
    Console.WriteLine("VG");
}
else if (poang >= 25) {
    Console.WriteLine("G");
}
else {
    Console.WriteLine("U");
}
