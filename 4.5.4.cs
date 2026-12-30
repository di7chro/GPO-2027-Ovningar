// Uppgift 4.5.4
// Skapa en metod Medel som tar en icke-tom int-array och returnerar medelvärdet som double.

int[] tal = { 4, 6, 8 };
Console.WriteLine(Medel(tal));

double Medel(int[] varden) {
    int summa = 0;
    foreach (int tal in varden) {
        summa += tal;
    }
    return (double)summa / varden.Length;
}
