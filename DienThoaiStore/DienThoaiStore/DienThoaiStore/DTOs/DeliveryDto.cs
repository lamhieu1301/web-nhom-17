// Thêm class DTO này vào cuối file DeliveriesAPIController.cs
public class DeliveryDto
{
    public int DeliveryID { get; set; }
    public string DeliveryName { get; set; }
    public decimal DeliveryCost { get; set; }
}