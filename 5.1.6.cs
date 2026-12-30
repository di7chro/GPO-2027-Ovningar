// Uppgift 5.1.6
// Skapa en enkel meny med 1 Lägg till namn, 2 Visa namn, 0 Avsluta. Ge ett tydligt meddelande för ogiltiga val.

List<string> namn = new List<string>();
string val = "";
while (val != "0") {
    Console.WriteLine("1. Lägg till  2. Visa  0. Avsluta");
    val = Console.ReadLine();
    switch (val) {
        case "1":
            Console.Write("Namn: ");
            namn.Add(Console.ReadLine());
            break;
        case "2":
            foreach (string n in namn) {
                Console.WriteLine(n);
            }
            break;
        case "0": break;
        default: Console.WriteLine("Välj 1, 2 eller 0."); break;
    }
}
