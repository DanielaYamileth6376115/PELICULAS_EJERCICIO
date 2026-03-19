namespace PELICULAS
{
    partial class frmPeliculas
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.txtCodigo = new System.Windows.Forms.TextBox();
            this.txtTitulo = new System.Windows.Forms.TextBox();
            this.txtMinutos = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.butConsulta = new System.Windows.Forms.Button();
            this.butAlta = new System.Windows.Forms.Button();
            this.butBaja = new System.Windows.Forms.Button();
            this.butModificacion = new System.Windows.Forms.Button();
            this.butAceptar = new System.Windows.Forms.Button();
            this.butCancelar = new System.Windows.Forms.Button();
            this.butSalir = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 25.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(236, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(206, 51);
            this.label1.TabIndex = 0;
            this.label1.Text = "Películas";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(51, 90);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(88, 25);
            this.label2.TabIndex = 1;
            this.label2.Text = "Código:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(51, 152);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(73, 25);
            this.label3.TabIndex = 2;
            this.label3.Text = "Título:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(51, 215);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(105, 25);
            this.label4.TabIndex = 3;
            this.label4.Text = "Duración:";
            // 
            // txtCodigo
            // 
            this.txtCodigo.Location = new System.Drawing.Point(180, 93);
            this.txtCodigo.Name = "txtCodigo";
            this.txtCodigo.Size = new System.Drawing.Size(119, 22);
            this.txtCodigo.TabIndex = 4;
            // 
            // txtTitulo
            // 
            this.txtTitulo.Location = new System.Drawing.Point(180, 155);
            this.txtTitulo.Name = "txtTitulo";
            this.txtTitulo.Size = new System.Drawing.Size(248, 22);
            this.txtTitulo.TabIndex = 5;
            // 
            // txtMinutos
            // 
            this.txtMinutos.Location = new System.Drawing.Point(180, 215);
            this.txtMinutos.Name = "txtMinutos";
            this.txtMinutos.Size = new System.Drawing.Size(119, 22);
            this.txtMinutos.TabIndex = 6;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(321, 215);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(87, 25);
            this.label5.TabIndex = 7;
            this.label5.Text = "minutos";
            // 
            // butConsulta
            // 
            this.butConsulta.BackColor = System.Drawing.Color.LightYellow;
            this.butConsulta.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.butConsulta.Location = new System.Drawing.Point(65, 310);
            this.butConsulta.Name = "butConsulta";
            this.butConsulta.Size = new System.Drawing.Size(123, 51);
            this.butConsulta.TabIndex = 8;
            this.butConsulta.Text = " Consulta";
            this.butConsulta.UseVisualStyleBackColor = false;
            this.butConsulta.Click += new System.EventHandler(this.butConsulta_Click);
            // 
            // butAlta
            // 
            this.butAlta.BackColor = System.Drawing.Color.LightYellow;
            this.butAlta.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.butAlta.Location = new System.Drawing.Point(210, 310);
            this.butAlta.Name = "butAlta";
            this.butAlta.Size = new System.Drawing.Size(123, 51);
            this.butAlta.TabIndex = 9;
            this.butAlta.Text = "Alta";
            this.butAlta.UseVisualStyleBackColor = false;
            this.butAlta.Click += new System.EventHandler(this.butAlta_Click);
            // 
            // butBaja
            // 
            this.butBaja.BackColor = System.Drawing.Color.LightYellow;
            this.butBaja.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.butBaja.Location = new System.Drawing.Point(355, 310);
            this.butBaja.Name = "butBaja";
            this.butBaja.Size = new System.Drawing.Size(123, 51);
            this.butBaja.TabIndex = 10;
            this.butBaja.Text = "Baja";
            this.butBaja.UseVisualStyleBackColor = false;
            this.butBaja.Click += new System.EventHandler(this.butBaja_Click);
            // 
            // butModificacion
            // 
            this.butModificacion.BackColor = System.Drawing.Color.LightYellow;
            this.butModificacion.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.butModificacion.Location = new System.Drawing.Point(502, 310);
            this.butModificacion.Name = "butModificacion";
            this.butModificacion.Size = new System.Drawing.Size(137, 51);
            this.butModificacion.TabIndex = 11;
            this.butModificacion.Text = "Modificación";
            this.butModificacion.UseVisualStyleBackColor = false;
            this.butModificacion.Click += new System.EventHandler(this.butModificacion_Click);
            // 
            // butAceptar
            // 
            this.butAceptar.BackColor = System.Drawing.Color.LightYellow;
            this.butAceptar.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.butAceptar.ForeColor = System.Drawing.SystemColors.ActiveBorder;
            this.butAceptar.Location = new System.Drawing.Point(118, 408);
            this.butAceptar.Name = "butAceptar";
            this.butAceptar.Size = new System.Drawing.Size(123, 41);
            this.butAceptar.TabIndex = 12;
            this.butAceptar.Text = "Aceptar";
            this.butAceptar.UseVisualStyleBackColor = false;
            this.butAceptar.Click += new System.EventHandler(this.butAceptar_Click);
            // 
            // butCancelar
            // 
            this.butCancelar.BackColor = System.Drawing.Color.LightYellow;
            this.butCancelar.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.butCancelar.ForeColor = System.Drawing.SystemColors.ActiveBorder;
            this.butCancelar.Location = new System.Drawing.Point(420, 408);
            this.butCancelar.Name = "butCancelar";
            this.butCancelar.Size = new System.Drawing.Size(123, 41);
            this.butCancelar.TabIndex = 13;
            this.butCancelar.Text = "Cancelar";
            this.butCancelar.UseVisualStyleBackColor = false;
            this.butCancelar.Click += new System.EventHandler(this.butCancelar_Click);
            // 
            // butSalir
            // 
            this.butSalir.BackColor = System.Drawing.Color.LightYellow;
            this.butSalir.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.butSalir.Location = new System.Drawing.Point(270, 479);
            this.butSalir.Name = "butSalir";
            this.butSalir.Size = new System.Drawing.Size(123, 51);
            this.butSalir.TabIndex = 14;
            this.butSalir.Text = "Salir";
            this.butSalir.UseVisualStyleBackColor = false;
            this.butSalir.Click += new System.EventHandler(this.butSalir_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::PELICULAS.Properties.Resources.palooo;
            this.pictureBox1.Location = new System.Drawing.Point(451, 90);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(205, 147);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 15;
            this.pictureBox1.TabStop = false;
            // 
            // frmPeliculas
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Moccasin;
            this.ClientSize = new System.Drawing.Size(685, 558);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.butSalir);
            this.Controls.Add(this.butCancelar);
            this.Controls.Add(this.butAceptar);
            this.Controls.Add(this.butModificacion);
            this.Controls.Add(this.butBaja);
            this.Controls.Add(this.butAlta);
            this.Controls.Add(this.butConsulta);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.txtMinutos);
            this.Controls.Add(this.txtTitulo);
            this.Controls.Add(this.txtCodigo);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "frmPeliculas";
            this.Text = "Form1";
            this.Click += new System.EventHandler(this.frmPeliculas_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtCodigo;
        private System.Windows.Forms.TextBox txtTitulo;
        private System.Windows.Forms.TextBox txtMinutos;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button butConsulta;
        private System.Windows.Forms.Button butAlta;
        private System.Windows.Forms.Button butBaja;
        private System.Windows.Forms.Button butModificacion;
        private System.Windows.Forms.Button butAceptar;
        private System.Windows.Forms.Button butCancelar;
        private System.Windows.Forms.Button butSalir;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}

