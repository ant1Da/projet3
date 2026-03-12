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
    private int OrderNumber;
    private double TotalAmount;
    private bool IsPaid;
    public int orderNumber
    {
        get {return OrderNumber;}
        set {OrderNumber = value;}
    }
    public double totalAmount
    {
        get {return TotalAmount;}
        set {TotalAmount = value;}
    }
    public bool isPaid
    {
        get {return IsPaid;}
        set {IsPaid = value;}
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
    private string name;
    private double price;
    private int quantity;
    public string Name
    {
        get {return name;}
        set {name = value;}
    }
    public double Price
    {
        get {return price;}
        set {price = value;}
    }
    public int Quantity
    {
        get {return quantity;}
        set {quantity = value;}
    }
}
class Supplier
{
    private string name;
    private string city;
    private string phone;

    public string Name
    {
        get { return name; }
        set { name = value; }
    }
    public string City 
    {
        get { return city; }
        set { city = value; }
    }
    public string Phone 
    {
        get { return phone; }
        set { phone = value; }
    }
}
class Category
{
    private string Name;
    private string Description;
    public string name
    {
        get {return Name;}
        set {Name = value;}
    }
    public string description
    {
        get {return Description;}
        set {Description = value;}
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
        order1.getOrder();

        Item item1 = new Item();
        item1.Name = "Smartphone";
        item1.Price = 800;
        item1.Quantity = 25;
        Console.WriteLine($"Nom : {item1.Name} | Prix : {item1.Price}$ | Quantité : {item1.Quantity}");

        Supplier supplier1 = new Supplier();
        supplier1.Name = "TechSupply";
        supplier1.City = "Paris";
        supplier1.Phone = "0102030405";
        Console.WriteLine($"Nom du fournisseur : {supplier1.Name} | Ville : {supplier1.City} | Téléphone : {supplier1.Phone}");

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
