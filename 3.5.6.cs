// Uppgift 3.5.6
// Skapa en metod BaraSiffror som returnerar true om en icke-tom sträng bara innehåller siffror.

Console.WriteLine(BaraSiffror("1234"));
Console.WriteLine(BaraSiffror("12a"));

bool BaraSiffror(string text) {
    if (text.Length == 0) {
        return false;
    }
    foreach (char tecken in text) {
        if (!char.IsDigit(tecken)) {
            return false;
        }
    }
    return true;
}
