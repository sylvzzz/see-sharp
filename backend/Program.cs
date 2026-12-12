// Create the app builder (services, config, logging)
var builder = WebApplication.CreateBuilder(args);

// Register services that generate the OpenAPI document
builder.Services.AddOpenApi();

// Build the app; from here on we configure the request pipeline
var app = builder.Build();

// Development only
if (app.Environment.IsDevelopment())
{
    // Serve the OpenAPI JSON at /openapi/v1.json
    app.MapOpenApi();

    // Serve Swagger UI at /swagger
    app.UseSwaggerUI(options =>
    {
        // Point the UI to the OpenAPI document
        options.SwaggerEndpoint("/openapi/v1.json", "API v1");
    });
}

// Redirect http requests to https
app.UseHttpsRedirection();

// Start the server and listen for requests
app.Run();