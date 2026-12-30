// Uppgift 4.1.5
// Fråga efter ett filnamn. Kontrollera med File.Exists om filen finns och skriv ett passande meddelande.

string filnamn = Console.ReadLine();
if (File.Exists(filnamn)) {
    Console.WriteLine("Filen finns");
}
else {
    Console.WriteLine("Filen saknas");
}
