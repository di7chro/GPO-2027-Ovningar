// Uppgift 2.3.7
// Skapa Dictionary<string, int> med Anna:10 och Erik:15. Fråga efter ett namn och visa poängen om nyckeln finns, annars ett meddelande.

Dictionary<string, int> poang = new Dictionary<string, int>();
poang.Add("Anna", 10);
poang.Add("Erik", 15);
string namn = Console.ReadLine();
if (poang.ContainsKey(namn)) {
    Console.WriteLine(poang[namn]);
}
else {
    Console.WriteLine("Namnet saknas");
}
