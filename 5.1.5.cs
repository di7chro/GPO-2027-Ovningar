// Uppgift 5.1.5
// Skapa en lista med namn. Fråga efter ett namn och lägg bara till det om det inte är tomt eller enbart blanksteg.

List<string> namn = new List<string>();
Console.Write("Namn: ");
string nytt = Console.ReadLine();
if (string.IsNullOrWhiteSpace(nytt)) {
    Console.WriteLine("Ange ett namn.");
}
else {
    namn.Add(nytt.Trim());
    Console.WriteLine("Namnet är sparat.");
}
