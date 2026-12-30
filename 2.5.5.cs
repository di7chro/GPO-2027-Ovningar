// Uppgift 2.5.5
// Dela upp texten "Anna,Erik,Sara" med Split och skriv ut namnen ett per rad.

string text = "Anna,Erik,Sara";
string[] namn = text.Split(',');
foreach (string n in namn) {
    Console.WriteLine(n);
}
