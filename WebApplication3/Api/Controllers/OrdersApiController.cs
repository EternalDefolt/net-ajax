// API заказов: создать, получить, отменить

using WebApplication3.Api.Contracts;
using WebApplication3.Application.Orders.CancleOrder;
using WebApplication3.Application.Orders.CreateOrder;
using WebApplication3.Application.Orders.GetOrder;
using Microsoft.AspNetCore.Mvc;
using WebApplication3.Api.Extensions;

namespace WebApplication3.Api.Controllers
{




    [ApiController]
    [Route("api/orders")]
    public class OrdersApiController : ControllerBase
    {
        private readonly CreateOrderUseCase _createOrder;
        private readonly GetOrderUseCase _getOrder;
        private readonly CancelOrderUseCase _cancelOrder;

        public OrdersApiController(
            CreateOrderUseCase createOrder,
            GetOrderUseCase getOrder,
            CancelOrderUseCase cancelOrder)
        {
            _createOrder = createOrder;
            _getOrder = getOrder;
            _cancelOrder = cancelOrder;
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Create([FromBody] CreateOrderRequest request, CancellationToken ct)
        {
            var command = new CreateOrderCommand(
                request.CustomerEmail,
                request.Items.Select(i => new CreateOrderItem(i.ProductId, i.Quantity)).ToList());

            var result = await _createOrder.ExecuteAsync(command, ct);

            return result.ToApiResult(this, id =>
                CreatedAtAction(nameof(GetById), new { id }, new { id }));
        }

        [HttpGet("{id:guid}")]
        [ProducesResponseType(typeof(OrderResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status304NotModified)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
        {
            var result = await _getOrder.ExecuteAsync(new GetOrderQuery(id), ct);

            return result.ToApiResult(this, dto =>
            {
                var response = ToResponse(dto);
                var etag = ETagHelper.Create(response);

                // клиент уже видел эту версию, тело не отдаём
                if (ETagHelper.Matches(Request.Headers.IfNoneMatch.ToString(), etag))
                {
                    Response.Headers.ETag = etag;
                    return StatusCode(StatusCodes.Status304NotModified);
                }

                Response.Headers.ETag = etag;
                return Ok(response);
            });
        }

        [HttpPost("{id:guid}/cancel")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status412PreconditionFailed)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status428PreconditionRequired)]
        public async Task<IActionResult> Cancel(Guid id, CancellationToken ct)
        {
            // если If-Match не передан, непонятно, какую версию клиент видел
            var ifMatch = Request.Headers.IfMatch.ToString();
            if (string.IsNullOrWhiteSpace(ifMatch))
                return PreconditionProblem(StatusCodes.Status428PreconditionRequired,
                    "Сначала получите заказ с ETag и пришлите его в If-Match");

            var current = await _getOrder.ExecuteAsync(new GetOrderQuery(id), ct);
            if (!current.IsSuccess)
                return current.ToApiResult(this, _ => NoContent());

            var currentEtag = ETagHelper.Create(ToResponse(current.Value!));

            // версия на сервере другая, клиент правит по устаревшим данным
            if (!ETagHelper.Matches(ifMatch, currentEtag))
                return PreconditionProblem(StatusCodes.Status412PreconditionFailed,
                    "ETag устарел, заказ уже изменён. Получите актуальный GET");

            var result = await _cancelOrder.ExecuteAsync(new CancelOrderCommand(id), ct);
            if (!result.IsSuccess)
                return result.ToApiResult(this, _ => NoContent());

            var updated = await _getOrder.ExecuteAsync(new GetOrderQuery(id), ct);
            if (updated.IsSuccess)
                Response.Headers.ETag = ETagHelper.Create(ToResponse(updated.Value!));

            return NoContent();
        }

        private static OrderResponse ToResponse(OrderDto dto) => new(
            dto.Id,
            dto.CustomerEmail,
            dto.Status.ToString(),
            dto.Total,
            dto.Items.Select(i => new OrderItemResponse(i.ProductId, i.Name, i.Price, i.Quantity)).ToList());

        private IActionResult PreconditionProblem(int status, string detail) =>
            StatusCode(status, new ProblemDetails
            {
                Title = "order.precondition_failed",
                Detail = detail,
                Status = status,
                Instance = HttpContext.Request.Path,
                Extensions = { ["errorType"] = "Conflict" }
            });
    }
}
