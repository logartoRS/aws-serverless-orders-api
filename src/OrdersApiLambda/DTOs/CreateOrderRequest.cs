namespace OrdersApiLambda.DTOs;

public class CreateOrderRequest
{
    public string Cliente { get; set; } = "";
    public decimal Monto { get; set; }
}