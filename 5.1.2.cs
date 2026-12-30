// Uppgift 5.1.2
// Fråga efter en divisor och beräkna 100 dividerat med talet. Fånga FormatException och DivideByZeroException separat.

try {
    int tal = int.Parse(Console.ReadLine());
    Console.WriteLine(100 / tal);
}
catch (FormatException) {
    Console.WriteLine("Ange ett heltal.");
}
catch (DivideByZeroException) {
    Console.WriteLine("Du får inte dividera med noll.");
}
