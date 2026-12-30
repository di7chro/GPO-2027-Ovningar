// Uppgift 3.5.5
// Skapa en metod Initialer som tar förnamn och efternamn och returnerar deras första bokstäver som versaler. Anta icke-tomma namn.

Console.WriteLine(Initialer("Anna", "Berg"));

string Initialer(string fornamn, string efternamn) {
    return char.ToUpper(fornamn[0]).ToString() + char.ToUpper(efternamn[0]);
}
