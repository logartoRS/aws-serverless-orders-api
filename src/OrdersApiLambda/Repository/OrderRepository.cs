using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.DocumentModel;
using OrdersApiLambda.Entities;

namespace OrdersApiLambda.Repositories;

public class OrderRepository
{
    private readonly ITable _table;

    public OrderRepository(IAmazonDynamoDB client, string tableName)
    {
        _table = new TableBuilder(client, tableName)
            .AddHashKey("Id", DynamoDBEntryType.String)
            .Build();
    }

    public async Task SaveAsync(Order order)
    {
        var doc = new Document
        {
            ["Id"] = order.Id,
            ["Cliente"] = order.Cliente,
            ["Monto"] = order.Monto,
            ["Fecha"] = order.Fecha.ToString("O")
        };

        await _table.PutItemAsync(doc);
    }

    public async Task<Order?> GetByIdAsync(string id)
    {
        var doc = await _table.GetItemAsync(id);

        if (doc == null)
            return null;

        return Map(doc);
    }

    public async Task<List<Order>> GetAllAsync()
    {
        var search = _table.Scan(new ScanOperationConfig());
        var results = await search.GetNextSetAsync();

        return results.Select(Map).ToList();
    }

    public async Task DeleteAsync(string id)
    {
        await _table.DeleteItemAsync(id);
    }

    private static Order Map(Document doc)
    {
        return new Order
        {
            Id = doc.TryGetValue("Id", out var id) ? id.AsString() : "",
            Cliente = doc.TryGetValue("Cliente", out var cliente) ? cliente.AsString() : "",
            Monto = doc.TryGetValue("Monto", out var monto) ? Convert.ToDecimal(monto.AsPrimitive().Value) : 0,
            Fecha = doc.TryGetValue("Fecha", out var fecha) &&
                    DateTime.TryParse(fecha.AsString(), out var parsedFecha)
                ? parsedFecha
                : DateTime.UtcNow
        };
    }
}