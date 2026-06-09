using Microsoft.AspNetCore.Mvc;
using VappApi.Models;
using VappApi.Services;

namespace VappApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PedidosController : ControllerBase
{
    private readonly PedidoService _service;

    public PedidosController(PedidoService service)
    {
        _service = service;
    }

    [HttpPost]
    public async Task<IActionResult> Crear([FromBody] Pedido pedido)
    {
        if (string.IsNullOrWhiteSpace(pedido.Nombre) ||
            string.IsNullOrWhiteSpace(pedido.Correo) ||
            string.IsNullOrWhiteSpace(pedido.Producto))
            return BadRequest("Todos los campos son obligatorios.");

        var resultado = await _service.CrearPedidoAsync(pedido);
        return Ok(resultado);
    }

    [HttpGet("{codigo}")]
    public async Task<IActionResult> Consultar(string codigo)
    {
        var pedido = await _service.ConsultarPedidoAsync(codigo);
        if (pedido == null) return NotFound("Pedido no encontrado.");
        return Ok(pedido);
    }
}