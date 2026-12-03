using Microsoft.AspNetCore.Mvc;
using OrderService.Models;
using OrderService.Services;

namespace OrderService.Controllers;

[ApiController]
[Route("orders")]
public class OrdersController : ControllerBase
{
    private readonly OrderStore _orderStore;

    public OrdersController(OrderStore orderStore)
    {
        _orderStore = orderStore;
    }

    [HttpPost]
    public IActionResult CreateOrder(Order order)
    {
        var createdOrder = _orderStore.Add(order);

        return CreatedAtAction(
            nameof(GetOrder),
            new { id = createdOrder.Id },
            createdOrder);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetOrder(int id)
    {
        await Task.Delay(50);

        var order = _orderStore.GetById(id);

        if (order == null)
        {
            return NotFound();
        }

        return Ok(order);
    }

    [HttpGet("/customers/{customerId}/orders")]
    public IActionResult GetCustomerOrders(int customerId)
    {
        var orders = _orderStore.GetByCustomerId(customerId);

        return Ok(orders);
    }
}