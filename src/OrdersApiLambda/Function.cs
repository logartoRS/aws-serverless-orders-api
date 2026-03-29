using System.Text.Json;
using Amazon.DynamoDBv2;
using Amazon.Lambda.APIGatewayEvents;
using Amazon.Lambda.Core;
using OrdersApiLambda.DTOs;
using OrdersApiLambda.Repositories;
using OrdersApiLambda.Services;

[assembly: LambdaSerializer(typeof(Amazon.Lambda.Serialization.SystemTextJson.DefaultLambdaJsonSerializer))]

namespace OrdersApiLambda;

public class Function
{
    private readonly OrderService _service;

    public Function()
    {
        var client = new AmazonDynamoDBClient();
        var tableName = Environment.GetEnvironmentVariable("TABLE_NAME") ?? "OrdersTable";

        var repository = new OrderRepository(client, tableName);
        _service = new OrderService(repository);
    }

    public async Task<APIGatewayHttpApiV2ProxyResponse> FunctionHandler(
        APIGatewayHttpApiV2ProxyRequest request,
        ILambdaContext context)
    {
        var method = request.RequestContext?.Http?.Method?.ToUpperInvariant();
        var path = request.RawPath ?? "";
        var requestId = request.RequestContext?.RequestId ?? Guid.NewGuid().ToString();

        context.Logger.LogLine($"RequestId={requestId} Method={method} Path={path}");

        try
        {
            return method switch
            {
                "POST" => await CreateOrder(request, context, requestId),
                "GET" => request.PathParameters != null &&
                         request.PathParameters.TryGetValue("id", out var id) &&
                         !string.IsNullOrWhiteSpace(id)
                    ? await GetOrder(id, context, requestId)
                    : await GetAllOrders(context, requestId),
                "DELETE" => request.PathParameters != null &&
                            request.PathParameters.TryGetValue("id", out var deleteId) &&
                            !string.IsNullOrWhiteSpace(deleteId)
                    ? await DeleteOrder(deleteId, context, requestId)
                    : Response(400, new { message = "Falta el id", requestId }),
                _ => Response(400, new { message = $"Método no soportado: {method}", requestId })
            };
        }
        catch (Exception ex)
        {
            context.Logger.LogLine($"RequestId={requestId} Error={ex}");
            return Response(500, new { message = "Error interno", requestId });
        }
    }

    private async Task<APIGatewayHttpApiV2ProxyResponse> CreateOrder(
        APIGatewayHttpApiV2ProxyRequest request,
        ILambdaContext context,
        string requestId)
    {
        if (string.IsNullOrWhiteSpace(request.Body))
            return Response(400, new { message = "Body vacío", requestId });

        var createRequest = JsonSerializer.Deserialize<CreateOrderRequest>(
            request.Body,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

        if (createRequest == null)
            return Response(400, new { message = "Body inválido", requestId });

        var result = await _service.CreateAsync(createRequest);

        if (!result.Ok)
            return Response(400, new { message = result.Error, requestId });

        context.Logger.LogLine($"RequestId={requestId} OrderCreated Id={result.Order!.Id}");

        return Response(201, result.Order);
    }

    private async Task<APIGatewayHttpApiV2ProxyResponse> GetOrder(
        string id,
        ILambdaContext context,
        string requestId)
    {
        var order = await _service.GetByIdAsync(id);

        if (order == null)
            return Response(404, new { message = "No encontrado", requestId });

        context.Logger.LogLine($"RequestId={requestId} OrderFound Id={id}");

        return Response(200, order);
    }

    private async Task<APIGatewayHttpApiV2ProxyResponse> GetAllOrders(
        ILambdaContext context,
        string requestId)
    {
        var orders = await _service.GetAllAsync();

        context.Logger.LogLine($"RequestId={requestId} OrdersCount={orders.Count}");

        return Response(200, orders);
    }

    private async Task<APIGatewayHttpApiV2ProxyResponse> DeleteOrder(
        string id,
        ILambdaContext context,
        string requestId)
    {
        await _service.DeleteAsync(id);

        context.Logger.LogLine($"RequestId={requestId} OrderDeleted Id={id}");

        return Response(200, new { message = "Eliminado", id, requestId });
    }

    private static APIGatewayHttpApiV2ProxyResponse Response(int status, object body)
    {
        return new APIGatewayHttpApiV2ProxyResponse
        {
            StatusCode = status,
            Body = JsonSerializer.Serialize(body),
            Headers = new Dictionary<string, string>
            {
                ["Content-Type"] = "application/json"
            }
        };
    }
}