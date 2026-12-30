// Uppgift 4.3.3
// Skapa en meny med val 1 för att lägga till ett namn i en lista, val 2 för att visa alla namn och 0 för att avsluta.

List<string> namn = new List<string>();
string val = "";
while (val != "0") {
    Console.WriteLine("1. Lägg till  2. Visa  0. Avsluta");
    val = Console.ReadLine();
    if (val == "1") {
        namn.Add(Console.ReadLine());
    }
    else if (val == "2") {
        foreach (string n in namn) {
            Console.WriteLine(n);
        }
    }
}
