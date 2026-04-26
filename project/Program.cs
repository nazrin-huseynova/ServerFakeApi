using Azure.Core.GeoJson;
using project.DataAccess;
using project.Dtos;
using project.Entities;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace project;

public class Program
{
    static async Task Main(string[] args)
    {
        StepDBContext db = new StepDBContext();
        Repository.ProductRepository repo = new Repository.ProductRepository(db);

        var listener = new TcpListener(IPAddress.Parse("192.168.1.72"), 27001);
        listener.Start();

        Console.WriteLine("Fake TCP Rest API Server started");

        Console.WriteLine("192.168.1.72:27001/products");
        Console.WriteLine("192.168.1.72:27001/products/2");


        while (true)
        {
            var client = await listener.AcceptTcpClientAsync();

            _ = Task.Run(() => HandleClientAsyncs(client));
        }
    }

    static async Task HandleClientAsyncs(TcpClient client)
    {

        using (client)
        {
            await using (var stream = client.GetStream())
            {

                var buffer = new byte[8192];
                var count = await stream.ReadAsync(buffer);
                var rawrequest = Encoding.UTF8.GetString(buffer, 0, count);

                Console.WriteLine("REQUEST"); Console.WriteLine(rawrequest);

                var request = HttpRequest.Parse(rawrequest);

                var response = await Router.HandleAsync(request);
                var bytes = Encoding.UTF8.GetBytes(response);
                await stream.WriteAsync(bytes);
            }
        }
    }
}
public class HttpRequest
{
    public string? Method { get; set; }
    public string? Path { get; set; }
    public string? Body { get; set; }

    public static HttpRequest Parse(string rowrequest)
    {
        var lines = rowrequest.Split("\n", StringSplitOptions.RemoveEmptyEntries);
        var firstLine = lines[0].Trim();
        var parts = firstLine.Split(' ', 1);
        var body = lines.Length > 1 ? string.Join('\n', lines.Skip(1)) : "";

        return new HttpRequest
        {
            Method = parts[0],
            Path = parts.Length > 1 ? parts[1] : "",
            Body = body
        };

    }


}

public static class HTTPResponse
{
    public static string Json(object data)
    {
        return JsonSerializer.Serialize(data, new JsonSerializerOptions
        {
            WriteIndented = true
        });
    }
}
public static class Router
{
    public static async Task<string> HandleAsync(HttpRequest request)
    {
        await using var db = new StepDBContext();
        var repo = new Repository.ProductRepository(db);

        if (request.Method == "GET" && request.Path == "/products")
        {
            var products = await repo.GetAllAsync();
            return HTTPResponse.Json(products);
        }
        if (request.Method == "GET" && request.Path.StartsWith("/products/"))
        {

            var idText = request.Path.Replace("/products/", "");

            if (!int.TryParse(idText, out var id))
            {

                return HTTPResponse.Json(new { message = "Invalid product id" });
            }

            var product = await repo.GetAsync(int.Parse(idText));


            if (product is null)
            {

                return HTTPResponse.Json(new { message = "Product not found" });
            }
            return HTTPResponse.Json(product);
        }
        if (request.Method == "POST" && request.Path == "/products") 
        {


            var dto = JsonSerializer.Deserialize<ProductCreateDto>(request.Body, new JsonSerializerOptions
            {

                PropertyNameCaseInsensitive = true
            });

            if (dto is null || string.IsNullOrWhiteSpace(dto.Name)) {

                return HTTPResponse.Json(new { message = "Invalid product data" });
            }

            var product = new Product
            {

                Name = dto.Name,
                Price = dto.Price
            };


repo.Add(product);
            return HTTPResponse.Json(product);
        }
        if (request.Method == "PUT" && request.Path.StartsWith("/products/"))
        {
            var idText = request.Path.Replace("/products/", "");

            if (!int.TryParse(idText, out var id))
            {
                return HTTPResponse.Json(new { message = "Invalid product id" });
            }

            var dto = JsonSerializer.Deserialize<ProductCreateDto>(request.Body, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            if (dto is null || string.IsNullOrWhiteSpace(dto.Name))
            {
                return HTTPResponse.Json(new { message = "Invalid product data" });
            }

            var existingProduct = await repo.GetAsync(id);

            if (existingProduct is null)
            {
                return HTTPResponse.Json(new { message = "Product not found" });
            }

           
            existingProduct.Name = dto.Name;
            existingProduct.Price = dto.Price;

            await repo.UpdateAsync(existingProduct);

            return HTTPResponse.Json(existingProduct);
        }
        if (request.Method == "PATCH" && request.Path.StartsWith("/products/"))
        {
            var idText = request.Path.Replace("/products/", "");

            if (!int.TryParse(idText, out var id))
            {
                return HTTPResponse.Json(new { message = "Invalid product id" });
            }

            var existingProduct = await repo.GetAsync(id);

            if (existingProduct is null)
            {
                return HTTPResponse.Json(new { message = "Product not found" });
            }

            var jsonDoc = JsonDocument.Parse(request.Body);

            if (jsonDoc.RootElement.TryGetProperty("name", out var nameProp))
            {
                existingProduct.Name = nameProp.GetString();
            }

            if (jsonDoc.RootElement.TryGetProperty("price", out var priceProp))
            {
                existingProduct.Price = priceProp.GetDecimal();
            }

            await repo.UpdateAsync(existingProduct);

            return HTTPResponse.Json(existingProduct);
        }

        if (request.Method == "DELETE" && request.Path.StartsWith("/products/"))
        {
            var idText = request.Path.Replace("/products/", "");
            if (!int.TryParse(idText, out var id))
            {
                return HTTPResponse.Json(new { message = "Invalid product id" });
            }
            var existingProduct = await repo.GetAsync(id);
            if (existingProduct is null)
            {
                return HTTPResponse.Json(new { message = "Product not found" });
            }
            await repo.DeleteAsync(id);
            return HTTPResponse.Json(new { message = "Product deleted" });
        }

        return HTTPResponse.Json(null);
    }


}