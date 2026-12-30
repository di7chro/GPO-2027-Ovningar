// Uppgift 3.5.3
// Skapa en metod RaknaA som räknar hur många små a som finns i en text. Testa med banan.

Console.WriteLine(RaknaA("banan"));

int RaknaA(string text) {
    int antal = 0;
    foreach (char tecken in text) {
        if (tecken == 'a') {
            antal++;
        }
    }
    return antal;
}
