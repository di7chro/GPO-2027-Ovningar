// Uppgift 2.3.4
// Skapa listan { 8, 3, 5, 1 }. Sortera med Sort och skriv ut talen.

List<int> tal = new List<int> { 8, 3, 5, 1 };
tal.Sort();
foreach (int varde in tal) {
    Console.WriteLine(varde);
}
