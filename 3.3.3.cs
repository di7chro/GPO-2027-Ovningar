// Uppgift 3.3.3
// Skapa en metod RaknaOver som tar en lista med heltal och en gräns och returnerar hur många värden som är större än gränsen.

List<int> tal = new List<int> { 3, 9, 5, 12 };
Console.WriteLine(RaknaOver(tal, 6));

int RaknaOver(List<int> varden, int grans) {
    int antal = 0;
    foreach (int tal in varden) {
        if (tal > grans) {
            antal++;
        }
    }
    return antal;
}
