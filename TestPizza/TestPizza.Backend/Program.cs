using Microsoft.OpenApi.Models;
using TestPizza.Backend.Data;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddSqlite<PizzaStoreContext>("Data Source=pizzas.db");
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c=>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "TestPizza.Backend", Version = "v1" });
});
builder.Services.AddScoped<ISpecials, SpecialsData>();
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "TestPizza.Backend v1"));
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

var scopefactory = app.Services.GetRequiredService<IServiceScopeFactory>();
using (var scope = scopefactory.CreateScope())
{     
    var db = scope.ServiceProvider.GetRequiredService<PizzaStoreContext>();
    db.Database.EnsureCreated();
    SeedData.Initialize(db);
}

app.Run();
