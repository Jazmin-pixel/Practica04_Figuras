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
    public partial class Materia2: Form
    {
        conexion c = new conexion();
        SqlConnection conn1;
        public Materia2()
        {
            InitializeComponent();
            c.conec();
            conn1 = new SqlConnection(c.cadena);
        }

        private void Buscar2_Click(object sender, EventArgs e)
        {
            try
            {
                string sql = "SELECT * FROM Materia WHERE CodigoMateria = '" + CodigoMateria2.Text + "'";
                SqlCommand cmd = new SqlCommand(sql, conn1);
                conn1.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    NombreMateria2.Text = dr["NombreMateria"].ToString();
                    UV2.Text = dr["UV"].ToString();
                    Prerequisitos2.Text = dr["Prerequisitos"].ToString();

                    // Se habilitan los botones para que el formulario quede funcional
                    Modificar2.Enabled = true;
                    Eliminar2.Enabled = true;
                }
                else
                {
                    MessageBox.Show("No se encontró la materia solicitada.");
                }
                dr.Close();
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
            finally { conn1.Close(); }
        }

        private void Modificar2_Click(object sender, EventArgs e)
        {
            try
            {
                string sql = "UPDATE Materia SET NombreMateria='" + NombreMateria2.Text +
                             "', UV=" + UV2.Text + ", Prerequisitos='" + Prerequisitos2.Text +
                             "' WHERE CodigoMateria='" + CodigoMateria2.Text + "'";

                SqlCommand cmd = new SqlCommand(sql, conn1);
                conn1.Open();
                cmd.ExecuteNonQuery();
                MessageBox.Show("Materia actualizada.");

                Regresar();
            }
            catch (Exception ex) { MessageBox.Show("Error al modificar: " + ex.Message); }
            finally { conn1.Close(); }
        }

        private void Eliminar2_Click(object sender, EventArgs e)
        {
            try
            {
                string sql = "DELETE FROM Materia WHERE CodigoMateria = '" + CodigoMateria2.Text + "'";
                SqlCommand cmd = new SqlCommand(sql, conn1);
                conn1.Open();
                cmd.ExecuteNonQuery();
                MessageBox.Show("Materia eliminada.");

                Regresar();
            }
            catch (Exception ex) { MessageBox.Show("Error al eliminar: " + ex.Message); }
            finally { conn1.Close(); }
        }

        private void Regresar()
        {
            Materia frmPrincipal = new Materia();
            frmPrincipal.Show();
            this.Close();
        }

        private void Materia2_FormClosed(object sender, FormClosedEventArgs e)
        {
          
        }
    }
}
