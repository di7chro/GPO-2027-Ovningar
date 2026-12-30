// Uppgift 3.1.7
// Skapa en metod SkrivTreGanger som tar en text och skriver ut den tre gånger med en loop.

SkrivTreGanger("Öva!");

void SkrivTreGanger(string text) {
    for (int i = 0; i < 3; i++) {
        Console.WriteLine(text);
    }
}
