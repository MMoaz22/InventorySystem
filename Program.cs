namespace InventorySystem
{
    internal class Program
    {
       static string[,] inventory = new string [numOfProduct, 3];
       const int numOfProduct = 50;
       static int productCount = 0;
        
        static void Main(string[] args)
        {
            Console.WriteLine("Welcoom to our Inventory system");
            Console.WriteLine("==========================================");
            while (true) 
            {
                Console.WriteLine("1.Add Product");
                Console.WriteLine("2.Update The product");
                Console.WriteLine("3.View The product");
                Console.WriteLine("4.Exit");
                string value = Console.ReadLine();
                int choice = Convert.ToInt32(value);
                switch (choice)
                {
                    case 1:
                        AddProduct();
                        break;
                    case 2:
                        //update product
                        UpdateProduct();
                        break;
                    case 3:
                        //veiw product
                        VeiwProduct();
                        break;
                    case 4:
                        Environment.Exit(0);
                        break;
                    default:
                        Console.WriteLine("Please enter the number from one to four");
                        break;
                }
            }

        }
        private static void AddProduct()
        {
            Console.WriteLine("enter the product name");
            string name = Console.ReadLine();
            Console.WriteLine("enter the quantity");
            string quantity = Console.ReadLine();
            Console.WriteLine("enter the price");
            string price = Console.ReadLine();
            inventory[productCount,0]= name;
            inventory[productCount, 1] = quantity;
            inventory[productCount, 2] = price;
            productCount++;
            Console.WriteLine(" you are added the product successfully");
        }
        private static void UpdateProduct()
        {
            Console.WriteLine(" enter the product name to update");
            string searchProduct = Console.ReadLine();
            int productID = -1;
            if (productCount>0)
            {
                for (int i = 0; i < productCount; i++)
                {
                    if (inventory[i,0] == searchProduct)
                    {
                        productID = i;
                        break;
                    }
                }
                if (productID!=-1)
                {
                    Console.WriteLine(" enter the new quantity");
                    string newQuantity = Console.ReadLine();
                    inventory[productID, 1] = newQuantity;
                    Console.WriteLine("done");
                }
            }
        }
        private static void VeiwProduct()
        {
            if (productCount>0)
            {
                for (int i = 0; i < productCount; i++)
                {
                    Console.WriteLine($"product ID :{i} product name :{inventory[i,0]} product quantity :{inventory[i,1]} product price :{inventory[i,2]}");
                }
            }
        }
    }
}
