using examenEY.Data;
using examenEY.Models;
using Microsoft.AspNetCore.Mvc;
using System.Data;

namespace examenEY.Controllers
{
    public class HomeController : Controller
    {
        private readonly conectar _con;
        public HomeController(conectar con)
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
                    ApellidoPaterno = row["apellidoPaterno"].ToString(),
                    ApellidoMaterno = row["apellidoMaterno"].ToString(),
                    UsuarioNombre = row["NombreUsuario"].ToString(),
                    Correo = row["Correo"].ToString(),
                    Estatus = row["Estatus"].ToString()
                });
            }

            return View(lista);
        }
    }
}
