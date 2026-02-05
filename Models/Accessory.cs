public class Accessory : Product
{
    public string Type { get; set; }
    public Accessory() { }
    public Accessory(string name, int quantity, float price, string type) : base(name, quantity, price)
    {
        this.Type = type;
    }
}