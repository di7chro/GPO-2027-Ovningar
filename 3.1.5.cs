// Uppgift 3.1.5
// Skapa en metod ArMyndig som tar ålder och returnerar bool. Skriv ut resultatet för 17 och 20.

Console.WriteLine(ArMyndig(17));
Console.WriteLine(ArMyndig(20));

bool ArMyndig(int alder) {
    return alder >= 18;
}
