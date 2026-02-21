namespace SimulasSoup
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "Simula's Soup";
            (SoupType Type, Ingredient Ingredient, Seasoning Seasoning) soup; //creates the soup variable with the tuple type
            soup = GetSoup();

            (SoupType Type, Ingredient Ingredient, Seasoning Seasoning) GetSoup()
            {
                (SoupType Type, Ingredient Ingredient, Seasoning Seasoning) result = default; //creates the soup variable with the tuple type
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Welcome to Simula's Soup Emporium!");
                Console.ResetColor();
                Console.WriteLine("Please select your soup type:");
                bool validChoice = true;
                while (validChoice)
                {
                    Console.WriteLine("1. Soup\n2. Stew\n3. Gumbo");
                    ConsoleKeyInfo keyInfo = Console.ReadKey(true);
                    switch (keyInfo.KeyChar)
                    {
                        case '1':
                            result.Type = SoupType.Soup;
                            validChoice = false;
                            break;
                        case '2':
                            result.Type = SoupType.Stew;
                            validChoice = false;
                            break;
                        case '3':
                            result.Type = SoupType.Gumbo;
                            validChoice = false;
                            break;
                        default:
                            Console.WriteLine("Invalid choice.");
                            break;
                    }
                }
                validChoice = true; //resets the validChoice variable for the next question
                while (validChoice)
                {
                    Console.WriteLine();
                    Console.WriteLine("Please select your main ingredient:");
                    Console.WriteLine("1.Chicken\n2.Mushroom\n3.Carrot\n4.Potato");
                    ConsoleKeyInfo keyInfo = Console.ReadKey(true);
                    switch (keyInfo.KeyChar)
                    {
                        case '1':
                            result.Ingredient = Ingredient.Chicken;
                            validChoice = false;
                            break;
                        case '2':
                            result.Ingredient = Ingredient.Mushroom;
                            validChoice = false;
                            break;
                        case '3':
                            result.Ingredient = Ingredient.Carrot;
                            validChoice = false;
                            break;
                        case '4':
                            result.Ingredient = Ingredient.Potato;
                            validChoice = false;
                            break;
                        default:
                            Console.WriteLine("Invalid choice.");
                            break;
                    }
                }
                validChoice = true; //resets the validChoice variable for the next question
                while (validChoice)
                {
                    Console.WriteLine();
                    Console.WriteLine("Please select your seasoning:");
                    Console.WriteLine("1.Spicy\n2.Salty\n3.Sweet");
                    ConsoleKeyInfo keyInfo = Console.ReadKey(true);
                    switch (keyInfo.KeyChar)
                    {
                        case '1':
                            result.Seasoning = Seasoning.Spicy;
                            validChoice = false;
                            break;
                        case '2':
                            result.Seasoning = Seasoning.Salty;
                            validChoice = false;
                            break;
                        case '3':
                            result.Seasoning = Seasoning.Sweet;
                            validChoice = false;
                            break;
                        default:
                            Console.WriteLine("Invalid choice.");
                            break;
                    }
                }
                return result;
            }
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write($"Your soup is ready! Here is your - ");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write($"{soup.Seasoning} {soup.Ingredient} {soup.Type}");
            Console.ResetColor();
        }

        enum SoupType
        {
            Soup,
            Stew,
            Gumbo,
        }

        enum Ingredient
        {
            Mushroom,
            Chicken,
            Carrot,
            Potato,
        }

        enum Seasoning
        {
            Spicy,
            Salty,
            Sweet,
        }
    }
}
