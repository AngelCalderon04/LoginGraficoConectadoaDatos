using System.Data.SqlClient;
using System.Reflection.Metadata.Ecma335;

namespace CapaDatos
{
    public class ConexionDatos
    {


        public static SqlConnection conexion()
        {

            string Conexion = "Data source=.; initial catalog =UCE; integrated security = true";
            SqlConnection conexion = new SqlConnection(Conexion);
            return conexion;
        }
    }
}
