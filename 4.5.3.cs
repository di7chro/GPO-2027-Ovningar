// Uppgift 4.5.3
// Skapa en metod HittaIndex som söker linjärt i en int-array och returnerar index eller -1 om talet saknas.

int[] tal = { 3, 8, 4 };
Console.WriteLine(HittaIndex(tal, 8));

int HittaIndex(int[] varden, int sokt) {
    for (int i = 0; i < varden.Length; i++) {
        if (varden[i] == sokt) {
            return i;
        }
    }
    return -1;
}
