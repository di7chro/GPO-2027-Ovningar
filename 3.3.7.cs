// Uppgift 3.3.7
// Skapa en metod som tar en lista med namn och returnerar en ny lista med namn som innehåller minst fem tecken.

List<string> namn = new List<string> { "Anna", "Kristina", "Erik", "Samuel" };
List<string> langa = Filtrera(namn);
foreach (string n in langa) {
    Console.WriteLine(n);
}

List<string> Filtrera(List<string> lista) {
    List<string> resultat = new List<string>();
    foreach (string n in lista) {
        if (n.Length >= 5) {
            resultat.Add(n);
        }
    }
    return resultat;
}
