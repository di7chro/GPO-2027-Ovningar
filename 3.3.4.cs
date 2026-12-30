// Uppgift 3.3.4
// Skapa en metod NollstallForsta som tar en int-array och ändrar första elementet till 0. Visa arrayen efter anropet.

int[] tal = { 5, 6, 7 };
NollstallForsta(tal);
Console.WriteLine(tal[0]);

void NollstallForsta(int[] varden) {
    varden[0] = 0;
}
