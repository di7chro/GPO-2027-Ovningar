// Uppgift 4.3.7
// Skapa en meny där varje alternativ anropar en egen lokal metod: 1 ska hälsa, 2 ska visa datum och 0 avslutar.

string val = "";
while (val != "0") {
    Console.WriteLine("1. Hälsa  2. Datum  0. Avsluta");
    val = Console.ReadLine();
    if (val == "1") {
        Halsa();
    }
    else if (val == "2") {
        VisaDatum();
    }
}

void Halsa() {
    Console.WriteLine("Hej!");
}

void VisaDatum() {
    Console.WriteLine(DateTime.Today.ToShortDateString());
}
