// Uppgift 3.3.2
// Skapa en metod Summera som tar en int-array och returnerar summan. Testa med { 2, 4, 6 }.

int[] tal = { 2, 4, 6 };
Console.WriteLine(Summera(tal));

int Summera(int[] varden) {
    int summa = 0;
    foreach (int varde in varden) {
        summa += varde;
    }
    return summa;
}
