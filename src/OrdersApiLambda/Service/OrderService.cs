using OrdersApiLambda.DTOs;
using OrdersApiLambda.Entities;
using OrdersApiLambda.Repositories;

namespace OrdersApiLambda.Services;

public class OrderService
{
    private readonly OrderRepository _repository;

    public OrderService(OrderRepository repository)
    {
        _repository = repository;
    }

    public async Task<(bool Ok, string? Error, Order? Order)> CreateAsync(CreateOrderRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Cliente))
            return (false, "El cliente es obligatorio.", null);

        if (request.Monto <= 0)
            return (false, "El monto debe ser mayor a 0.", null);

        var order = new Order
        {
            Id = Guid.NewGuid().ToString(),
            Cliente = request.Cliente.Trim(),
            Monto = request.Monto,
            Fecha = DateTime.UtcNow
        };

        await _repository.SaveAsync(order);

        return (true, null, order);
    }

    public Task<Order?> GetByIdAsync(string id)
    {
        return _repository.GetByIdAsync(id);
    }

    public Task<List<Order>> GetAllAsync()
    {
        return _repository.GetAllAsync();
    }

    public Task DeleteAsync(string id)
    {
        return _repository.DeleteAsync(id);
    }
}