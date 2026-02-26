using AppPruebaWeb1.Data;
using AppPruebaWeb1.Models;
using AppPruebaWeb1.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using System.Threading.Tasks;

namespace AppPruebaWeb1.Controllers
{
    [Authorize(Roles = "Administrador")]
    public class UsuariosController : Controller
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public UsuariosController(UserManager<IdentityUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }

        // GET: Usuarios
        public async Task<IActionResult> Index()
        {
            var usuarios = await _userManager.Users.ToListAsync();

            var listaUsuarios = new List<UsuarioConRolVM>();

            foreach (var user in usuarios)
            {
                var roles = await _userManager.GetRolesAsync(user);
                listaUsuarios.Add(new UsuarioConRolVM
                {
                    Id = user.Id,
                    Email = user.Email,
                    UserName = user.UserName,
                    Rol = roles.FirstOrDefault() ?? "Sin Rol"
                });
            }

            return View(listaUsuarios);
        }

        [HttpGet]
        public IActionResult Create()
        {
            var model = new CrearUsuarioVM
            {
                RolesDisponibles = _roleManager.Roles.Select(r => r.Name!).ToList()
            };
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CrearUsuarioVM model)
        {
            if (!ModelState.IsValid)
            {
                model.RolesDisponibles = _roleManager.Roles.Select(r => r.Name!).ToList();
                return View(model);
            }

            var user = new IdentityUser
            {
                UserName = model.UserName,
                Email = model.Email,
                EmailConfirmed = true
            };

            var result = await _userManager.CreateAsync(user, model.Password);

            if (result.Succeeded)
            {
                await _userManager.AddToRoleAsync(user, model.Rol);
                TempData["Success"] = "Usuario creado exitosamente.";
                return RedirectToAction("Index");
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError("", error.Description);
            }

            model.RolesDisponibles = _roleManager.Roles.Select(r => r.Name!).ToList();
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> EliminarUsuario([FromBody] EliminarUsuarioDto data)
        {
            string id = data.Id;

            var usuario = await _userManager.FindByIdAsync(id);
            if (usuario == null)
                return NotFound();

            var usuarioActualId = _userManager.GetUserId(User);
            if (usuario.Id == usuarioActualId)
            {
                return BadRequest(new { mensaje = "No puedes eliminar tu propio usuario." });
            }

            await _userManager.DeleteAsync(usuario);
            return Ok(new { mensaje = "Usuario eliminado correctamente" });
        }

        [HttpPost]
        public async Task<IActionResult> CambiarRol([FromBody] JsonElement data)
        {
            try
            {
                string userId = data.GetProperty("id").GetString();
                string nuevoRol = data.GetProperty("nuevoRol").GetString();

                var user = await _userManager.FindByIdAsync(userId);
                if (user == null)
                    return Json(new { success = false, mensaje = "Usuario no encontrado" });

                // quitar roles anteriores
                var roles = await _userManager.GetRolesAsync(user);
                await _userManager.RemoveFromRolesAsync(user, roles);

                // asignar rol nuevo
                await _userManager.AddToRoleAsync(user, nuevoRol);

                return Json(new { success = true, mensaje = "Rol actualizado correctamente" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, mensaje = "Error al actualizar el rol: " + ex.Message });
            }
        }



    }
}
