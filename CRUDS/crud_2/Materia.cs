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

namespace crud_2
{
    public partial class Materia: Form
    {
        // Instancia de tu clase conexión
        conexion c = new conexion();
        SqlConnection conn1;
        public Materia()
        {
            InitializeComponent();
            c.conec(); // Carga la base de datos Crud_2 configurada en tu clase
            conn1 = new SqlConnection(c.cadena);
        }

        private void Alumno_Click(object sender, EventArgs e)
        {
            Alumno frmAlu = new Alumno();
            frmAlu.Show();
            this.Hide();
        }

        private void Buscar_Click(object sender, EventArgs e)
        {
            Materia2 frmM2 = new Materia2();
            frmM2.Show();
            this.Hide();
        }

        private void Insertar_Click(object sender, EventArgs e)
        {
            try
            {
                // SQL para insertar: UV es entero, no lleva comillas simples
                string sql = "INSERT INTO Materia (CodigoMateria, NombreMateria, UV, Prerequisitos) " +
                             "VALUES ('" + CodigoMateria.Text + "', '" + NombreMateria.Text + "', " +
                             UV.Text + ", '" + Prerequisitos.Text + "')";

                SqlCommand cmd = new SqlCommand(sql, conn1);
                conn1.Open();
                cmd.ExecuteNonQuery();
                MessageBox.Show("Materia guardada exitosamente en Crud_2");
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar: " + ex.Message);
            }
            finally
            {
                conn1.Close();
            }
        }
        private void LimpiarCampos()
        {
            CodigoMateria.Clear();
            NombreMateria.Clear();
            UV.Clear();
            Prerequisitos.Clear();
        }

        private void Materia_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }
    }
}
