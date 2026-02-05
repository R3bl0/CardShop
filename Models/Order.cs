using MAS_32_Laskowski_Micha³_s27642;
using MAS_32_Laskowski_Micha³_s27642.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
public enum OrderStatus {Started, Accepted, Edited, Canceled, Registered}
public class Order
{
    [Key]
    public int Id { get; set; }
    public DateTime OrderDate { get; set; }
    public OrderStatus Status { get; set; }
    public int UserId { get; set; }
    public User User { get; set; }
    public List<ProductOrder> ProductOrders { get; set; } = new();


    public Order()
    {

    }
    public Order(User employee)
    {
        this.OrderDate = DateTime.Now;
        this.Status = OrderStatus.Started;
        SetEmployee(employee);
    }
    public User GetEmployee()
    {
        return User;
    }
    public void SetEmployee(User employee)
    {
        if (User != null)
        {
            User.RemoveOrder(this);
        }
        User = employee;
        User.AddOrder(this);
    }
    public List<ProductOrder> GetProductOrders()
    {
        return ProductOrders;
    }
    public void AddProductOrder(ProductOrder productOrder)
    {
        ProductOrders.Add(productOrder);
    }
    public void RemoveProductOrder(ProductOrder productOrder)
    {
        ProductOrders.Remove(productOrder);
    }
    public void Remove()
    {
        foreach (ProductOrder productOrder in ProductOrders.ToList())
        {
            productOrder.Remove();
        }
        ProductOrders.Clear();
        User.RemoveOrder(this);
    }
    public void ChangeStatus(OrderStatus status)
    {
        Status = status;
    }
    public void NewOrder() { }
}