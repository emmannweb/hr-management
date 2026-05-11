using HrManagement.Infrastructure;
using HrManagement.Application;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Configuration.AddUserSecrets<Program>();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddApplication();
builder.Services.AddControllers();


builder.Services.AddOpenApi(options =>
{
    options.AddDocumentTransformer((document, context, cancellationToken) =>
    {
        document.Info.Title = "Hr Management API"; // Your custom title
        document.Info.Version = "v1";
        document.Info.Description = "Clean architecture Hr Management project.";
        return Task.CompletedTask;
    });
});


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.UseSwaggerUI(options =>
    {
        // Must match the URL you just tested manually
        options.SwaggerEndpoint("/openapi/v1.json", "HR Management API V1");

        // This matches your launchSettings.json "api-docs"
        options.RoutePrefix = "api-docs";
    });
}



app.UseAuthorization();

app.MapControllers();

app.Run();

