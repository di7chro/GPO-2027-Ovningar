// Uppgift 4.5.5
// Sortera arrayen { 5, 1, 4, 2 } med en egen bubble sort med nästlade loopar och skriv ut resultatet.

int[] tal = { 5, 1, 4, 2 };
for (int i = 0; i < tal.Length - 1; i++) {
    for (int j = 0; j < tal.Length - 1 - i; j++) {
        if (tal[j] > tal[j + 1]) {
            int temp = tal[j];
            tal[j] = tal[j + 1];
            tal[j + 1] = temp;
        }
    }
}
foreach (int varde in tal) {
    Console.WriteLine(varde);
}
