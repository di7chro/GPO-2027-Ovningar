// Uppgift 4.3.6
// Skapa en meny med val 1 för att rensa konsolen med Console.Clear, val 2 för att visa Hej och 0 för att avsluta.

string val = "";
while (val != "0") {
    Console.WriteLine("1. Rensa  2. Hälsa  0. Avsluta");
    val = Console.ReadLine();
    if (val == "1") {
        Console.Clear();
    }
    else if (val == "2") {
        Console.WriteLine("Hej");
    }
}
