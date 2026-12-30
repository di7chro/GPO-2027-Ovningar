// Uppgift 4.5.2
// Skriv en metod HittaStorst som tar en icke-tom int-array och returnerar största värdet.

int[] tal = { 5, 12, 3, 9 };
Console.WriteLine(HittaStorst(tal));

int HittaStorst(int[] varden) {
    int storst = varden[0];
    foreach (int tal in varden) {
        if (tal > storst) {
            storst = tal;
        }
    }
    return storst;
}
