using MAS_32_Laskowski_Micha³_s27642;
using MAS_32_Laskowski_Micha³_s27642.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

public class Product
{
    [Key]
    public int Id { get; set; }
    public string Name { get; set; }
    public int Quantity { get; set; }
    public float Price { get; set; }
    public List<ProductOrder> Orders { get; set; } = new();
    public List<Transaction> Transactions { get; set; } = new();

    public Product()
    {

    }
    public Product(string name, int quantity, float price)
    {
        this.Name = name;
        this.Quantity = quantity;
        this.Price = price;
    }
    public List<ProductOrder> GetProductOrders()
    {
        return Orders;
    }
    public void AddProductOrder(ProductOrder productOrder)
    {
        Orders.Add(productOrder);
    }
    public void RemoveProductOrder(ProductOrder productOrder) 
    {
        Orders.Remove(productOrder);
    }
    public List<Transaction> GetTransactions()
    {
        return Transactions;
    }
    public void AddTransaction(Transaction transaction)
    {
        Transactions.Add(transaction);
    }
    public void RemoveTransaction(Transaction transaction)
    {
        transaction.RemoveProduct(this);
    }
    public void ShowProducts(List<Product> productList) { }
    public void FilterByCategory(string category) { }
    public void SortProducts(string criteria) { }
}