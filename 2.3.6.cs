// Uppgift 2.3.6
// Skapa en lista med fyra färger. Ta bort färgen på index 1 med RemoveAt och skriv ut de kvarvarande.

List<string> farger = new List<string> { "Röd", "Blå", "Grön", "Gul" };
farger.RemoveAt(1);
foreach (string farg in farger) {
    Console.WriteLine(farg);
}
