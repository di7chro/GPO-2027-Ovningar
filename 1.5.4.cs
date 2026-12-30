// Uppgift 1.5.4
// Fråga efter temperatur. Skriv Frost om den är under 0, annars Ingen frost.

int temperatur = int.Parse(Console.ReadLine());
if (temperatur < 0) {
    Console.WriteLine("Frost");
}
else {
    Console.WriteLine("Ingen frost");
}
