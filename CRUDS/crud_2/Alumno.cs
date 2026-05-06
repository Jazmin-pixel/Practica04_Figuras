using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.OleDb;

namespace crud_2
{
    public partial class Alumno: Form
    {
        // Instancia de tu clase conexión
        conexion c = new conexion();
        SqlConnection conn1;
        public Alumno()
        {
            InitializeComponent();
            c.conec(); // Carga los parámetros del servidor y BD Crud_2
            conn1 = new SqlConnection(c.cadena);
        }

        private void Materia_Click(object sender, EventArgs e)
        {
            Materia frmMat = new Materia();
            frmMat.Show();
            this.Hide();
        }

        private void Buscar_Click(object sender, EventArgs e)
        {
            Modificar2 frmA2 = new Modificar2();
            frmA2.Show();
            this.Hide();
        }

        private void Insertar_Click(object sender, EventArgs e)
        {
            try
            {
                // La edad es int, por eso no lleva comillas simples en el SQL
                string sql = "INSERT INTO Alumno (CodigoAlumno, PrimerNombre, SegundoNombre, PrimerApellido, SegundoApellido, Edad, Direccion) " +
                             "VALUES ('" + CodigoAlumno.Text + "', '" + PrimerNombre1.Text + "', '" + SegundoNombre1.Text + "', '" +
                             PrimerApellido1.Text + "', '" + SegundoApellido1.Text + "', " + Edad.Text + ", '" + Direccion1.Text + "')";

                SqlCommand cmd = new SqlCommand(sql, conn1);
                conn1.Open();
                cmd.ExecuteNonQuery();
                MessageBox.Show("Alumno insertado correctamente en Crud_2");
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al insertar: " + ex.Message);
            }
            finally
            {
                conn1.Close();
            }
        }
        private void LimpiarCampos()
        {
            CodigoAlumno.Clear();
            PrimerNombre1.Clear();
            SegundoNombre1.Clear();
            PrimerApellido1.Clear();
            SegundoApellido1.Clear();
            Edad.Clear();
            Direccion1.Clear();
        }

        private void Alumno_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }
    }
}
