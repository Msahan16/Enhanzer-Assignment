namespace EnhanzerApi.Models;

public class PurchaseBillItem
{
    public string ItemName { get; set; } = string.Empty;
    public string Batch { get; set; } = string.Empty;
    public decimal StandardCost { get; set; }
    public decimal StandardPrice { get; set; }
    public decimal Qty { get; set; }
    public decimal Discount { get; set; }
    public decimal TotalCost { get; set; }
    public decimal TotalSelling { get; set; }
}

public class PurchaseBill
{
    public List<PurchaseBillItem> Items { get; set; } = new();
}
