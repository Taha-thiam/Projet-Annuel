// See https://aka.ms/new-console-template for more information
Console.WriteLine("Programme qui permet de faire des calculs simples"); 
bool rep = false;
do 
{
    Console.WriteLine("Entrez le premier nombre : ");
    double num1 = double.Parse(Console.ReadLine());
    Console.WriteLine("Entrez le second nombre : ");
    double num2 = double.Parse(Console.ReadLine());
    Console.WriteLine("Choisissez l'opération à effectuer (+, -, *, /) : ");
    string operation = Console.ReadLine();
    double resultat = 0;
switch (operation)
    {
        case "+":
            resultat = num1 + num2;
            break;
        case "-":
            resultat = num1 - num2;
            break;
        case "*":
            resultat = num1 * num2;
            break;
        case "/":
            if (num2 != 0)
            {
                resultat = num1 / num2;
            }
            else
            {
                Console.WriteLine("Erreur : Division par zéro.");
                continue;
            }
            break;
        default:
            Console.WriteLine("Opération invalide.");
            continue;
    }
   