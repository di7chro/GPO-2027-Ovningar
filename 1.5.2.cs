// Uppgift 1.5.2
// Läs in ett heltal. Skriv Positivt, Negativt eller Noll beroende på värdet.

int tal = int.Parse(Console.ReadLine());
if (tal > 0) {
    Console.WriteLine("Positivt");
}
else if (tal < 0) {
    Console.WriteLine("Negativt");
}
else {
    Console.WriteLine("Noll");
}
