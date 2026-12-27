using PharmacyInventorySystem.Core;

namespace PharmacyInventorySystem.Features
{
    internal class SearchProduct
    {
        public static void Search_A_Product()
        {
            Console.Clear();
            Console.WriteLine("======================= Search For A Product =============================");
            Console.WriteLine("\n");

            bool isSearchingProduct = true;

            while (isSearchingProduct)
            {
                string searchedProductName = InputHelper.ReadText("Please Enter Name Of The Drug You Want To Search : ");
                int searchedIndex = ProductHelper.FindProductIndex(searchedProductName);

                if (searchedIndex != -1)
                {
                    ProductHelper.DisplayProductInfo(searchedIndex);
                }
                else
                {
                    Console.WriteLine("\n");
                    Console.WriteLine($"The Product {searchedProductName} Not Found\n");
                }

                char choice = InputHelper.ReadChar(
                    "Do You Want To Search For Another Product ? [ Y / N ] : ");

                if (choice == 'N')
                {
                    isSearchingProduct = false;
                    InputHelper.WaitForZero("\nPress 0 To Return To Main Menu : ");
                }
            }
        }
    }
}