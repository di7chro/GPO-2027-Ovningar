// Uppgift 5.1.3
// Läs ett heltal och kontrollera med if att det är mellan 1 och 10. Skriv ett tydligt meddelande om det är utanför intervallet. Anta heltalsinmatning.

int tal = int.Parse(Console.ReadLine());
if (tal >= 1 && tal <= 10) {
    Console.WriteLine("Giltigt tal");
}
else {
    Console.WriteLine("Ange ett tal mellan 1 och 10.");
}
