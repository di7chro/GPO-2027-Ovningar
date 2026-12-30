// Uppgift 2.1.7
// Skapa en 2D-array med två rader och tre kolumner. Fyll den med 1 till 6 och skriv ut som ett rutnät.

int[,] ruta = { { 1, 2, 3 }, { 4, 5, 6 } };
for (int rad = 0; rad < ruta.GetLength(0); rad++) {
    for (int kol = 0; kol < ruta.GetLength(1); kol++) {
        Console.Write(ruta[rad, kol] + " ");
    }
    Console.WriteLine();
}
