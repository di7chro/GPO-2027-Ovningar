// Uppgift 4.1.8
// Skapa en fil personer.csv med raderna Anna,20 och Erik,25. Läs sedan filen och skriv ut namn och ålder med Split.

File.WriteAllLines("personer.csv", new string[] { "Anna,20", "Erik,25" });
string[] rader = File.ReadAllLines("personer.csv");
foreach (string rad in rader) {
    string[] delar = rad.Split(',');
    Console.WriteLine($"{delar[0]} är {delar[1]} år");
}
