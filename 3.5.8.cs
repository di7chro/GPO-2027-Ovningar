// Uppgift 3.5.8
// Skapa en metod ArPalindrom som returnerar true om texten är likadan framifrån och bakifrån. Jämför exakt inklusive stora/små bokstäver.

Console.WriteLine(ArPalindrom("radar"));

bool ArPalindrom(string text) {
    for (int i = 0; i < text.Length / 2; i++) {
        if (text[i] != text[text.Length - 1 - i]) {
            return false;
        }
    }
    return true;
}
