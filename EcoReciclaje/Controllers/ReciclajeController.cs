using System;
using System.Web.Mvc;
using EcoReciclaje.Datos;
using EcoReciclaje.Models;

namespace EcoReciclaje.Controllers
{
    public class ReciclajeController : Controller
    {
        private MaterialDAO materialDAO =
            new MaterialDAO();

        private UsuarioDAO usuarioDAO =
            new UsuarioDAO();

        private RegistroReciclajeDAO registroDAO =
            new RegistroReciclajeDAO();
        private RecompensaDAO recompensaDAO =
    new RecompensaDAO();

        private CanjeDAO canjeDAO =
            new CanjeDAO();
        public ActionResult Canjear()
        {
            CargarDatosCanje();

            return View();
        }


        [HttpPost]
        public ActionResult Canjear(Canje canje)
        {
            CargarDatosCanje();

            if (canje.IdUsuario <= 0)
            {
                ViewBag.Mensaje =
                    "Debe seleccionar un usuario.";

                return View(canje);
            }

            if (canje.IdRecompensa <= 0)
            {
                ViewBag.Mensaje =
                    "Debe seleccionar una recompensa.";

                return View(canje);
            }


            Usuario usuario =
                usuarioDAO.ObtenerPorId(
                    canje.IdUsuario
                );


            Recompensa recompensa =
                recompensaDAO.ObtenerPorId(
                    canje.IdRecompensa
                );


            if (usuario == null)
            {
                ViewBag.Mensaje =
                    "Usuario no encontrado.";

                return View(canje);
            }


            if (recompensa == null)
            {
                ViewBag.Mensaje =
                    "Recompensa no encontrada.";

                return View(canje);
            }


            if (recompensa.Stock <= 0)
            {
                ViewBag.Mensaje =
                    "Esta recompensa está agotada.";

                return View(canje);
            }


            if (usuario.PuntosAcumulados <
                recompensa.PuntosNecesarios)
            {
                ViewBag.Mensaje =
                    "Puntos insuficientes. " +
                    "El usuario tiene " +
                    usuario.PuntosAcumulados +
                    " puntos y necesita " +
                    recompensa.PuntosNecesarios +
                    ".";

                return View(canje);
            }


            canje.Fecha =
                DateTime.Now;

            canje.PuntosUtilizados =
                recompensa.PuntosNecesarios;


            canjeDAO.RealizarCanje(
                canje,
                recompensa.PuntosNecesarios
            );


            ViewBag.Mensaje =
                "¡Recompensa canjeada correctamente! " +
                "Se utilizaron " +
                recompensa.PuntosNecesarios +
                " puntos.";


            ModelState.Clear();

            CargarDatosCanje();

            return View();
        }
        private void CargarDatosCanje()
        {
            ViewBag.UsuariosCanje =
                new SelectList(
                    usuarioDAO.Listar(),
                    "IdUsuario",
                    "Nombre"
                );

            ViewBag.Recompensas =
                new SelectList(
                    recompensaDAO.Listar(),
                    "IdRecompensa",
                    "Nombre"
                );
        }

        // PÁGINA PRINCIPAL
        public ActionResult Index()
        {
            ViewBag.Materiales =
                materialDAO.Listar();

            return View();
        }


        // REGISTRAR USUARIO - GET
        public ActionResult RegistrarUsuario()
        {
            return View();
        }


        // REGISTRAR USUARIO - POST
        [HttpPost]
        public ActionResult RegistrarUsuario(
            Usuario usuario)
        {
            if (string.IsNullOrWhiteSpace(
                usuario.Nombre))
            {
                ViewBag.Mensaje =
                    "Debe ingresar el nombre.";

                return View(usuario);
            }

            if (string.IsNullOrWhiteSpace(
                usuario.Correo))
            {
                ViewBag.Mensaje =
                    "Debe ingresar el correo.";

                return View(usuario);
            }

            usuario.PuntosAcumulados = 0;

            usuarioDAO.Insertar(usuario);

            ViewBag.Mensaje =
                "Usuario registrado correctamente.";

            ModelState.Clear();

            return View();
        }


        // REGISTRAR RECICLAJE - GET
        public ActionResult RegistrarReciclaje()
        {
            CargarListas();

            return View();
        }


        // REGISTRAR RECICLAJE - POST
        [HttpPost]
        public ActionResult RegistrarReciclaje(
            RegistroReciclaje registro)
        {
            CargarListas();

            if (registro.IdUsuario <= 0)
            {
                ViewBag.Mensaje =
                    "Debe seleccionar un usuario.";

                return View(registro);
            }

            if (registro.IdMaterial <= 0)
            {
                ViewBag.Mensaje =
                    "Debe seleccionar un material.";

                return View(registro);
            }

            if (registro.CantidadKg <= 0)
            {
                ViewBag.Mensaje =
                    "La cantidad debe ser mayor a cero.";

                return View(registro);
            }


            Material material =
                materialDAO.ObtenerPorId(
                    registro.IdMaterial
                );


            if (material == null)
            {
                ViewBag.Mensaje =
                    "Material no encontrado.";

                return View(registro);
            }


            registro.PuntosObtenidos =
                material.CalcularPuntos(
                    registro.CantidadKg
                );

            registro.Fecha =
                DateTime.Now;


            registroDAO.Insertar(registro);


            ViewBag.Mensaje =
                "Reciclaje registrado correctamente. " +
                "Puntos obtenidos: " +
                registro.PuntosObtenidos;


            ModelState.Clear();

            CargarListas();

            return View();
        }


        // ESTADÍSTICAS E HISTORIAL
        public ActionResult Estadisticas()
        {
            ViewBag.Estadisticas =
                registroDAO.ObtenerEstadisticas();

            ViewBag.Registros =
                registroDAO.Listar();

            ViewBag.Usuarios =
                usuarioDAO.Listar();

            ViewBag.Materiales =
                materialDAO.Listar();

            return View();
        }


        // CARGAR USUARIOS Y MATERIALES
        private void CargarListas()
        {
            ViewBag.Usuarios =
                new SelectList(
                    usuarioDAO.Listar(),
                    "IdUsuario",
                    "Nombre"
                );

            ViewBag.ListaMateriales =
                new SelectList(
                    materialDAO.Listar(),
                    "IdMaterial",
                    "Nombre"
                );
        }
    }
}