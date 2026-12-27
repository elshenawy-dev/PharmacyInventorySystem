
using PharmacyInventorySystem.Core;


namespace PharmacyInventorySystem.Features
{
    internal class DisplayProducts
    {
        public static void DisplayProduct()
        {
            Console.Clear();
            Console.WriteLine("======================= Display All Products =============================");
            Console.WriteLine("\n");

            for (int i = 0; i < ProductData.productName.Length; i++)
            {
                ProductHelper.DisplayProductInfo(i);

                Console.WriteLine("\n");
            }
            InputHelper.WaitForZero("Press 0 To Return To Main Menu: ");
        }
    }
}
