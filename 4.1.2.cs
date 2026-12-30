// Uppgift 4.1.2
// Läs innehållet i hej.txt med File.ReadAllText och skriv ut det. Anta att filen finns.

string text = File.ReadAllText("hej.txt");
Console.WriteLine(text);
