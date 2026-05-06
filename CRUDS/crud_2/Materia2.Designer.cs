namespace crud_2
{
    partial class Materia2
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
            this.Eliminar2 = new System.Windows.Forms.Button();
            this.Modificar2 = new System.Windows.Forms.Button();
            this.Buscar2 = new System.Windows.Forms.Button();
            this.Prerequisitos2 = new System.Windows.Forms.TextBox();
            this.UV2 = new System.Windows.Forms.TextBox();
            this.NombreMateria2 = new System.Windows.Forms.TextBox();
            this.CodigoMateria2 = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // Eliminar2
            // 
            this.Eliminar2.Location = new System.Drawing.Point(308, 280);
            this.Eliminar2.Name = "Eliminar2";
            this.Eliminar2.Size = new System.Drawing.Size(75, 23);
            this.Eliminar2.TabIndex = 34;
            this.Eliminar2.Text = "Eliminar";
            this.Eliminar2.UseVisualStyleBackColor = true;
            this.Eliminar2.Click += new System.EventHandler(this.Eliminar2_Click);
            // 
            // Modificar2
            // 
            this.Modificar2.Location = new System.Drawing.Point(174, 280);
            this.Modificar2.Name = "Modificar2";
            this.Modificar2.Size = new System.Drawing.Size(75, 23);
            this.Modificar2.TabIndex = 33;
            this.Modificar2.Text = "Modificar";
            this.Modificar2.UseVisualStyleBackColor = true;
            this.Modificar2.Click += new System.EventHandler(this.Modificar2_Click);
            // 
            // Buscar2
            // 
            this.Buscar2.Location = new System.Drawing.Point(48, 280);
            this.Buscar2.Name = "Buscar2";
            this.Buscar2.Size = new System.Drawing.Size(75, 23);
            this.Buscar2.TabIndex = 32;
            this.Buscar2.Text = "Buscar";
            this.Buscar2.UseVisualStyleBackColor = true;
            this.Buscar2.Click += new System.EventHandler(this.Buscar2_Click);
            // 
            // Prerequisitos2
            // 
            this.Prerequisitos2.Location = new System.Drawing.Point(124, 216);
            this.Prerequisitos2.Name = "Prerequisitos2";
            this.Prerequisitos2.Size = new System.Drawing.Size(236, 20);
            this.Prerequisitos2.TabIndex = 42;
            this.Prerequisitos2.WordWrap = false;
            // 
            // UV2
            // 
            this.UV2.Location = new System.Drawing.Point(291, 155);
            this.UV2.Name = "UV2";
            this.UV2.Size = new System.Drawing.Size(69, 20);
            this.UV2.TabIndex = 41;
            this.UV2.WordWrap = false;
            // 
            // NombreMateria2
            // 
            this.NombreMateria2.Location = new System.Drawing.Point(124, 155);
            this.NombreMateria2.Name = "NombreMateria2";
            this.NombreMateria2.Size = new System.Drawing.Size(111, 20);
            this.NombreMateria2.TabIndex = 40;
            this.NombreMateria2.WordWrap = false;
            // 
            // CodigoMateria2
            // 
            this.CodigoMateria2.Location = new System.Drawing.Point(124, 85);
            this.CodigoMateria2.Name = "CodigoMateria2";
            this.CodigoMateria2.Size = new System.Drawing.Size(111, 20);
            this.CodigoMateria2.TabIndex = 39;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(33, 223);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(70, 13);
            this.label4.TabIndex = 38;
            this.label4.Text = "Prerequisitos:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(260, 162);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(25, 13);
            this.label3.TabIndex = 37;
            this.label3.Text = "UV:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(33, 162);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(85, 13);
            this.label2.TabIndex = 36;
            this.label2.Text = "Nombre Materia:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(33, 88);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(81, 13);
            this.label1.TabIndex = 35;
            this.label1.Text = "Codigo Materia:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Lucida Handwriting", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(12, 9);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(99, 21);
            this.label5.TabIndex = 43;
            this.label5.Text = "MATERIA";
            // 
            // Materia2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(426, 332);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.Prerequisitos2);
            this.Controls.Add(this.UV2);
            this.Controls.Add(this.NombreMateria2);
            this.Controls.Add(this.CodigoMateria2);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.Eliminar2);
            this.Controls.Add(this.Modificar2);
            this.Controls.Add(this.Buscar2);
            this.Name = "Materia2";
            this.Text = "Materia2";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.Materia2_FormClosed);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button Eliminar2;
        private System.Windows.Forms.Button Modificar2;
        private System.Windows.Forms.Button Buscar2;
        private System.Windows.Forms.TextBox Prerequisitos2;
        private System.Windows.Forms.TextBox UV2;
        private System.Windows.Forms.TextBox NombreMateria2;
        private System.Windows.Forms.TextBox CodigoMateria2;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label5;
    }
}