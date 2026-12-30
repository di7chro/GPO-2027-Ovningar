// Uppgift 2.3.5
// Läs ett namn från konsolen och kontrollera med Contains om det finns i listan Anna, Erik, Sara.

List<string> namn = new List<string> { "Anna", "Erik", "Sara" };
string sok = Console.ReadLine();
Console.WriteLine(namn.Contains(sok) ? "Finns" : "Finns inte");
