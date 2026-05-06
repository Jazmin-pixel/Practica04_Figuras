using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.OleDb;
using System.Data.SqlClient;

namespace Guia7
{
    public partial class Form1 : Form
    {

        //Defino una variable de tipo Connection
        private SqlConnection conn1;

        //Defino una variable de tipo DataAdapter
        private SqlDataAdapter da1;

        //Defino una variable de tipo DataReader
        private SqlDataReader dr1;

        //define una variable que contendrá la cadena de conexión
        private string sCn1;

        //instacio un variable OleDbConection
        OleDbConnection cnn = new OleDbConnection();

        public Form1()
        {
            InitializeComponent();
            //linea de cinexion con el servidor de base de datos SQL por OLEBD
            cnn.ConnectionString =
            @"PROVIDER=SQLOLEDB;Server=localhost\SQLEXPRESS;Database=bd_19858939;Udi=sa;Pwd=123456";
            //ocultamos el boton modificar
            modificar1.Visible = false;
            //conexion por mesio de SQLCLIENT
            conexion cn1 = new conexion();
            cn1.conec();
            sCn1 = cn1.cadena;
            conn1 = new SqlConnection(sCn1);
            conn1.Open();
        }

        private void buscar1_Click(object sender, EventArgs e)
        {
            //Mostramos los textbox ocultos
            textedad1.Visible = true;
            textnom1.Visible = true;
            textapel1.Visible = true;
            modificar1.Visible = true;
            eliminar1.Visible = true;


            //variable que tendrá la consulta.
            string seleccion;
            seleccion = "Select * From Participantes where Codigo= '" + textcod1.Text + "'";

            da1 = new SqlDataAdapter(seleccion, conn1);

            SqlParameter prm = new SqlParameter("Código", SqlDbType.VarChar);
            prm.Value = textcod1.Text;

            da1.SelectCommand.Parameters.Add(prm);
            dr1 = da1.SelectCommand.ExecuteReader();

            bool encontrado = false;
            while (dr1.Read())
            {
                textnom1.Text = dr1["Nombres"].ToString().Trim();
                textapel1.Text = dr1["Apellidos"].ToString().Trim();
                textedad1.Text = dr1["Edad"].ToString().Trim();
                encontrado = true; // Si entró aquí, es porque encontró datos
            }
            if (encontrado)
            {
                MessageBox.Show("Datos Encontrados");
            }
            else
            {
                MessageBox.Show("No se encontraron datos");
            }
            dr1.Close();
        }

        private void modificar1_Click(object sender, EventArgs e)
        {

            try
            {
                string actualizar;
                actualizar = "update Participantes set ";
                actualizar += "Nombres= '" + textnom1.Text + "', Apellidos= '" + textapel1.Text + "', ";
                actualizar += "Edad=" + textedad1.Text + " where Código= '" + textcod1.Text + "'";

                // USAMOS SqlCommand y conn1 (que es la conexión que declaraste al principio)
                SqlCommand datos = new SqlCommand(actualizar, conn1);

                // Abrimos la conexión que ya tienes definida
                if (conn1.State == ConnectionState.Closed)
                {
                    conn1.Open();
                }

                datos.ExecuteNonQuery();

                MessageBox.Show("REGISTRO ACTUALIZADO");
                Reset();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {

                if (conn1.State == ConnectionState.Open)
                {
                    conn1.Close();
                }
            }
        }

        private void Reset()
        {
            textcod1.Text = "";
            textnom1.Text = "";
            textapel1.Text = "";
            textedad1.Text = "";

            textedad1.Visible = false;
            textnom1.Visible = false;
            textapel1.Visible = false;
            modificar1.Visible = false;

            Form2 formu2 = new Form2();
            //Mostramos el Form2
            formu2.Show();
            //ocultamos el Form1
            this.Hide();
        }

        private void eliminar1_Click(object sender, EventArgs e)
        {
            try
            {
                //Eliminamos basandonos en el codigo ingresado en textcod1
                string eliminar = "DELETE FROM Participantes WHERE Código = '" + textcod1.Text + "'";

                // Usamos 'conn1' que es la conexion del Form1 
                SqlCommand comando = new SqlCommand(eliminar, conn1);

                // Abrimos la conexión
                if (conn1.State == ConnectionState.Closed)
                {
                    conn1.Open();
                }

                // Ejecutamos la accion
                int filasAfectadas = comando.ExecuteNonQuery();

                if (filasAfectadas > 0)
                {
                    MessageBox.Show("REGISTRO ELIMINADO");

                    // Llamamos al metodo Reset() para limpiar y volver al Form2
                    Reset();
                }
                else
                {
                    MessageBox.Show("No se encontró ningún registro con ese código");
                }

                // Cerramos la conexión
                conn1.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar: " + ex.Message);
                if (conn1.State == ConnectionState.Open) conn1.Close();
            }
        }

        private void Form1_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }
    }

}

