// Uppgift 4.1.4
// Läs namn.txt med File.ReadAllLines och skriv ut en numrerad lista. Anta att filen finns.

string[] namn = File.ReadAllLines("namn.txt");
for (int i = 0; i < namn.Length; i++) {
    Console.WriteLine($"{i + 1}. {namn[i]}");
}
