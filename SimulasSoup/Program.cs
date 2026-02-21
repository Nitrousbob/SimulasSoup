namespace SimulasSoup
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "Simula's Soup";

            var soup = GetSoup();  //calls the GetSoup method and assigns the returned tuple to the soup variable

            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write($"Your soup is ready! Here is your - ");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write($"{soup.Seasoning} {soup.Ingredient} {soup.Type}");
            Console.ResetColor();

            (SoupType Type, Ingredient Ingredient, Seasoning Seasoning) GetSoup()
            {
                (SoupType Type, Ingredient Ingredient, Seasoning Seasoning) result = default; //creates the soup variable with the tuple type

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Welcome to Simula's Soup Emporium!");
                Console.ResetColor();

                SoupChoiceBuilder("Please select your soup type:", new string[] { "Soup", "Stew", "Gumbo" }, choice => result.Type = (SoupType)choice);
                SoupChoiceBuilder("Please select your main ingredient:", new string[] { "Chicken", "Mushroom", "Carrot", "Potato" }, choice => result.Ingredient = (Ingredient)choice);
                SoupChoiceBuilder("Please select your seasoning:", new string[] { "Spicy", "Salty", "Sweet" }, choice => result.Seasoning = (Seasoning)choice);
                
                return result;
            }

            void SoupChoiceBuilder(string question, string[] options, Action<int> setChoice)
            {
                bool validChoice = true;
                while (validChoice)
                {
                    Console.WriteLine();
                    Console.WriteLine(question);
                    for (int i = 0; i < options.Length; i++)
                    {
                        Console.WriteLine($"{i + 1}. {options[i]}");
                    }
                    ConsoleKeyInfo keyInfo = Console.ReadKey(true);
                    if (keyInfo.KeyChar >= '1' && keyInfo.KeyChar <= (char)('0' + options.Length))
                    {
                        setChoice(keyInfo.KeyChar - '1');
                        validChoice = false;
                    }
                    else
                    {
                        Console.WriteLine("Invalid choice.");
                    }
                }
            }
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
