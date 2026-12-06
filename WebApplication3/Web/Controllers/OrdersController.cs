using Microsoft.AspNetCore.Mvc;
using WebApplication3.Application.Common.Abstractions;
using WebApplication3.Application.Orders.CancleOrder;
using WebApplication3.Application.Orders.CreateOrder;
using WebApplication3.Application.Orders.GetOrder;
using WebApplication3.Domain;
using WebApplication3.Web.Models;

namespace WebApplication3.Web.Controllers
{
    // страницы заказов: создать, посмотреть, отменить
    public class OrdersController : Controller
    {
        private readonly CreateOrderUseCase _createOrder;
        private readonly GetOrderUseCase _getOrder;
        private readonly CancelOrderUseCase _cancelOrder;
        private readonly IProductRepository _products;

        public OrdersController(
            CreateOrderUseCase createOrder,
            GetOrderUseCase getOrder,
            CancelOrderUseCase cancelOrder,
            IProductRepository products)
        {
            _createOrder = createOrder;
            _getOrder = getOrder;
            _cancelOrder = cancelOrder;
            _products = products;
        }

        [HttpGet]
        public async Task<IActionResult> Create(CancellationToken ct)
        {
            var vm = new CreateOrderViewModel
            {
                CustomerEmail = "student@example.com"
            };

            await FillProductsAsync(vm, ct);
            return View(vm);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateOrderViewModel vm, CancellationToken ct)
        {
            var items = vm.Items ?? new List<CreateOrderItemViewModel>();
            var chosen = items.Where(i => i.Quantity > 0).ToList();

            if (chosen.Count == 0)
                ModelState.AddModelError("", "Выберите хотя бы один товар");

            if (!ModelState.IsValid)
            {
                vm.Items = items;
                await FillProductsAsync(vm, ct);
                return View(vm);
            }

            var command = new CreateOrderCommand(
                vm.CustomerEmail,
                chosen.Select(i => new CreateOrderItem(i.ProductId, i.Quantity)).ToList());

            var result = await _createOrder.ExecuteAsync(command, ct);

            if (!result.IsSuccess)
            {
                ModelState.AddModelError("", result.Error!.Message);
                vm.Items = items;
                await FillProductsAsync(vm, ct);
                return View(vm);
            }

            return RedirectToAction(nameof(Details), new { id = result.Value });
        }

        [HttpGet]
        public async Task<IActionResult> Details(Guid id, CancellationToken ct)
        {
            var result = await _getOrder.ExecuteAsync(new GetOrderQuery(id), ct);
            if (!result.IsSuccess)
                return NotFound(result.Error);

            var dto = result.Value!;
            var vm = new OrderDetailsViewModel
            {
                Id = dto.Id,
                CustomerEmail = dto.CustomerEmail,
                Status = dto.Status switch
                {
                    OrderStatus.Created => "Создан",
                    OrderStatus.Shipped => "Отправлен",
                    OrderStatus.Cancelled => "Отменён",
                    _ => dto.Status.ToString()
                },
                Total = dto.Total,
                CreatedAtUtc = dto.CreatedAtUtc,
                CanBeCancelled = dto.CanBeCancelled,
                Items = dto.Items.Select(i => new OrderItemViewModel
                {
                    ProductId = i.ProductId,
                    Name = i.Name,
                    Price = i.Price,
                    Quantity = i.Quantity
                }).ToList()
            };

            return View(vm);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(Guid id, CancellationToken ct)
        {
            var result = await _cancelOrder.ExecuteAsync(new CancelOrderCommand(id), ct);
            if (!result.IsSuccess)
                TempData["Error"] = result.Error!.Message;

            return RedirectToAction(nameof(Details), new { id });
        }

        private async Task FillProductsAsync(CreateOrderViewModel vm, CancellationToken ct)
        {
            var products = await _products.GetAllAsync(ct);
            vm.Products = products.Select(p => new ProductOptionViewModel
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price,
                Stock = p.Stock
            }).ToList();

            if (vm.Items.Count == 0)
            {
                vm.Items = vm.Products
                    .Select(_ => new CreateOrderItemViewModel())
                    .ToList();
            }
        }
    }
}
