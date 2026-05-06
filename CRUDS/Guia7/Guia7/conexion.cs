using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace Guia7
{
    class conexion
    {
        //Parametroc para la cadena de conecion
        public string servidor, usuario, clave, db;
        public string cadena;
        //funcion que tendra la cadena de conexion
        public void conec()
        {
            servidor = "localhost\\SQLEXPRESS";
            db = "bd_19858939";
            usuario = "sa";
            clave = "123456";
            cadena = "server=" + servidor + ";uid=" + usuario + ";pwd=" + clave + ";database=" + db;
        }
    }
}
