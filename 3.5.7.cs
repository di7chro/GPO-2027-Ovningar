// Uppgift 3.5.7
// Skapa en metod Kapitalisera som gör första bokstaven stor och resten små. Tom sträng ska ge tom sträng.

Console.WriteLine(Kapitalisera("hEJ"));

string Kapitalisera(string ord) {
    if (ord.Length == 0) {
        return "";
    }
    return char.ToUpper(ord[0]) + ord.Substring(1).ToLower();
}
