// Uppgift 5.1.7
// Skapa ett program som frågar efter ett heltal tills användaren matar in ett giltigt heltal. Använd try/catch och while.

bool klart = false;
while (!klart) {
    try {
        Console.Write("Heltal: ");
        int tal = int.Parse(Console.ReadLine());
        Console.WriteLine("Du skrev " + tal);
        klart = true;
    }
    catch (FormatException) {
        Console.WriteLine("Försök igen med ett heltal.");
    }
}
