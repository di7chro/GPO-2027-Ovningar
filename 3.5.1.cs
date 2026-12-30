// Uppgift 3.5.1
// Skapa en metod Langst som tar två strängar och returnerar den längsta. Testa med Hej och Programmering.

Console.WriteLine(Langst("Hej", "Programmering"));

string Langst(string a, string b) {
    if (a.Length >= b.Length) {
        return a;
    }
    return b;
}
