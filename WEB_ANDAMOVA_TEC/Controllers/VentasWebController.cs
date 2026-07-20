using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text;
using WEB_ANDAMOVA_TEC.Models;

namespace WEB_ANDAMOVA_TEC.Controllers
{
    public class VentasWebController : Controller
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiUrl = "http://localhost:5229/api/";

        public VentasWebController()
        {
            _httpClient = new HttpClient();
        }

        // carrito de Compras y Productos
        public async Task<IActionResult> NuevaVenta()
        {
            var prodResponse = await _httpClient.GetAsync($"{_apiUrl}productos");
            var prodJson = await prodResponse.Content.ReadAsStringAsync();
            var productos = JsonConvert.DeserializeObject<List<ProductoViewModel>>(prodJson);

            var cliResponse = await _httpClient.GetAsync($"{_apiUrl}clientes");
            var cliJson = await cliResponse.Content.ReadAsStringAsync();
            var clientes = JsonConvert.DeserializeObject<List<ClienteViewModel>>(cliJson);

            ViewBag.Clientes = clientes;
            return View(productos);
        }

        // envio del carrito al backend del API
        [HttpPost]
        public async Task<IActionResult> ProcesarVenta([FromBody] VentaEstructuraInyeccion modelo)
        {
            var json = JsonConvert.SerializeObject(modelo);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync($"{_apiUrl}ventas", content);
            
            if (response.IsSuccessStatusCode)
            {
                return Json(new { success = true, mensaje = "Venta procesada con éxito." });
            }
            
            var errorJson = await response.Content.ReadAsStringAsync();
            return Json(new { success = false, mensaje = errorJson });
        }

        // historial de ventas
        public async Task<IActionResult> Historial(int? clienteId)
        {
            var cliResponse = await _httpClient.GetAsync($"{_apiUrl}clientes");
            var cliJson = await cliResponse.Content.ReadAsStringAsync();
            ViewBag.Clientes = JsonConvert.DeserializeObject<List<ClienteViewModel>>(cliJson);

            List<VentaViewModel> historial = new List<VentaViewModel>();

            if (clienteId.HasValue)
            {
                var response = await _httpClient.GetAsync($"{_apiUrl}ventas/cliente/{clienteId}");
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    historial = JsonConvert.DeserializeObject<List<VentaViewModel>>(json);
                }
                ViewBag.ClienteSeleccionado = clienteId;
            }

            return View(historial);
        }
    }
}