using BlazorEx.Api;
using BlazorEx.Api.Abstractions;
using BlazorEx.Api.Infrastructure;
using BlazorEx.Api.Models;
using BlazorEx.Shared.Dto;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddCors();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseCors(x =>
    {
        x.AllowAnyMethod();
        x.AllowAnyHeader();
        x.SetIsOriginAllowed(_ => true);
    });
}

app.MapPost("/orders", (IOrderRepository repo, CreateOrderDto dto) =>
{
    var newOrder = new OrderEntity
    {
        Id = Guid.NewGuid(),
        Name = dto.Name,
        Description = dto.Description,
        CreatedAt = DateTime.UtcNow,
    };
    repo.AddAsync(newOrder);
    return Results.Ok(newOrder);
}).Produces(201, typeof(CreateOrderDto));

app.MapGet("/orders", async (IOrderRepository repo) =>
{
    var allOrders = await repo.GetAllAsync();
    var dtos = allOrders.Select(x => new OrderListDto
    {
        Name = x.Name
    });
    return Results.Ok(dtos);
}).Produces<IEnumerable<OrderListDto>>();

app.MapGet("/orders/{id:guid}", async (IOrderRepository repo, Guid id) =>
{
    var order = await repo.FirstOrDefaultAsync(o => o.Id == id);
    if (order is null)
        return Results.NotFound();
    var dto = new OrderDetailDto
    {
        Id = order.Id,
        Name = order.Name,
        Description = order.Description,
        UpdatedAt = order.UpdatedAt,
        CreatedAt = order.CreatedAt,
    };
    return Results.Ok(dto);
}).Produces<OrderDetailDto>();

app.MapPut("/orders/{id:guid}", async (IOrderRepository repo, Guid id, UpdateOrderDto updatedOrder) =>
{
    var order = await repo.FirstOrDefaultAsync(o => o.Id == id);
    if (order is null)
        return Results.NotFound();

    order.Name = updatedOrder.Name;
    order.Description = updatedOrder.Description;
    order.UpdatedAt = DateTime.UtcNow;

    return Results.Ok();
}).Produces(200);

app.MapDelete("/orders/{id:guid}", async (IOrderRepository repo, Guid id) =>
{
    var order = await repo.FirstOrDefaultAsync(o => o.Id == id);
    if (order is null)
        return Results.NotFound();
    await repo.RemoveAsync(order);
    return Results.NoContent();
});

app.UseSwaggerUI(c => { c.SwaggerEndpoint("/openapi/v1.json", "OpenApi V1"); });
app.Run();