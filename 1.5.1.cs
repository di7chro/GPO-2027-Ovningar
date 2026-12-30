// Uppgift 1.5.1
// Fråga efter en ålder. Skriv Myndig om åldern är minst 18, annars Inte myndig. Anta giltigt heltal.

int alder = int.Parse(Console.ReadLine());
if (alder >= 18) {
    Console.WriteLine("Myndig");
}
else {
    Console.WriteLine("Inte myndig");
}
