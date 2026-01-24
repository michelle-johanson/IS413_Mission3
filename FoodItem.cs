namespace Mission3;

internal class FoodItem
{
    public string Name { get; }
    public string Category { get; }
    public int Quantity { get; private set; }
    public DateTime ExpirationDate { get; }

    public FoodItem(string name, string category, int quantity, DateTime expirationDate)
    {
        Name = name;
        Category = category;
        Quantity = quantity;
        ExpirationDate = expirationDate;
    }

    public bool IsExpired()
    {
        return ExpirationDate.Date < DateTime.Today;
    }

    public override string ToString()
    {
        string expiredTag = IsExpired() ? " (EXPIRED)" : "";
        return $"{Name} | {Category} | Qty: {Quantity} | Expires: {ExpirationDate:yyyy-MM-dd}{expiredTag}";
    }
}
