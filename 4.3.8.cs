// Uppgift 4.3.8
// Utöka en meny för en inköpslista med val 1 Lägg till, 2 Visa, 3 Ta bort med varans namn och 0 Avsluta.

List<string> varor = new List<string>();
string val = "";
while (val != "0") {
    Console.WriteLine("1. Lägg till  2. Visa  3. Ta bort  0. Avsluta");
    val = Console.ReadLine();
    switch (val) {
        case "1":
            Console.Write("Vara: ");
            varor.Add(Console.ReadLine());
            break;
        case "2":
            foreach (string vara in varor) {
                Console.WriteLine(vara);
            }
            break;
        case "3":
            Console.Write("Ta bort: ");
            varor.Remove(Console.ReadLine());
            break;
        case "0": break;
        default: Console.WriteLine("Ogiltigt val"); break;
    }
}
