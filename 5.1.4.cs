// Uppgift 5.1.4
// Läs ett filnamn och visa innehållet. Fånga FileNotFoundException om filen saknas.

Console.Write("Filnamn: ");
string fil = Console.ReadLine();
try {
    Console.WriteLine(File.ReadAllText(fil));
}
catch (FileNotFoundException) {
    Console.WriteLine("Filen finns inte.");
}
