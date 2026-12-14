namespace fizzbuzz;

class Program
{
    static void Main(string[] args)
    {
        // Créez une application console qui affiche tous les nombres de 1 à 100 inclus, à l’exception de certains nombres.
        // Tous les nombres divisibles par 3 seront remplacés par le mot “Fizz”.
        // Tous les nombres divisibles par 5 seront remplacés par le mot “Buzz”.
        // Tous les nombres qui sont divisibles à la fois par 3 et à la fois par 5 seront remplacés par le mot “FizzBuzz”.

        // Parcourir les nombres de 1 à 100
        for (int nombre = 1; nombre <= 100; nombre++)
        {
            // Divisible par 3 et par 5
            if (nombre % 3 == 0 && nombre % 5 == 0)
            {
                Console.WriteLine("FizzBuzz");
            }
            // Divisible uniquement par 3
            else if (nombre % 3 == 0)
            {
                Console.WriteLine("Fizz");
            }
            // Divisible uniquement par 5
            else if (nombre % 5 == 0)
            {
                Console.WriteLine("Buzz");
            }
            // Dans les autres cas, afficher le nombre
            else
            {
                Console.WriteLine(nombre);
            }
        }
}
