using System.Data;
using System.Diagnostics;
using Npgsql;

namespace examenEY.Data
{
    public class conectar
    {
        private string connectionString = "";
       

        public conectar(IConfiguration configuration)
        {
            this.connectionString = configuration.GetConnectionString("produccion");
        }

        public int BuscarSQL(string cmdSQL, ref DataSet oDs)
        {

            NpgsqlConnection oConPGSQL = null;
            NpgsqlDataAdapter oDataAdapterPGSQL = null;
            Console.WriteLine("todos");
            oConPGSQL = new NpgsqlConnection(this.connectionString);
            oDataAdapterPGSQL = new NpgsqlDataAdapter(cmdSQL, oConPGSQL);
            oConPGSQL.Open();
            Console.WriteLine("regreso se abrio coneccion");
            if (oDs != null)
            {
                oDs.Dispose();
                oDs = null;
            }
            Console.WriteLine("regreso se abrio coneccion a");
            oDs = new DataSet();
            oDataAdapterPGSQL.Fill(oDs);
            Console.WriteLine("regreso se abrio coneccion a");
            oDataAdapterPGSQL.Dispose();
            Console.WriteLine("regreso se abrio coneccion a");


            if (oDataAdapterPGSQL != null)
            {
                oDataAdapterPGSQL.Dispose();
            }
            if (oConPGSQL.State == ConnectionState.Open)
            {
                oConPGSQL.Close();
            }
            if (oConPGSQL != null)
            {
                oConPGSQL.Dispose();
            }

            return oDs.Tables[0].Rows.Count;

        }

    }
}
