
namespace PharmacyInventorySystem.Core
{
    internal class InputHelper
    {
        public static void WelcomeMessage()
        {
            Console.WriteLine("=============================== Hello, Sir ================================");
            Console.WriteLine("========== Welcome To Inventory System Of [ El-Shennawy Pharmacy ],=========");
            Console.WriteLine("= Where Your Journey Toward Better Health And Greater Peace Of Mind Begins=");
            Console.WriteLine("===========================================================================");
        }
        public static void EndMessage()
        {
            Console.Clear();
            Console.WriteLine("\n");
            Console.WriteLine("===========================================================================");
            Console.WriteLine("============ Thank You For Using Our PHARMACY INVENTORY SYSTEM ============");
            Console.WriteLine("=============== We Wish You Continued Health And Well-Being ===============");
            Console.WriteLine("===========================================================================");
        }
        public static void MainMenu()
        {
            Console.Clear();
            Console.WriteLine("===========================================================================");
            Console.WriteLine("================================ Main Menu ================================");
            Console.WriteLine("===========================================================================");
            Console.WriteLine("\n");
            Console.WriteLine("                       PHARMACY INVENTORY SYSTEM                           ");
            Console.WriteLine("===========================================================================");
            Console.WriteLine(
                $" 1 - Display All Products \n" +
                $" 2 - Display Product In Reverse \n" +
                $" 3 - Search For A Product \n" +
                $" 4 - Display Total Inventory Value \n" +
                $" 5 - Display Total Stock Quantity\n" +
                $" 6 - Find Product With Highest Price\n" +
                $" 7 - Find Product With Lowest Price\n" +
                $" 8 - Display Products With Low Stock\n" +
                $" 9 - Update Product Stock\n" +
                $" 10- Exit");
            Console.WriteLine("===========================================================================");

            Console.WriteLine("\n");
        }
        public static void WaitForZero(string message)
        {
            Console.Write(message);

            while (!int.TryParse(Console.ReadLine(), out int choice) || choice != 0)
            {
                Console.Write("Invalid Input! Please Enter 0 : ");
            }
        }
        public static int ReadInt(string message, int minNumber)
        {
            while (true)
            {
                Console.Write(message);
                if (int.TryParse(Console.ReadLine(), out int number))
                {
                    if (number >= minNumber)
                        return number;
                    else
                        Console.WriteLine("Number Is Below The Minimum Allowed!");
                }
                else
                    Console.WriteLine("Invalid Input! Please Enter An Integer.");
            }
        }
        public static decimal ReadDecimal(string message, decimal minNumber)
        {
            while (true)
            {
                Console.Write(message);
                if (decimal.TryParse(Console.ReadLine(), out decimal number))
                {
                    if (number >= minNumber)
                        return number;
                    else
                        Console.WriteLine("Number Is Below The Minimum Allowed!");
                }
                else
                    Console.WriteLine("Invalid Input! Please Enter A Valid Decimal Number.");
            }
        }
        public static char ReadChar(string message)
        {
            while (true)
            {
                Console.Write(message);
                if (char.TryParse(Console.ReadLine(), out char character))
                {
                    character = char.ToUpper(character);
                    if (character == 'Y' ||
                        character == 'N')
                    {
                        return character;
                    }

                    Console.WriteLine("Please Enter Y or N Only!");
                }
                else
                {
                    Console.WriteLine("Invalid Input! Please Enter A Single Character.");
                }
            }
        }
        public static int ReadMenuChoice(int minNumber, int maxNumber)
        {
            while (true)
            {
                Console.Write($"Please Enter Number Between [ {minNumber} : {maxNumber} ] : ");

                if (int.TryParse(Console.ReadLine(), out int menuChoice))
                {
                    if (menuChoice >= minNumber && menuChoice <= maxNumber)
                        return menuChoice;

                    Console.WriteLine("Input Out Of Range! Please Try Again.");
                }
                else
                {
                    Console.WriteLine("Invalid Input! Please Enter An Integer.");
                }
            }
        }
        public static string ReadText(string message)
        {
            while (true)
            {
                Console.Write(message);
                string text = (Console.ReadLine() ?? "").Trim();

                if (text != "")
                    return text;

                Console.WriteLine("Invalid Input! Please Try Again.");
            }
        }
    }
}
