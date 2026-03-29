namespace OrdersApiLambda.Entities;

public class Order
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Cliente { get; set; } = "";
    public decimal Monto { get; set; }
    public DateTime Fecha { get; set; } = DateTime.UtcNow;
}