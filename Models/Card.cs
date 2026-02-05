using System;

public class Card : Product
{
    public string Series { get; set; }
    public DateTime ReleaseDate { get; set; }
    public string CardNumber { get; set; }
    private List<Exchange> Exchange { get; set; } =new();

    public Card() { }
    public Card(string name, int quantity, float price, string series, DateTime releaseDate, string cardNumber) : base(name, quantity, price)
    {
        this.Series = series;
        this.ReleaseDate = releaseDate;
        this.CardNumber = cardNumber;
    }
    public List<Exchange> GetExchange()
    {
        return Exchange;
    }
    public void AddExchange(Exchange exchange)
    {
        Exchange.Add(exchange);
    }
    public void RemoveExchange(Exchange exchange)
    {
        Exchange.Remove(exchange);
    }
}