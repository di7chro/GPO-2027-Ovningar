// Uppgift 5.1.1
// Fråga efter ett heltal och använd try/catch (FormatException) för att visa ett begripligt felmeddelande om användaren skriver text.

try {
    Console.Write("Heltal: ");
    int tal = int.Parse(Console.ReadLine());
    Console.WriteLine(tal);
}
catch (FormatException) {
    Console.WriteLine("Du måste ange ett heltal.");
}
