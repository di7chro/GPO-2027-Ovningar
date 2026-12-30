// Uppgift 4.3.1
// Skapa en meny som visar 1. Hälsa och 0. Avsluta. Menyn ska upprepas tills användaren väljer 0.

string val = "";
while (val != "0") {
    Console.WriteLine("1. Hälsa");
    Console.WriteLine("0. Avsluta");
    val = Console.ReadLine();
    if (val == "1") {
        Console.WriteLine("Hej!");
    }
}
