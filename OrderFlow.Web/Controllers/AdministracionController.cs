
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using OrderFlow.Web.Models;

namespace OrderFlow.Web.Controllers
{
    [Authorize(Roles = "Administrador")]
    public class AdministracionController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public AdministracionController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> Mesas()
{
    var token = User.FindFirst("AccessToken")?.Value;

    if (string.IsNullOrWhiteSpace(token))
    {
        return Challenge();
    }

    var client = _httpClientFactory.CreateClient("OrderFlowAPI");

    client.DefaultRequestHeaders.Authorization =
        new AuthenticationHeaderValue("Bearer", token);

    var respuesta = await client.GetAsync("api/Mesas");

    if (!respuesta.IsSuccessStatusCode)
    {
        return StatusCode((int)respuesta.StatusCode);
    }

    var mesas = await respuesta.Content
        .ReadFromJsonAsync<List<MesaAdministracionViewModel>>();

    return View(mesas ?? new List<MesaAdministracionViewModel>());
}


[HttpGet]
public IActionResult CrearMesa()
{
    return View();
}

[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> CrearMesa(CrearMesaViewModel modelo)
{
    if (!ModelState.IsValid)
    {
        return View(modelo);
    }

    var token = User.FindFirst("AccessToken")?.Value;

    if (string.IsNullOrWhiteSpace(token))
    {
        return Challenge();
    }

    var client = _httpClientFactory.CreateClient("OrderFlowAPI");

    client.DefaultRequestHeaders.Authorization =
        new AuthenticationHeaderValue("Bearer", token);

    var respuesta = await client.PostAsJsonAsync("api/Mesas", new
    {
        numero = modelo.Numero
    });

    if (respuesta.StatusCode == System.Net.HttpStatusCode.Conflict)
    {
        ModelState.AddModelError(
            "Numero",
            "Ya existe una mesa con ese número."
        );

        return View(modelo);
    }

    if (!respuesta.IsSuccessStatusCode)
    {
        ModelState.AddModelError(
            string.Empty,
            "No fue posible registrar la mesa."
        );

        return View(modelo);
    }

    TempData["Mensaje"] = "Mesa registrada correctamente.";

    return RedirectToAction("Mesas");
}


[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> CambiarEstadoMesa(int id)
{
    var token = User.FindFirst("AccessToken")?.Value;

    if (string.IsNullOrWhiteSpace(token))
    {
        return Challenge();
    }

    var client = _httpClientFactory.CreateClient("OrderFlowAPI");

    client.DefaultRequestHeaders.Authorization =
        new AuthenticationHeaderValue("Bearer", token);

    var respuesta = await client.PutAsync(
        $"api/Mesas/{id}/estado",
        null
    );

    if (!respuesta.IsSuccessStatusCode)
    {
        TempData["Error"] = "No fue posible cambiar el estado de la mesa.";
        return RedirectToAction("Mesas");
    }

    TempData["Mensaje"] = "Estado de la mesa actualizado correctamente.";

    return RedirectToAction("Mesas");
}



        public async Task<IActionResult> Usuarios()
        {
            var token = User.FindFirst("AccessToken")?.Value;

            if (string.IsNullOrWhiteSpace(token))
            {
                return Challenge();
            }

            var client = _httpClientFactory.CreateClient("OrderFlowAPI");

            client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            var respuesta = await client.GetAsync("api/Usuarios");

            if (!respuesta.IsSuccessStatusCode)
            {
                return StatusCode((int)respuesta.StatusCode);
            }

            var usuarios = await respuesta.Content
                .ReadFromJsonAsync<List<UsuarioApiResponse>>();

            return View(usuarios ?? new List<UsuarioApiResponse>());
        }

        [HttpGet]
public IActionResult CrearMesero()
{
    return View();
}


[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> CrearMesero(CrearMeseroViewModel modelo)
{
    if (!ModelState.IsValid)
    {
        return View(modelo);
    }

    var token = User.FindFirst("AccessToken")?.Value;

    if (string.IsNullOrWhiteSpace(token))
    {
        return Challenge();
    }

    var client = _httpClientFactory.CreateClient("OrderFlowAPI");

    client.DefaultRequestHeaders.Authorization =
        new AuthenticationHeaderValue("Bearer", token);

    var respuesta = await client.PostAsJsonAsync("api/Usuarios/meseros", new
    {
        nombre = modelo.Nombre,
        pin = modelo.Pin
    });

    if (respuesta.StatusCode == System.Net.HttpStatusCode.Conflict)
    {
        ModelState.AddModelError("Pin", "Ese PIN ya está asignado a otro mesero.");
        return View(modelo);
    }

    if (!respuesta.IsSuccessStatusCode)
    {
        ModelState.AddModelError(string.Empty, "No fue posible registrar al mesero.");
        return View(modelo);
    }

    TempData["Mensaje"] = "Mesero registrado correctamente.";

    return RedirectToAction("Usuarios");
}

[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> CambiarEstadoUsuario(int id)
{
    var token = User.FindFirst("AccessToken")?.Value;

    if (string.IsNullOrWhiteSpace(token))
    {
        return Challenge();
    }

    var client = _httpClientFactory.CreateClient("OrderFlowAPI");

    client.DefaultRequestHeaders.Authorization =
        new AuthenticationHeaderValue("Bearer", token);

    var respuesta = await client.PutAsync(
        $"api/Usuarios/{id}/estado",
        null
    );

    if (!respuesta.IsSuccessStatusCode)
    {
        TempData["Error"] = "No fue posible actualizar el estado del usuario.";
        return RedirectToAction("Usuarios");
    }

    TempData["Mensaje"] = "Estado del usuario actualizado correctamente.";

    return RedirectToAction("Usuarios");
}

    }
}
