// Uppgift 2.1.6
// Räkna hur många tal i arrayen { 2, 9, 12, 5, 18 } som är större än 10.

int[] tal = { 2, 9, 12, 5, 18 };
int antal = 0;
foreach (int varde in tal) {
    if (varde > 10) {
        antal++;
    }
}
Console.WriteLine(antal);
