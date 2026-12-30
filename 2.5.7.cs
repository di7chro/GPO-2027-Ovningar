// Uppgift 2.5.7
// Läs ett filnamn och skriv Textfil om det slutar på .txt, annars Annan fil.

string filnamn = Console.ReadLine();
if (filnamn.EndsWith(".txt")) {
    Console.WriteLine("Textfil");
}
else {
    Console.WriteLine("Annan fil");
}
