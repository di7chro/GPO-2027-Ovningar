// Uppgift 4.1.7
// Skapa mappen MinMapp med Directory.CreateDirectory och skriv en fil data.txt i den. Använd Path.Combine.

Directory.CreateDirectory("MinMapp");
string fil = Path.Combine("MinMapp", "data.txt");
File.WriteAllText(fil, "Exempeldata");
