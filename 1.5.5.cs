// Uppgift 1.5.5
// Fråga efter en bokstav a, b eller c. Använd switch för att skriva Apelsin, Banan respektive Citron. Annars skriv Okänt.

string val = Console.ReadLine();
switch (val) {
    case "a": Console.WriteLine("Apelsin"); break;
    case "b": Console.WriteLine("Banan"); break;
    case "c": Console.WriteLine("Citron"); break;
    default: Console.WriteLine("Okänt"); break;
}
