// Uppgift 2.1.8
// Skapa arrayen { 9, 1, 4, 2 }. Sortera den med Array.Sort och skriv ut värdena i ordning.

int[] tal = { 9, 1, 4, 2 };
Array.Sort(tal);
foreach (int varde in tal) {
    Console.WriteLine(varde);
}
