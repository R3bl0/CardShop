public class CardPack : Product
{
    public string Type { get; set; }
    public int NumberOfCards { get; set; }

    public CardPack()
    {

    }
    public CardPack(string name, int quantity, float price, string type, int numberOfCards) : base(name, quantity, price)
    {
        this.Type = type;
        this.NumberOfCards = numberOfCards;
    }
}