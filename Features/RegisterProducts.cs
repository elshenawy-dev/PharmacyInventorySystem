using System;
using PharmacyInventorySystem.Core;

namespace PharmacyInventorySystem.Features
{
    internal class RegisterProducts
    {
        public static void Run()
        {
            // Register Product Names
            Console.WriteLine("======================== Register Name Of Products ========================");

            for (int i = 0; i < ProductData.productName.Length; i++)
            {
                while (true)
                {
                    string name = InputHelper.ReadText($"Please Enter Name Of Product Number {i + 1}: ");

                    if (ProductHelper.FindProductIndex(name) == -1)
                    {
                        ProductData.productName[i] = name;
                        break;
                    }

                    Console.WriteLine("This Product Is Already Registered!");
                }
            }
            Console.WriteLine("\n");
            // Register Product Prices
            Console.WriteLine("======================= Register Price Of Products ========================");

            for (int i = 0; i < ProductData.productPrice.Length; i++)
            {
                ProductData.productPrice[i] = InputHelper.ReadDecimal(
                    $"Please Enter Price Of {ProductData.productName[i]}: ", 0.01m);
            }
            Console.WriteLine("\n");
            // Register Product Stock
            Console.WriteLine("======================= Register Stock Of Products ========================");
            for (int i = 0; i < ProductData.productStock.Length; i++)
            {
                ProductData.productStock[i] = InputHelper.ReadInt(
                    $"Please Enter Stock Of Product {ProductData.productName[i]}: ", 0);
            }
            Console.WriteLine("\n");
            Console.WriteLine("All Products Registered Successfully!");
            Console.WriteLine("\n");
        }
    }
}
