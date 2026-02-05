using MAS_32_Laskowski_Michał_s27642;
using Microsoft.VisualBasic.ApplicationServices;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

public enum UserType { Client, Employee, UserEmployee }
public enum Permission { Manager, Employee }

public class User
{
    [Key]
    public int Id { get; set; }
    public string Email { get; set; }
    public string Name { get; set; }
    public string Surname { get; set; }
    public bool NewsletterConsent { get; set; }
    public string? PESEL { get; set; }
    public UserType UserTypes { get; set; }
    public Permission? Permission { get; set; }
    public List<NewsletterHistory> NewsletterHistories { get; set; } = new();
    public List<Order> Orders { get; set; } = new();
    public List<Transaction> Transactions { get; set; } = new();
    public List<Contract> Contracts { get; set; } = new();
    public List<Exchange> Exchanges { get; set; } = new();

    private User()
    {

    }
    private User(string email, string name, string surname, bool newsletterConsent, string PESEL, UserType userTypes, Permission? permission)
    {
        this.Email = email;
        this.Name = name;
        this.Surname = surname;
        this.NewsletterConsent = newsletterConsent;
        this.PESEL = PESEL;
        this.UserTypes = userTypes;
        this.Permission = permission;
    }
    public List<NewsletterHistory> GetNewsletterHistory()
    {
        return NewsletterHistories;
    }

    public void AddNewsletterHistory(NewsletterHistory newsletterHistory)
    {
        NewsletterHistories.Add(newsletterHistory);
    }
    public void RemoveNewsletterHistory(NewsletterHistory newsletter)
    {
        NewsletterHistories.Remove(newsletter);
    }
    public List<Order> GetOrders()
    {
        return Orders;
    }

    public void AddOrder(Order order)
    {
        Orders.Add(order);
    }
    public void RemoveOrder(Order order)
    {
        Orders.Remove(order);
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
        Transactions.Remove(transaction);
    }

    public List<Contract> GetContracts()
    {
        return Contracts;
    }

    public void AddContract(Contract contract)
    {
        if (this.UserTypes.ToString().Contains("Employee"))
        {
            Contracts.Add(contract);
        }
    }

    public List<Exchange> GetExchanges()
    {
        return Exchanges;
    }

    public void AddExchange(Exchange exchange)
    {
        Exchanges.Add(exchange);
    }
    public void RemoveExchange(Exchange exchange) 
    {
        Exchanges.Remove(exchange);
    }

    public void Login() { }
    public static User Register(string email, string name, string surname, bool newsletterConsent, string PESEL, UserType type, Permission? permission) 
    {
        return new User(email, name, surname, newsletterConsent, PESEL, type, permission);
    }
    public void Logout() { }
    public void ShowTransactionHistory() { }

}