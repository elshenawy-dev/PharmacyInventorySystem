using PharmacyInventorySystem.Core;

namespace PharmacyInventorySystem.Features
{
    internal class UpdateStock
    {
        public static void Run()
        {
            Console.Clear();
            Console.WriteLine("======================= Update Product Stock =============================");
            Console.WriteLine("\n");

            bool isUpdatingProduct = true;

            while (isUpdatingProduct)
            {
                string productToUpdate = InputHelper.ReadText("Please Enter Product Name : ");
                int productIndex = ProductHelper.FindProductIndex(productToUpdate);

                if (productIndex != -1)
                {
                    Console.Clear();
                    Console.WriteLine($"Product {ProductData.productName[productIndex]} Found\n");
                    Console.WriteLine("======================= Update Product Stock =============================\n");
                    Console.WriteLine($"Current Stock : {ProductData.productStock[productIndex]}");
                    Console.WriteLine("\n");

                    int oldStock = ProductData.productStock[productIndex];
                    int newStock = InputHelper.ReadInt("Enter New Stock Quantity : ", 0);
                    ProductData.productStock[productIndex] = newStock;

                    Console.WriteLine("\nStock Updated Successfully!\n");
                    Console.WriteLine($"Product Name : {ProductData.productName[productIndex]}");
                    Console.WriteLine($"Old Stock    : {oldStock}");
                    Console.WriteLine($"New Stock    : {newStock}");
                }
                else
                {
                    Console.WriteLine("\n");
                    Console.WriteLine($"The Product {productToUpdate} Not Found\n");
                }

                char updateChoice = InputHelper.ReadChar(
                    "Do You Want To Update Stock For Another Product? [ Y / N ] : ");

                if (updateChoice == 'N')
                {
                    isUpdatingProduct = false;
                    InputHelper.WaitForZero("Press 0 To Return To Main Menu : ");
                }
            }
        }
    }
}