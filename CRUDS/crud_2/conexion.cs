using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace crud_2
{
    class conexion
    {
        // Parametros para la cadena de conexion
        public string servidor, usuario, clave, db;
        public string cadena;

        // Funcion que tendrá la cadena de conexion
        public void conec()
        {
            servidor = "localhost\\SQLEXPRESS";
            db = "Crud_2_19858939"; 
            usuario = "sa";
            clave = "123456";
            cadena = "server=" + servidor + ";uid=" + usuario + ";pwd=" + clave + ";database=" + db;
        }
    }
}
