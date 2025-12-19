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
      int PizzaAmount = 2;
      int HamburgerAmount = 0;
      int BaklavaAmount = 1;
      int TeaAmount = 3;
      
      //Calculate the total price
      int TotalPricePizza = PizzaCost * PizzaAmount;
      int TotalPriceHamburger = HamburgerCost * HamburgerAmount;
      int TotalPriceBaklava = BaklavaCost * BaklavaAmount;
      int TotalPriceTea = TeaCost * TeaAmount;
      int TotalPrice = TotalPricePizza + TotalPriceHamburger + TotalPriceBaklava + TotalPriceTea;
      
      //Commands Console.WriteLine("--------------------------------------");
      Console.WriteLine("------------ The Bill -------------");
      Console.WriteLine("Pizza Total: " + TotalPricePizza);
      Console.WriteLine("Hamburger Total: " + TotalPriceHamburger);
      Console.WriteLine("Baklava Total: " + TotalPriceBaklava);
      Console.WriteLine("Tea Total: " + TotalPriceTea); 
      Console.WriteLine("---------------------------------");
      Console.WriteLine("Total Price: " + TotalPrice);      
      Console.WriteLine("---------------------------------");
     
     Consele.Read(); 
    }
  }
}
