// Uppgift 3.3.5
// Skapa en metod ForsokAndra som tar int som parameter och sätter parametern till 99. Visa att anroparens int-värde inte ändras.

int tal = 7;
ForsokAndra(tal);
Console.WriteLine(tal); // 7

void ForsokAndra(int varde) {
    varde = 99;
}
