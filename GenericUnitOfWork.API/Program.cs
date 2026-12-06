using GenericUnitOfWork.API.Interfaces;
using GenericUnitOfWork.API.Services;
using Infra.Persistence.Context;
using Infra.Persistence.Extensions;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    //options.UseSqlServer(
    //    builder.Configuration.GetConnectionString("DefaultConnection")
    //);
    options.UseInMemoryDatabase("GenericUnitOfWorkDb");
});

builder.Services.AddPersistenceRegistered();
builder.Services.AddScoped<IProductService, ProductService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "GenericUnitOfWork.API v1");
    });
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
