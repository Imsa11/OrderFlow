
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

public async Task<IActionResult> Categorias()
{
    var token = User.FindFirst("AccessToken")?.Value;

    if (string.IsNullOrWhiteSpace(token))
    {
        return Challenge();
    }

    var client = _httpClientFactory.CreateClient("OrderFlowAPI");

    client.DefaultRequestHeaders.Authorization =
        new AuthenticationHeaderValue("Bearer", token);

    var respuesta = await client.GetAsync("api/Categorias");

    if (!respuesta.IsSuccessStatusCode)
    {
        return StatusCode((int)respuesta.StatusCode);
    }

    var categorias = await respuesta.Content
        .ReadFromJsonAsync<List<CategoriaAdministracionViewModel>>();

    return View(categorias ?? new List<CategoriaAdministracionViewModel>());
}

public async Task<IActionResult> Productos(string? busqueda, int? categoriaId)
{
    var token = User.FindFirst("AccessToken")?.Value;

    if (string.IsNullOrWhiteSpace(token))
    {
        return Challenge();
    }

    var client = _httpClientFactory.CreateClient("OrderFlowAPI");

    client.DefaultRequestHeaders.Authorization =
        new AuthenticationHeaderValue("Bearer", token);

    var url = "api/Productos?";

    if (!string.IsNullOrWhiteSpace(busqueda))
    {
        url += $"busqueda={Uri.EscapeDataString(busqueda)}&";
    }

    if (categoriaId.HasValue)
    {
        url += $"categoriaId={categoriaId.Value}";
    }

    var productos = await client.GetFromJsonAsync<List<ProductoAdministracionViewModel>>(url);

    var categorias = await client.GetFromJsonAsync<List<CategoriaAdministracionViewModel>>(
        "api/Categorias");

    ViewBag.Categorias = categorias?
        .Where(c => c.Activa)
        .ToList() ?? new List<CategoriaAdministracionViewModel>();

    ViewBag.Busqueda = busqueda;
    ViewBag.CategoriaId = categoriaId;

    return View(productos ?? new List<ProductoAdministracionViewModel>());
}

[HttpGet]
public async Task<IActionResult> CrearCategoria()
{
    var token = User.FindFirst("AccessToken")?.Value;

    if (string.IsNullOrWhiteSpace(token))
    {
        return Challenge();
    }

    var client = _httpClientFactory.CreateClient("OrderFlowAPI");

    client.DefaultRequestHeaders.Authorization =
        new AuthenticationHeaderValue("Bearer", token);

    var respuesta = await client.GetAsync("api/Categorias");

    if (!respuesta.IsSuccessStatusCode)
    {
        return StatusCode((int)respuesta.StatusCode);
    }

    var categorias = await respuesta.Content
        .ReadFromJsonAsync<List<CategoriaAdministracionViewModel>>();

    ViewBag.CategoriasPrincipales = categorias?
        .Where(c => c.CategoriaPadreId == null && c.Activa)
        .ToList() ?? new List<CategoriaAdministracionViewModel>();

    return View();
}

[HttpGet]
public async Task<IActionResult> EditarCategoria(int id)
{
    var token = User.FindFirst("AccessToken")?.Value;

    if (string.IsNullOrWhiteSpace(token))
    {
        return Challenge();
    }

    var client = _httpClientFactory.CreateClient("OrderFlowAPI");

    client.DefaultRequestHeaders.Authorization =
        new AuthenticationHeaderValue("Bearer", token);

    var categorias = await client.GetFromJsonAsync<List<CategoriaAdministracionViewModel>>(
        "api/Categorias");

    var categoria = categorias?.FirstOrDefault(c => c.Id == id);

    if (categoria == null)
    {
        return NotFound();
    }

    ViewBag.CategoriasPrincipales = categorias?
        .Where(c => c.CategoriaPadreId == null && c.Activa && c.Id != id)
        .ToList() ?? new List<CategoriaAdministracionViewModel>();

    var modelo = new CrearCategoriaViewModel
{
    Id = categoria.Id,
    Nombre = categoria.Nombre,
    CategoriaPadreId = categoria.CategoriaPadreId
};

    ViewBag.EsCategoriaPrincipal = categoria.CategoriaPadreId == null;

    return View(modelo);
}

[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> EditarCategoria(CrearCategoriaViewModel modelo)
{
    var token = User.FindFirst("AccessToken")?.Value;

    if (string.IsNullOrWhiteSpace(token))
    {
        return Challenge();
    }

    var client = _httpClientFactory.CreateClient("OrderFlowAPI");

    client.DefaultRequestHeaders.Authorization =
        new AuthenticationHeaderValue("Bearer", token);

    if (!ModelState.IsValid)
    {
        var categorias = await client.GetFromJsonAsync<List<CategoriaAdministracionViewModel>>(
            "api/Categorias");

        ViewBag.CategoriasPrincipales = categorias?
            .Where(c => c.CategoriaPadreId == null && c.Activa && c.Id != modelo.Id)
            .ToList() ?? new List<CategoriaAdministracionViewModel>();

        ViewBag.EsCategoriaPrincipal = !modelo.CategoriaPadreId.HasValue;

        return View(modelo);
    }

    var respuesta = await client.PutAsJsonAsync(
        $"api/Categorias/{modelo.Id}", modelo);

    if (!respuesta.IsSuccessStatusCode)
    {
        TempData["Error"] = "No se pudo actualizar la categoría. Verifica los datos e inténtalo nuevamente.";
        return RedirectToAction(nameof(EditarCategoria), new { id = modelo.Id });
    }

    TempData["Mensaje"] = "Categoría actualizada correctamente.";

    return RedirectToAction(nameof(Categorias));
}

[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> CambiarEstadoCategoria(int id)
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
        $"api/Categorias/{id}/estado", null);

    if (!respuesta.IsSuccessStatusCode)
    {
        TempData["Error"] = "No se pudo cambiar el estado de la categoría. Verifica que no tenga elementos activos que impidan esta operación.";
        return RedirectToAction(nameof(Categorias));
    }

    TempData["Mensaje"] = "El estado de la categoría se actualizó correctamente.";

    return RedirectToAction(nameof(Categorias));
}

[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> CrearCategoria(CrearCategoriaViewModel modelo)
{
    var token = User.FindFirst("AccessToken")?.Value;

    if (string.IsNullOrWhiteSpace(token))
    {
        return Challenge();
    }

    var client = _httpClientFactory.CreateClient("OrderFlowAPI");

    client.DefaultRequestHeaders.Authorization =
        new AuthenticationHeaderValue("Bearer", token);

    if (!ModelState.IsValid)
    {
        var categorias = await client.GetFromJsonAsync<List<CategoriaAdministracionViewModel>>(
            "api/Categorias");

        ViewBag.CategoriasPrincipales = categorias?
            .Where(c => c.CategoriaPadreId == null && c.Activa)
            .ToList() ?? new List<CategoriaAdministracionViewModel>();

        return View(modelo);
    }

    var respuesta = await client.PostAsJsonAsync("api/Categorias", modelo);

    if (!respuesta.IsSuccessStatusCode)
    {
        TempData["Error"] = "No se pudo registrar la categoría. Verifica los datos e inténtalo nuevamente.";
        return RedirectToAction(nameof(CrearCategoria));
    }

    TempData["Mensaje"] = "Categoría registrada correctamente.";

    return RedirectToAction(nameof(Categorias));
}

[HttpGet]
public async Task<IActionResult> CrearProducto()
{
    var token = User.FindFirst("AccessToken")?.Value;

    if (string.IsNullOrWhiteSpace(token))
    {
        return Challenge();
    }

    var client = _httpClientFactory.CreateClient("OrderFlowAPI");

    client.DefaultRequestHeaders.Authorization =
        new AuthenticationHeaderValue("Bearer", token);

    var categorias = await client.GetFromJsonAsync<List<CategoriaAdministracionViewModel>>(
        "api/Categorias");

    ViewBag.Subcategorias = categorias?
        .Where(c => c.CategoriaPadreId.HasValue && c.Activa)
        .ToList() ?? new List<CategoriaAdministracionViewModel>();

    return View(new CrearProductoViewModel());
}

[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> CrearProducto(CrearProductoViewModel modelo)
{
    var token = User.FindFirst("AccessToken")?.Value;

    if (string.IsNullOrWhiteSpace(token))
    {
        return Challenge();
    }

    var client = _httpClientFactory.CreateClient("OrderFlowAPI");

    client.DefaultRequestHeaders.Authorization =
        new AuthenticationHeaderValue("Bearer", token);

    if (!ModelState.IsValid)
    {
        var categorias = await client.GetFromJsonAsync<List<CategoriaAdministracionViewModel>>(
            "api/Categorias");

        ViewBag.Subcategorias = categorias?
            .Where(c => c.CategoriaPadreId.HasValue && c.Activa)
            .ToList() ?? new List<CategoriaAdministracionViewModel>();

        return View(modelo);
    }

    var respuesta = await client.PostAsJsonAsync("api/Productos", modelo);

    if (!respuesta.IsSuccessStatusCode)
    {
        TempData["Error"] = "No se pudo registrar el producto. Verifica los datos e inténtalo nuevamente.";
        return RedirectToAction(nameof(CrearProducto));
    }

    TempData["Mensaje"] = "Producto registrado correctamente.";

    return RedirectToAction(nameof(Productos));
}
[HttpGet]
public async Task<IActionResult> EditarProducto(int id)
{
    var token = User.FindFirst("AccessToken")?.Value;

    if (string.IsNullOrWhiteSpace(token))
    {
        return Challenge();
    }

    var client = _httpClientFactory.CreateClient("OrderFlowAPI");

    client.DefaultRequestHeaders.Authorization =
        new AuthenticationHeaderValue("Bearer", token);

    var productos = await client.GetFromJsonAsync<List<ProductoAdministracionViewModel>>(
        "api/Productos");

    var producto = productos?.FirstOrDefault(p => p.Id == id);

    if (producto == null)
    {
        TempData["Error"] = "No se encontró el producto seleccionado.";
        return RedirectToAction(nameof(Productos));
    }

    var categorias = await client.GetFromJsonAsync<List<CategoriaAdministracionViewModel>>(
        "api/Categorias");

    ViewBag.Subcategorias = categorias?
        .Where(c => c.CategoriaPadreId.HasValue && c.Activa)
        .ToList() ?? new List<CategoriaAdministracionViewModel>();

    var modelo = new CrearProductoViewModel
    {
        Id = producto.Id,
        Nombre = producto.Nombre,
        Descripcion = producto.Descripcion,
        Precio = producto.Precio,
        CategoriaId = producto.CategoriaId
    };

    return View(modelo);
}
[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> EditarProducto(CrearProductoViewModel modelo)
{
    var token = User.FindFirst("AccessToken")?.Value;

    if (string.IsNullOrWhiteSpace(token))
    {
        return Challenge();
    }

    var client = _httpClientFactory.CreateClient("OrderFlowAPI");

    client.DefaultRequestHeaders.Authorization =
        new AuthenticationHeaderValue("Bearer", token);

    if (!ModelState.IsValid)
    {
        var categorias = await client.GetFromJsonAsync<List<CategoriaAdministracionViewModel>>(
            "api/Categorias");

        ViewBag.Subcategorias = categorias?
            .Where(c => c.CategoriaPadreId.HasValue && c.Activa)
            .ToList() ?? new List<CategoriaAdministracionViewModel>();

        return View(modelo);
    }

    var respuesta = await client.PutAsJsonAsync(
        $"api/Productos/{modelo.Id}", modelo);

    if (!respuesta.IsSuccessStatusCode)
    {
        TempData["Error"] = "No se pudo actualizar el producto. Verifica los datos e inténtalo nuevamente.";
        return RedirectToAction(nameof(EditarProducto), new { id = modelo.Id });
    }

    TempData["Mensaje"] = "Producto actualizado correctamente.";

    return RedirectToAction(nameof(Productos));
}

[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> CambiarEstadoProducto(int id)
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
        $"api/Productos/{id}/estado", null);

    if (!respuesta.IsSuccessStatusCode)
    {
        TempData["Error"] = "No se pudo cambiar el estado del producto. Verifica que su categoría esté activa.";
    }
    else
    {
        TempData["Mensaje"] = "El estado del producto se actualizó correctamente.";
    }

    return RedirectToAction(nameof(Productos));
}
    }
}
