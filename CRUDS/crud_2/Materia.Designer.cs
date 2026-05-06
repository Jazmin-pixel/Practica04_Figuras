namespace crud_2
{
    partial class Materia
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.CodigoMateria = new System.Windows.Forms.TextBox();
            this.NombreMateria = new System.Windows.Forms.TextBox();
            this.UV = new System.Windows.Forms.TextBox();
            this.Prerequisitos = new System.Windows.Forms.TextBox();
            this.Insertar = new System.Windows.Forms.Button();
            this.Buscar = new System.Windows.Forms.Button();
            this.Alumno = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(34, 89);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(81, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Codigo Materia:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(34, 157);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(85, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "Nombre Materia:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(274, 157);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(25, 13);
            this.label3.TabIndex = 2;
            this.label3.Text = "UV:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(34, 210);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(70, 13);
            this.label4.TabIndex = 3;
            this.label4.Text = "Prerequisitos:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Lucida Handwriting", 12F, System.Drawing.FontStyle.Bold);
            this.label5.Location = new System.Drawing.Point(12, 9);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(99, 21);
            this.label5.TabIndex = 4;
            this.label5.Text = "MATERIA";
            // 
            // CodigoMateria
            // 
            this.CodigoMateria.Location = new System.Drawing.Point(125, 86);
            this.CodigoMateria.Name = "CodigoMateria";
            this.CodigoMateria.Size = new System.Drawing.Size(133, 20);
            this.CodigoMateria.TabIndex = 5;
            // 
            // NombreMateria
            // 
            this.NombreMateria.Location = new System.Drawing.Point(125, 154);
            this.NombreMateria.Name = "NombreMateria";
            this.NombreMateria.Size = new System.Drawing.Size(133, 20);
            this.NombreMateria.TabIndex = 6;
            // 
            // UV
            // 
            this.UV.Location = new System.Drawing.Point(305, 154);
            this.UV.Name = "UV";
            this.UV.Size = new System.Drawing.Size(68, 20);
            this.UV.TabIndex = 7;
            // 
            // Prerequisitos
            // 
            this.Prerequisitos.Location = new System.Drawing.Point(125, 207);
            this.Prerequisitos.Name = "Prerequisitos";
            this.Prerequisitos.Size = new System.Drawing.Size(248, 20);
            this.Prerequisitos.TabIndex = 8;
            // 
            // Insertar
            // 
            this.Insertar.Location = new System.Drawing.Point(86, 271);
            this.Insertar.Name = "Insertar";
            this.Insertar.Size = new System.Drawing.Size(75, 23);
            this.Insertar.TabIndex = 9;
            this.Insertar.Text = "Insertar";
            this.Insertar.UseVisualStyleBackColor = true;
            this.Insertar.Click += new System.EventHandler(this.Insertar_Click);
            // 
            // Buscar
            // 
            this.Buscar.Location = new System.Drawing.Point(258, 271);
            this.Buscar.Name = "Buscar";
            this.Buscar.Size = new System.Drawing.Size(75, 23);
            this.Buscar.TabIndex = 10;
            this.Buscar.Text = "Buscar";
            this.Buscar.UseVisualStyleBackColor = true;
            this.Buscar.Click += new System.EventHandler(this.Buscar_Click);
            // 
            // Alumno
            // 
            this.Alumno.Location = new System.Drawing.Point(339, 12);
            this.Alumno.Name = "Alumno";
            this.Alumno.Size = new System.Drawing.Size(75, 23);
            this.Alumno.TabIndex = 11;
            this.Alumno.Text = "Alumno";
            this.Alumno.UseVisualStyleBackColor = true;
            this.Alumno.Click += new System.EventHandler(this.Alumno_Click);
            // 
            // Materia
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(426, 332);
            this.Controls.Add(this.Alumno);
            this.Controls.Add(this.Buscar);
            this.Controls.Add(this.Insertar);
            this.Controls.Add(this.Prerequisitos);
            this.Controls.Add(this.UV);
            this.Controls.Add(this.NombreMateria);
            this.Controls.Add(this.CodigoMateria);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "Materia";
            this.Text = "Materia";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.Materia_FormClosed);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox CodigoMateria;
        private System.Windows.Forms.TextBox NombreMateria;
        private System.Windows.Forms.TextBox UV;
        private System.Windows.Forms.TextBox Prerequisitos;
        private System.Windows.Forms.Button Insertar;
        private System.Windows.Forms.Button Buscar;
        private System.Windows.Forms.Button Alumno;
    }
}