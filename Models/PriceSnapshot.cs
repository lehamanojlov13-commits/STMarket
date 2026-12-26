namespace STMarket.Server.Models;

public class PriceSnapshot
{
    public int Id { get; set; }

    public string ItemId { get; set; } = "";

    public decimal Price { get; set; }

    public decimal StartPrice { get; set; }

    public int Amount { get; set; }

    public DateTime LotStartTime { get; set; }

    public DateTime LotEndTime { get; set; }

    public DateTime RecordedAt { get; set; }
}
