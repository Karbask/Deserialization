using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);



var app = builder.Build();

app.MapGet("/", () => "I am root!");

// This endpoint will automatically bind the incoming JSON body to the Person object, 
// and it will also validate that the required properties are present.
app.MapPost("/auto", (Person personFromClient) =>
{
    Console.WriteLine(personFromClient);
    personFromClient.UserName = "Tyler Durden";
    return Results.Ok(personFromClient);
});

// This endpoint demonstrates how to manually read the JSON body from the request and bind it to a Person object.
app.MapPost("/json",async (HttpContext context) =>
{
    var personFromClient = await context.Request.ReadFromJsonAsync<Person>();
    return TypedResults.Json(personFromClient);
});

// This endpoint demonstrates how to manually read the JSON body from the request and bind it to a Person object.
app.MapPost("/custom-options",async (HttpContext context) =>
{
    var options = new JsonSerializerOptions
    {
       UnmappedMemberHandling = System.Text.Json.Serialization.JsonUnmappedMemberHandling.Disallow
    };
    var personFromClient = await context.Request.ReadFromJsonAsync<Person>(options);
    return TypedResults.Json(personFromClient);
});

app.MapPost("/xml",async (HttpContext context) =>
{
    var reader = new StreamReader(context.Request.Body);
    var body = await reader.ReadToEndAsync();
    var serializer = new System.Xml.Serialization.XmlSerializer(typeof(Person));

    var stringReader = new StringReader(body);
    var personFromClient = serializer.Deserialize(stringReader);
    return TypedResults.Ok(personFromClient);
});

app.Run();

public class Person
{
   required public string UserName { get; set; }
   public int? UserAge { get; set; }
}
