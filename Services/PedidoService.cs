using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.Model;
using VappApi.Models;

namespace VappApi.Services;

public class PedidoService
{
    private readonly IAmazonDynamoDB _dynamoDb;
    private const string TableName = "Pedidos";

    public PedidoService(IAmazonDynamoDB dynamoDb)
    {
        _dynamoDb = dynamoDb;
    }

    public async Task<Pedido> CrearPedidoAsync(Pedido pedido)
    {
        pedido.Codigo = $"PED-{Guid.NewGuid().ToString()[..8].ToUpper()}";
        pedido.FechaCreacion = DateTime.UtcNow.ToString("o");

        var request = new PutItemRequest
        {
            TableName = TableName,
            Item = new Dictionary<string, AttributeValue>
            {
                { "Codigo",        new AttributeValue { S = pedido.Codigo } },
                { "Nombre",        new AttributeValue { S = pedido.Nombre } },
                { "Correo",        new AttributeValue { S = pedido.Correo } },
                { "Producto",      new AttributeValue { S = pedido.Producto } },
                { "FechaCreacion", new AttributeValue { S = pedido.FechaCreacion } }
            }
        };

        await _dynamoDb.PutItemAsync(request);
        return pedido;
    }

    public async Task<Pedido?> ConsultarPedidoAsync(string codigo)
    {
        var request = new GetItemRequest
        {
            TableName = TableName,
            Key = new Dictionary<string, AttributeValue>
            {
                { "Codigo", new AttributeValue { S = codigo } }
            }
        };

        var response = await _dynamoDb.GetItemAsync(request);

        if (!response.IsItemSet) return null;

        return new Pedido
        {
            Codigo        = response.Item["Codigo"].S,
            Nombre        = response.Item["Nombre"].S,
            Correo        = response.Item["Correo"].S,
            Producto      = response.Item["Producto"].S,
            FechaCreacion = response.Item["FechaCreacion"].S
        };
    }
}