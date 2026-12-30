// Uppgift 2.3.3
// Skapa en lista med Mjölk, Ost, Bröd. Ta bort Ost med Remove och skriv ut listan.

List<string> varor = new List<string> { "Mjölk", "Ost", "Bröd" };
varor.Remove("Ost");
foreach (string vara in varor) {
    Console.WriteLine(vara);
}
