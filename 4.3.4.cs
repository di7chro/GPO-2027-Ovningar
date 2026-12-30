// Uppgift 4.3.4
// Skapa en meny med val 1 för att skriva ut ett slumpmässigt tal mellan 1 och 6 och 0 för att avsluta.

Random slump = new Random();
string val = "";
while (val != "0") {
    Console.WriteLine("1. Slå tärning  0. Avsluta");
    val = Console.ReadLine();
    if (val == "1") {
        Console.WriteLine(slump.Next(1, 7));
    }
}
