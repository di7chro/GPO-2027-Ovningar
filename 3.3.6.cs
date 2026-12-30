// Uppgift 3.3.6
// Skapa en rekursiv metod Nedrakning som skriver talen från 5 till 1. Använd ett basfall.

Nedrakning(5);

void Nedrakning(int n) {
    if (n < 1) {
        return;
    }
    Console.WriteLine(n);
    Nedrakning(n - 1);
}
