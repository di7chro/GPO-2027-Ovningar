// Uppgift 4.5.6
// Använd Array.Sort för att sortera samma array { 5, 1, 4, 2 }. Skriv ut resultatet och jämför mängden kod med din bubble sort.

int[] tal = { 5, 1, 4, 2 };
Array.Sort(tal);
foreach (int varde in tal) {
    Console.WriteLine(varde);
}
