using ApiCoreEmpleadosRoutes.Data;
using ApiCoreEmpleadosRoutes.Repositories;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddTransient<EmpleadoRepository>();

builder.Services.AddDbContext<EmpleadosContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("SqlAzure")));


builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();



app.MapOpenApi();
app.MapScalarApiReference();
app.MapGet("/", () => Results.Redirect("/scalar/v1"));


app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
