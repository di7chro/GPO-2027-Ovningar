// Uppgift 4.3.2
// Skapa en meny med valen a, b och 0. Använd switch för att skriva ut valt alternativ och ett felmeddelande för andra val. Upprepa tills 0.

string val = "";
while (val != "0") {
    Console.WriteLine("a, b eller 0: ");
    val = Console.ReadLine();
    switch (val) {
        case "a": Console.WriteLine("Alternativ A"); break;
        case "b": Console.WriteLine("Alternativ B"); break;
        case "0": break;
        default: Console.WriteLine("Ogiltigt val"); break;
    }
}
