using System;
class Product
{
    public int Id;
    public string name;
    public float price;
    public void showDetails()
    {
        Console.WriteLine($"ID:{Id} Name:{name} Price:{price}");
    }
}
class Program
{
    static void Main(string[] args)
    {
        Product p = new Product();
        p.Id = 2;
        p.name = "milk";
        p.price = 30.5f;
        p.showDetails();
    }
}