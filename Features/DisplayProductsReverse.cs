using PharmacyInventorySystem.Core;


namespace PharmacyInventorySystem.Features
{
    internal class DisplayProductsReverse
    {
        public static void DisplayReverseProduct()
        {
            Console.Clear();
            Console.WriteLine("===================== Display Reverse Products ===========================");
            Console.WriteLine("\n");
            for (int i = ProductData.productName.Length - 1; i >= 0; i--)
            {
                ProductHelper.DisplayProductInfo(i);

                Console.WriteLine("\n");
            }
            InputHelper.WaitForZero("Press 0 To Return To Main Menu: ");
        }
    }
}
