using System;
namespace Restaurant
{
  internal class Program
  {
    static void Main(string[] args)
    {
      //The price of each meal in the menu
      int PizzaCost = 300;
      int HamburgerCost = 250;
      int BaklavaCost = 100;
      int TeaCost = 40;
      
      
      //The amount of meals
      Console.Write("Enter the number of Pizza:");
      int PizzaAmount = int.Parse(Console.ReadLine());

      Console.Write("Enter the number of Hamburger:");
      int HamburgerAmount = int.Parse(Console.ReadLine());

      Console.Write("Enter the number of Baklava:");
      int BaklavaAmount = int.Parse(Console.ReadLine());

      Console.Write("Enter the number of Tea:");
      int TeaAmount = int.Parse(Console.ReadLine());
      
      //Calculate the total price
      int TotalPricePizza = PizzaCost * PizzaAmount;
      int TotalPriceHamburger = HamburgerCost * HamburgerAmount;
      int TotalPriceBaklava = BaklavaCost * BaklavaAmount;
      int TotalPriceTea = TeaCost * TeaAmount;
      int TotalPrice = TotalPricePizza + TotalPriceHamburger + TotalPriceBaklava + TotalPriceTea;
      
      //Commands 
      Console.WriteLine();
      Console.WriteLine("------------ The Bill -------------");
      Console.WriteLine("Pizza Total: " + TotalPricePizza + " TL");
      Console.WriteLine("Hamburger Total: " + TotalPriceHamburger + " TL");
      Console.WriteLine("Baklava Total: " + TotalPriceBaklava + " TL");
      Console.WriteLine("Tea Total: " + TotalPriceTea + " TL"); 
      Console.WriteLine("---------------------------------");
      Console.WriteLine("Total Price: " + TotalPrice + " TL");      
      Console.WriteLine("---------------------------------");
     
     Console.Read(); 
    }
  }
}
