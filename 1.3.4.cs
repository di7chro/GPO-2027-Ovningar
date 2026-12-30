// Uppgift 1.3.4
// Skapa en konstant för moms, 0.25, och räkna ut pris inklusive moms för varan som kostar 200 kr exklusive moms.

const double moms = 0.25;
double pris = 200;
Console.WriteLine(pris * (1 + moms));
