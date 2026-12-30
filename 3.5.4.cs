// Uppgift 3.5.4
// Skapa en metod DoljOrd som ersätter varje tecken i ett ord med *. Testa med hemligt.

Console.WriteLine(DoljOrd("hemligt"));

string DoljOrd(string ord) {
    string dolt = "";
    foreach (char tecken in ord) {
        dolt += "*";
    }
    return dolt;
}
