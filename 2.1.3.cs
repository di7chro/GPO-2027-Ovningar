// Uppgift 2.1.3
// Använd do-while för att fråga efter ett ord tills användaren skriver stopp.

string ord;
do {
    Console.Write("Skriv ett ord (stopp avslutar): ");
    ord = Console.ReadLine();
} while (ord != "stopp");
