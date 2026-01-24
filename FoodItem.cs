namespace Mission3;

internal class FoodItem
{
    // Initialize Variables
    public string name = "";
    public string category = "";
    public int quantity = 0;
    public DateTime expirationDate = DateTime.Today;

    public FoodItem(string name, string category, int quantity, DateTime expirationDate)
    {
        this.name = name;
        this.category = category;
        this.quantity = quantity;
        this.expirationDate = expirationDate;
    }

    public bool IsExpired()
    {
        return expirationDate.Date < DateTime.Today;
    }

    public override string ToString()
    {
        string expiredTag = IsExpired() ? " (EXPIRED)" : "";
        return $"{name} | {category} | Qty: {quantity} | Expires: {expirationDate:yyyy-MM-dd}{expiredTag}";
    }
}
