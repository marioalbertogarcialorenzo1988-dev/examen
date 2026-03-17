using examenEY.Data;
using examenEY.Models;
using Microsoft.AspNetCore.Mvc;
using System.Collections;
using System.Data;
using System.Net.NetworkInformation;
using System.Reflection;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace examenEY.Controllers
{
    public class UsuariosController : Controller
    {
        private readonly conectar _con;
        public UsuariosController(conectar con)
        {
            _con = con;
        }
        public IActionResult Index()
        {
            DataSet ds = new DataSet();
            int i;
            List<Usuario> lista = new List<Usuario>();
            string sql = $"select * from getUsuarios()";

            i = _con.BuscarSQL(sql, ref ds);
            foreach (DataRow row in ds.Tables[0].Rows)
            {
                lista.Add(new Usuario
                {
                    Id = Convert.ToInt32(row["id"]),
                    Nombre = row["nombre"].ToString(),
                    ApellidoPaterno = row["apellido_paterno"].ToString(),
                    ApellidoMaterno = row["apellido_materno"].ToString(),
                    UsuarioNombre = row["usuario"].ToString(),
                    Correo = row["correo"].ToString(),
                    Estatus = row["estatus"].ToString()
                });
            }

            return View(lista);
        }
        // AQUÍ VA EL PASO 2
        [HttpPost]
        public IActionResult GuardarUsuario(Usuario usuario)
        {
            DataSet ds = new DataSet();
            //if (!ModelState.IsValid)
            //{
            //    return BadRequest(ModelState);
            //}
            string sql = $@"select * from inspdatetaUsuarios(
            '{usuario.Nombre}',
            '{usuario.ApellidoPaterno}',
            '{usuario.ApellidoMaterno}',
            '{usuario.UsuarioNombre}',
            '{usuario.Password}',
            '{usuario.Correo}',
            '{usuario.Estatus}'
            )";

            _con.BuscarSQL(sql, ref ds);

            return Json(true);
        }

        [HttpGet]
        public JsonResult ObtenerUsuario(int id)
        {
            DataSet ds = new DataSet();
            string sql = $"select * from getusuariosid({id})";
            var i = _con.BuscarSQL(sql, ref ds); ; // tu método
            Usuario usua = new Usuario();
            foreach (DataRow row in ds.Tables[0].Rows)
            {
                usua.Id = Convert.ToInt32(row["id"]);
                usua.Nombre = row["nombre"].ToString();
                usua.ApellidoPaterno = row["apellidopaterno"].ToString();
                usua.ApellidoMaterno = row["apellidomaterno"].ToString();
                usua.UsuarioNombre = row["nombreusuario"].ToString();
                usua.Correo = row["correo"].ToString();
                usua.Estatus = row["estatus"].ToString();
                usua.Password = row["password"].ToString();
            }
            
                
            return Json(usua);
        }

        [HttpGet]
        public JsonResult UsuariosPorEstatus()
        {
            DataSet ds = new DataSet();
            string sql = $"select * from getUsuarios()";

            _con.BuscarSQL(sql, ref ds);

            var data = ds.Tables[0].AsEnumerable()
                .GroupBy(row => row["estatus"].ToString())
                .Select(g => new {
                    estatus = g.Key,
                    total = g.Count()
                }).ToList();

            return Json(data);
        }

        [HttpGet]
        public JsonResult UsuariosPorNombre()
        {
            DataSet ds = new DataSet();
            string sql = $"select * from getUsuarios()";

            _con.BuscarSQL(sql, ref ds);

            var data = ds.Tables[0].AsEnumerable()
                .GroupBy(row => row["nombre"].ToString())
                .Select(g => new {
                    nombre = g.Key,
                    total = g.Count()
                })
                .OrderByDescending(x => x.total)
                .Take(5) // opcional (top 5)
                .ToList();

            return Json(data);
        }


    }
}
