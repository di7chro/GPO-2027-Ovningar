// Uppgift 4.3.5
// Skapa en meny med val 1 för att öka en räknare, val 2 för att visa räknaren och 0 för att avsluta.

int raknare = 0;
string val = "";
while (val != "0") {
    Console.WriteLine("1. Öka  2. Visa  0. Avsluta");
    val = Console.ReadLine();
    if (val == "1") {
        raknare++;
    }
    else if (val == "2") {
        Console.WriteLine(raknare);
    }
}
