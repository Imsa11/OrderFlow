
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;
using System.Security.Claims;
using OrderFlow.Web.Models;

namespace OrderFlow.Web.Controllers
{
    public class AuthController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public AuthController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel modelo)
        {
            if (!ModelState.IsValid)
            {
                return View(modelo);
            }

            var client = _httpClientFactory.CreateClient("OrderFlowAPI");

            var respuesta = await client.PostAsJsonAsync(
                "api/Auth/login",
                new
                {
                    correo = modelo.Correo,
                    password = modelo.Password
                }
            );

            if (!respuesta.IsSuccessStatusCode)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Correo o contraseña incorrectos."
                );

                return View(modelo);
            }

            var resultado = await respuesta.Content
                .ReadFromJsonAsync<AuthApiResponse>();

            if (resultado == null ||
                string.IsNullOrWhiteSpace(resultado.Token) ||
                resultado.Usuario == null ||
                !resultado.Usuario.Activo)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "No fue posible iniciar sesión."
                );

                return View(modelo);
            }

            var claims = new List<Claim>
            {
                new Claim(
                    ClaimTypes.NameIdentifier,
                    resultado.Usuario.Id.ToString()
                ),
                new Claim(
                    ClaimTypes.Name,
                    $"{resultado.Usuario.Nombre} {resultado.Usuario.Apellido}"
                ),
                new Claim(
                    ClaimTypes.Email,
                    resultado.Usuario.Correo
                ),
                new Claim(
                    ClaimTypes.Role,
                    resultado.Usuario.Rol
                ),
                new Claim(
                    "AccessToken",
                    resultado.Token
                )
            };

            var identity = new ClaimsIdentity(
                claims,
                CookieAuthenticationDefaults.AuthenticationScheme
            );

            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal
            );
switch (resultado.Usuario.Rol)
{
    case "Administrador":
        return RedirectToAction("Index", "Administracion");

    case "Cocina":
        return RedirectToAction("Index", "Cocina");

    case "Barra":
        return RedirectToAction("Index", "Barra");

    case "Cajero":
        return RedirectToAction("Index", "Caja");

    case "Mesero":
        return RedirectToAction("Login", "Auth");

    default:
        await HttpContext.SignOutAsync(
            CookieAuthenticationDefaults.AuthenticationScheme
        );

        ModelState.AddModelError(
            string.Empty,
            "El rol del usuario no tiene acceso al sistema web."
        );

        return View(modelo);
}
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme
            );

            return RedirectToAction("Login", "Auth");
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}
