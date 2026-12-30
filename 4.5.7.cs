// Uppgift 4.5.7
// Skapa en rekursiv metod SummeraTill som returnerar summan 1 + 2 + ... + n för n >= 0. Basfallet är n = 0.

Console.WriteLine(SummeraTill(5));

int SummeraTill(int n) {
    if (n == 0) {
        return 0;
    }
    return n + SummeraTill(n - 1);
}
