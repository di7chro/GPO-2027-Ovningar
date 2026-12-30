// Uppgift 4.1.6
// Skapa en enkel loggbok där användaren skriver en händelse som läggs till i logg.txt utan att tidigare rader försvinner.

Console.Write("Händelse: ");
string handelse = Console.ReadLine();
using (StreamWriter skrivare = new StreamWriter("logg.txt", true)) {
    skrivare.WriteLine(handelse);
}
