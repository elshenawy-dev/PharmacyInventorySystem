
namespace PharmacyInventorySystem.Core
{
    internal class ProductHelper
    {
        public static void DisplayProductInfo(int index)
        {
            Console.WriteLine($"Product Name  : {ProductData.productName[index],2}");
            Console.WriteLine($"Product Price : {ProductData.productPrice[index],2} EGP");
            Console.WriteLine($"Product Stock : {ProductData.productStock[index],2}");
        }
        public static int FindProductIndex(string productName)
        {
            for (int i = 0; i < ProductData.productName.Length; i++)
            {
                if (string.Equals(
                    productName,
                    ProductData.productName[i],
                    StringComparison.OrdinalIgnoreCase))
                {
                    return i;
                }
            }

            return -1;
        }

    }
}
