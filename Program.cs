using PharmacyInventorySystem.Core;
using PharmacyInventorySystem.Features;


namespace PharmacyInventorySystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            InputHelper.WelcomeMessage();
            int productsCount = InputHelper.ReadInt("How many products do you want to register ? : ", 1);
            Console.WriteLine("\n");
            ProductData.productName = new string[productsCount];
            ProductData.productPrice = new decimal[productsCount];
            ProductData.productStock = new int[productsCount];
            RegisterProducts.Run();
            Console.WriteLine("Please Enter Any Key To Continue");
            Console.ReadKey();

            Console.Clear();

            bool isRunning = true;

            while (isRunning)
            {
                InputHelper.MainMenu();

                int menuChoice = InputHelper.ReadMenuChoice(1, 10);
                Console.WriteLine("\n");

                switch (menuChoice)
                {
                    case 1:
                        DisplayProducts.DisplayProduct();
                        break;
                    case 2:
                        DisplayProductsReverse.DisplayReverseProduct();
                        break;
                    case 3:
                        SearchProduct.Search_A_Product();
                        break;
                    case 4:
                        InventoryReports.DisplayTotalInventoryValue();
                        break;
                    case 5:
                        InventoryReports.DisplayTotalStockQuantity();
                        break;
                    case 6:
                        InventoryReports.DisplayMostExpensiveProduct();
                        break;
                    case 7:
                        InventoryReports.DisplayLowestCostProduct();
                        break;
                    case 8:
                        InventoryReports.DisplayLowStockProducts();
                        break;
                    case 9:
                        UpdateStock.Run();
                        break;
                    case 10:
                        InputHelper.EndMessage();
                        isRunning = false;
                        break;
                }
            }
        }
    }
}
