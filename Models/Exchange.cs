using MAS_32_Laskowski_Micha³_s27642;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

public enum ExchangeStatus { Started, Accepted, Canceled }

public class Exchange
{
    [Key]
    public int Id { get; set; }
    public Card CardToExchange { get; set; }
    public DateTime ExchangeDate { get; set; }
    public ExchangeStatus Status { get; set; }
    public Card NewCard { get; set; }
    public User User { get; set; }
    public int CardToExchangeId { get; set; }
    public int NewCardId { get; set; }
    public int UserId { get; set; }



    public Exchange() { }
    public Exchange(Card cardToExchange, Card newCard, User client)
    {
        this.CardToExchange = cardToExchange;
        ExchangeDate = DateTime.Now;
        Status = ExchangeStatus.Started;
        SetClient(client);
        SetNewCard(newCard);
    }
    public Card GetNewCard()
    {
        return NewCard;
    }
    public void SetNewCard(Card card)
    {
        if(NewCard != null)
        {
            NewCard.RemoveExchange(this);
        }
        NewCard = card;
        NewCard.AddExchange(this);
    }
    public User GetClient()
    {
        return User;
    }
    public void SetClient(User user)
    {
        if(User != null)
        {
            User.RemoveExchange(this);
        }
        User = user;
        User.AddExchange(this);
    }
    public void ExchangeCard() { }
    public void ChangeStatus(ExchangeStatus status) 
    {
        if (status != ExchangeStatus.Started)
        {
            this.Status = status;
        }
    }
}
