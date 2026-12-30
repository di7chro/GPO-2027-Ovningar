// Uppgift 3.1.6
// Skapa en metod Kvadrat som tar ett heltal och returnerar dess kvadrat. Läs in ett tal och anropa metoden.

int tal = int.Parse(Console.ReadLine());
Console.WriteLine(Kvadrat(tal));

int Kvadrat(int x) {
    return x * x;
}
