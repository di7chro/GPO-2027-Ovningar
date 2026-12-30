// Uppgift 3.5.2
// Skapa en metod VandText som returnerar en text baklänges. Testa med Hej.

Console.WriteLine(VandText("Hej"));

string VandText(string text) {
    string resultat = "";
    for (int i = text.Length - 1; i >= 0; i--) {
        resultat += text[i];
    }
    return resultat;
}
