using MAS_32_Laskowski_Micha³_s27642;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

public enum Status { Started, Accepted, Canceled }

public class Transaction
{
    [Key]
    public int Id { get; set; }
    public float Cost { get; set; } = 0;
    public List<Product> Products { get; set; } = new();
    public DateTime TransactionDate { get; set; }
    public Status Status { get; set; }
    public int UserId { get; set; }
    public User User { get; set; }

    public Transaction()
    {

    }
    public Transaction (User client, Product product) 
    {
        TransactionDate = DateTime.Now;
        Status = Status.Started;
        SetClient(client);
        AddProduct(product);
    }

    public User GetClient()
    {
        return User;
    }
    public void SetClient(User client)
    {
        if (User != null)
        {
            User.RemoveTransaction(this);
        }
        User = client;
        User.AddTransaction(this);
    }
    public List<Product> GetProducts()
    {
        return Products;
    }
    public void AddProduct(Product product)
    {
        Products.Add(product);
        product.AddTransaction(this);
    }
    public void RemoveProduct(Product product)
    {
        Products.Remove(product);
        product.RemoveTransaction(this);
    }
    public void Sell() { }
    public void CalculateCost() { }
    public void Edit() { }
}