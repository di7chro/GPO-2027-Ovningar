// Uppgift 4.1.3
// Skriv tre namn på varsin rad till namn.txt med File.WriteAllLines.

string[] namn = { "Anna", "Erik", "Sara" };
File.WriteAllLines("namn.txt", namn);
