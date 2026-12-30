// Uppgift 3.3.1
// Skapa en metod Max som tar två heltal och returnerar det största. Testa med 8 och 13.

Console.WriteLine(Max(8, 13));

int Max(int a, int b) {
    if (a > b) {
        return a;
    }
    return b;
}
