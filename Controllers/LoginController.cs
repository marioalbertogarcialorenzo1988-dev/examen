using examenEY.Data;
using examenEY.Models;
using Microsoft.AspNetCore.Mvc;
using System.Data;
using System.Security.Cryptography;
using System.Text;
namespace examenEY.Controllers
{
    public class LoginController : Controller
    {
        private readonly conectar _con;
        public LoginController(conectar con)
        {
            _con = con;
        }
        public IActionResult Login()
        {
            return View("Login");
        }

        [HttpPost]
        public IActionResult Login(LoginViewModel model)
        {
            DataSet ds = new DataSet();
            int i;
            if (!ModelState.IsValid)
                return View(model);

            model.Password = ObtenerMD5(model.Password);
            string sql = $"select * from logguin('{model.NombreUsuario}','{model.Password}')";
            
            i= _con.BuscarSQL(sql,ref ds);

            if (i > 0)
            {
                HttpContext.Session.SetString("usuario",
                ds.Tables[0].Rows[0]["id"].ToString());

                HttpContext.Session.SetString("nombre",
                    ds.Tables[0].Rows[0]["nombre"].ToString());

                HttpContext.Session.SetString("correo",
                    ds.Tables[0].Rows[0]["correo"].ToString());

                HttpContext.Session.SetString("estatus",
                    ds.Tables[0].Rows[0]["estatus"].ToString());

                return RedirectToAction("Index", "Home");
            }

            ViewBag.Error = "Usuario o contraseña incorrectos";

            return View(model);
        }


        public static string ObtenerMD5(string input)
        {
            using (MD5 md5 = MD5.Create())
            {
                byte[] inputBytes = Encoding.UTF8.GetBytes(input);
                byte[] hashBytes = md5.ComputeHash(inputBytes);

                StringBuilder sb = new StringBuilder();

                for (int i = 0; i < hashBytes.Length; i++)
                {
                    sb.Append(hashBytes[i].ToString("x2")); // formato hexadecimal
                }

                return sb.ToString();
            }
        }
    }
}
