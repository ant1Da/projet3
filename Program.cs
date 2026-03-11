using System.Data.Common;
using System.Dynamic;

namespace Projet_3___Getters_Setters;

class Product
{
    private string name {get; set;}
    private double price {get; set;}

    // GETTEURS et SETTEURS
    public void getProduct()
    {
        Console.WriteLine($"Nom du produit : {this.name} | Prix du produit : {this.price}$");
    }
    public void setProduct(string x, double y)
    {
        this.name = x;
        this.price = y;
    }
}
class Customer
{
    private string firstName {get; set;}
    private string lastName {get; set;}
    private string email {get; set;}

    // GETTERS et SETTERS
    public void getCustomer()
    {
        Console.WriteLine($"Le client {this.firstName} {this.lastName} est connecté via l'adresse e-mail {this.email}.");
    }
    public void setCustomer(string f, string l, string e)
    {
        this.firstName = f;
        this.lastName = l;
        this.email = e;
    }
}
class Order
{
    public int orderNumber
    {
        get {return orderNumber;}
        set {orderNumber = value;}
    }
    public double totalAmount
    {
        get {return totalAmount;}
        set {totalAmount = value;}
    }
    public bool isPaid
    {
        get {return isPaid;}
        set {isPaid = value;}
    }

    // GETTERS et SETTEURS
    public void getOrder()
    {
        if (this.isPaid)
        {
            Console.WriteLine($"La commande payée n° {this.orderNumber} au montant de {this.totalAmount}");
        }
        else
        {
            Console.WriteLine($"La commande impayée n° {this.orderNumber} au montant de {this.totalAmount}");
        }
    }
    public void setOrder(int n, double a, bool p)
    {
        this.orderNumber = n;
        this.totalAmount = a;
        this.isPaid = p;
    }
}
class Item
{
    public string name
    {
        get {return name;}
        set {name = value;}
    }
    public double price
    {
        get {return price;}
        set {price = value;}
    }
    public int quantity
    {
        get {return quantity;}
        set {quantity = value;}
    }
}
class Supplier
{
    public string name
    {
        get {return name;}
        set {name = value;}
    }
    public string city
    {
        get {return city;}
        set {city = value;}
    }
    public string phone
    {
        get {return phone;}
        set {phone = value;}
    }
}
class Category
{
    public string name
    {
        get {return name;}
        set {name = value;}
    }
    public string description
    {
        get {return description;}
        set {description = value;}
    }
}
class ProductId
{
    private static int nextId;
    private int id;
    private string name;
    public string Name {get; set;}
    private double price;
    public double Price {get; set;}
    public ProductId (string name, double price)
    {
        this.name = name;
        this.price = price;
        nextId++;
        this.id = nextId;
    }
    public void getProductId()
    {
        Console.WriteLine($"{id} | {name} | {price}");
    }
    public void setProductId(string name, double price)
    {
        this.name = name;
        this.price = price;
        nextId++;
    }
}
class Program
{
    static void Main(string[] args)
    {
        Product product1 = new Product();
        product1.setProduct("Laptop", 1200);
        product1.getProduct();

        Customer customer1 = new Customer();
        customer1.setCustomer("Alice", "Martin", "alice@email.com");
        customer1.getCustomer();

        Order order1 = new Order();
        order1.orderNumber = 1;
        order1.totalAmount = 350;
        order1.isPaid = true;

        Item item1 = new Item();
        item1.name = "Smartphone";
        item1.price = 800;
        item1.quantity = 25;
        Console.WriteLine($"Nom : {item1.name} | Prix : {item1.price}$ | Quantité : {item1.quantity}");

        Supplier supplier1 = new Supplier();
        supplier1.name = "TechSupply";
        supplier1.city = "Paris";
        supplier1.phone = "0102030405";
        Console.WriteLine($"Nom du fournisseur : {supplier1.name} | Ville : {supplier1.city} | Téléphone : {supplier1.phone}");

        Category category1 = new Category();
        category1.name = "Electronics";
        category1.description = "Electronic devices";
        Category category2 = new Category();
        category2.name = "Books";
        category2.description = "Books and literature";
        Category category3 = new Category();
        category3.name = "Clothing";
        category3.description = "Clothes and accessories";
        Console.WriteLine($"Nom : {category1.name} | Description : {category1.description}");
        Console.WriteLine($"Nom : {category2.name} | Description : {category2.description}");
        Console.WriteLine($"Nom : {category3.name} | Description : {category3.description}");

        ProductId productId1 = new ProductId("Tablet",600);
        productId1.getProductId();
    }
}
