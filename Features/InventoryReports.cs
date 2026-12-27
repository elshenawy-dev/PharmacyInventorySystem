using PharmacyInventorySystem.Core;

namespace PharmacyInventorySystem.Features
{
    internal class InventoryReports
    {
        public static void DisplayTotalInventoryValue()
        {
            Console.Clear();
            Console.WriteLine("======================= Total Inventory Value =============================");
            Console.WriteLine("\n");

            decimal totalInventoryValue = 0;

            for (int i = 0; i < ProductData.productName.Length; i++)
            {
                totalInventoryValue += ProductData.productPrice[i] * ProductData.productStock[i];
            }

            Console.WriteLine($"Total Inventory Value = {totalInventoryValue}");
            Console.WriteLine("\n");

            InputHelper.WaitForZero("Press 0 To Return To Main Menu : ");
        }
        public static void DisplayTotalStockQuantity()
        {
            Console.Clear();
            Console.WriteLine("======================= Total Stock Quantity ==============================");
            Console.WriteLine("\n");

            int totalStockQuantity = 0;

            for (int i = 0; i < ProductData.productName.Length; i++)
            {
                totalStockQuantity += ProductData.productStock[i];
            }

            Console.WriteLine($"Total Stock Quantity = {totalStockQuantity}");
            Console.WriteLine("\n");

            InputHelper.WaitForZero("Press 0 To Return To Main Menu : ");
        }
        public static void DisplayMostExpensiveProduct()
        {
            Console.Clear();
            Console.WriteLine("================== Find The Most Expensive Product =========================");
            Console.WriteLine("\n");

            decimal mostExpensiveProduct = ProductData.productPrice[0];

            for (int i = 1; i < ProductData.productName.Length; i++)
            {
                if (ProductData.productPrice[i] >= mostExpensiveProduct)
                {
                    mostExpensiveProduct = ProductData.productPrice[i];
                }
            }

            Console.Clear();

            for (int i = 0; i < ProductData.productName.Length; i++)
            {
                if (ProductData.productPrice[i] == mostExpensiveProduct)
                {
                    Console.WriteLine("====================== Most Expensive Product =============================");
                    Console.WriteLine("\n");

                    ProductHelper.DisplayProductInfo(i);

                    Console.WriteLine("\n");
                }
            }

            InputHelper.WaitForZero("Press 0 To Return To Main Menu : ");
        }
        public static void DisplayLowestCostProduct()
        {
            Console.Clear();
            Console.WriteLine("================== Find The Lowest Cost Product ==========================");
            Console.WriteLine("\n");

            decimal lowestCostProduct = ProductData.productPrice[0];

            for (int i = 1; i < ProductData.productName.Length; i++)
            {
                if (ProductData.productPrice[i] <= lowestCostProduct)
                {
                    lowestCostProduct = ProductData.productPrice[i];
                }
            }

            Console.Clear();

            for (int i = 0; i < ProductData.productName.Length; i++)
            {
                if (lowestCostProduct == ProductData.productPrice[i])
                {
                    Console.WriteLine("======================= Lowest Cost Product ==============================");
                    Console.WriteLine("\n");

                    ProductHelper.DisplayProductInfo(i);

                    Console.WriteLine("\n");
                }
            }

            InputHelper.WaitForZero("Press 0 To Return To Main Menu : ");
        }
        public static void DisplayLowStockProducts()
        {
            Console.Clear();
            Console.WriteLine("========================= Low-Stock Product ===============================");
            Console.WriteLine("\n");

            bool isLowStock = false;

            for (int i = 0; i < ProductData.productName.Length; i++)
            {
                if (ProductData.productStock[i] < 5)
                {
                    isLowStock = true;

                    Console.WriteLine("Warning! Low Stock.");
                    Console.WriteLine(
                        $"Product {ProductData.productName[i],2} Has Only {ProductData.productStock[i],2} Boxes In Stock");
                    Console.WriteLine();
                }
            }

            if (!isLowStock)
            {
                Console.WriteLine("All products have sufficient stock.");
            }

            InputHelper.WaitForZero("Press 0 To Return To Main Menu : ");
        }
    }
}
