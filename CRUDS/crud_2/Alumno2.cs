using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace crud_2
{
    public partial class Modificar2: Form
    {
        conexion c = new conexion();
        SqlConnection conn1;
        public Modificar2()
        {
            InitializeComponent();
            c.conec();
            conn1 = new SqlConnection(c.cadena);
        }

        private void Buscar2_Click(object sender, EventArgs e)
        {
            try
            {
                string sql = "SELECT * FROM Alumno WHERE CodigoAlumno = '" + CodigoAlumno2.Text + "'";
                SqlCommand cmd = new SqlCommand(sql, conn1);
                conn1.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    PrimerNombre2.Text = dr["PrimerNombre"].ToString();
                    SegundoNombre2.Text = dr["SegundoNombre"].ToString();
                    PrimerApellido2.Text = dr["PrimerApellido"].ToString();
                    SegundoApellido2.Text = dr["SegundoApellido"].ToString();
                    Edad2.Text = dr["Edad"].ToString();
                    Direccion2.Text = dr["Direccion"].ToString();

                    // Habilita los botones al encontrar el registro
                    Modificar.Enabled = true;
                    Eliminar2.Enabled = true;
                }
                else
                {
                    MessageBox.Show("No se encontró ningún alumno con ese código.");
                }
                dr.Close();
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
            finally { conn1.Close(); }
        }

        private void Eliminar2_Click(object sender, EventArgs e)
        {
            try
            {
                string sql = "DELETE FROM Alumno WHERE CodigoAlumno = '" + CodigoAlumno2.Text + "'";
                SqlCommand cmd = new SqlCommand(sql, conn1);
                conn1.Open();
                cmd.ExecuteNonQuery();
                MessageBox.Show("Alumno eliminado.");

                RegresarAInicio();
            }
            catch (Exception ex) { MessageBox.Show("Error al eliminar: " + ex.Message); }
            finally { conn1.Close(); }
        }
        private void RegresarAInicio()
        {
            Alumno frmInicio = new Alumno();
            frmInicio.Show();
            this.Close(); // Cierra Alumno2 para liberar memoria
        }

        private void Modificar_Click(object sender, EventArgs e)
        {
            try
            {
                string sql = "UPDATE Alumno SET PrimerNombre='" + PrimerNombre2.Text + "', SegundoNombre='" + SegundoNombre2.Text +
                             "', PrimerApellido='" + PrimerApellido2.Text + "', SegundoApellido='" + SegundoApellido2.Text +
                             "', Edad=" + Edad2.Text + ", Direccion='" + Direccion2.Text + "' WHERE CodigoAlumno='" + CodigoAlumno2.Text + "'";

                SqlCommand cmd = new SqlCommand(sql, conn1);
                conn1.Open();
                cmd.ExecuteNonQuery();
                MessageBox.Show("Datos actualizados exitosamente.");

                RegresarAInicio();
            }
            catch (Exception ex) { MessageBox.Show("Error al modificar: " + ex.Message); }
            finally { conn1.Close(); }
        }

        private void Modificar2_FormClosed(object sender, FormClosedEventArgs e)
        {
            
        }
    }
}
