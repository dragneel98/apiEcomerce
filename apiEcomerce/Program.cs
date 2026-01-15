using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Database connection string
var conectionString = builder.Configuration.GetConnectionString("ConnectionString");
builder.Services.AddDbContext<apiEcomerce.Context.AppDbContext>(options =>
    options.UseNpgsql(conectionString)
);

var app = builder.Build();


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    // Remove MapOpenApi call which changes Swagger endpoints
    // app.MapOpenApi();
    app.UseSwagger();      // serves /swagger/v1/swagger.json
    app.UseSwaggerUI(c =>
    {
        // Serve the UI at application root
        c.RoutePrefix = string.Empty;
        // Ensure the UI requests the correct JSON endpoint
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "api rest aspnet v1");
    });
}
else
{
    // Configure the HTTP request pipeline.
        app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
