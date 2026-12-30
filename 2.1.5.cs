// Uppgift 2.1.5
// Summera talen i arrayen { 3, 7, 2, 8 } med en for-loop och skriv summan.

int[] tal = { 3, 7, 2, 8 };
int summa = 0;
for (int i = 0; i < tal.Length; i++) {
    summa += tal[i];
}
Console.WriteLine(summa);
