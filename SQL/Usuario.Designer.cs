namespace SQL
{
    partial class Usuario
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
            this.TB = new System.Windows.Forms.TextBox();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.LBusuario = new System.Windows.Forms.Label();
            this.LBcontraseña = new System.Windows.Forms.Label();
            this.BNiniciarSesion = new System.Windows.Forms.Button();
            this.BNcrearCuenta = new System.Windows.Forms.Button();
            this.BNvolver = new System.Windows.Forms.Button();
            this.BNeliminar = new System.Windows.Forms.Button();
            this.BNmodificar = new System.Windows.Forms.Button();
            this.BNconsultarcuentas = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // TB
            // 
            this.TB.Location = new System.Drawing.Point(258, 120);
            this.TB.Name = "TB";
            this.TB.Size = new System.Drawing.Size(228, 22);
            this.TB.TabIndex = 0;
            // 
            // textBox2
            // 
            this.textBox2.Location = new System.Drawing.Point(258, 196);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(228, 22);
            this.textBox2.TabIndex = 1;
            // 
            // LBusuario
            // 
            this.LBusuario.AutoSize = true;
            this.LBusuario.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LBusuario.Location = new System.Drawing.Point(338, 85);
            this.LBusuario.Name = "LBusuario";
            this.LBusuario.Size = new System.Drawing.Size(67, 20);
            this.LBusuario.TabIndex = 2;
            this.LBusuario.Text = "Usuario";
            this.LBusuario.Click += new System.EventHandler(this.label1_Click);
            // 
            // LBcontraseña
            // 
            this.LBcontraseña.AutoSize = true;
            this.LBcontraseña.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LBcontraseña.Location = new System.Drawing.Point(326, 173);
            this.LBcontraseña.Name = "LBcontraseña";
            this.LBcontraseña.Size = new System.Drawing.Size(95, 20);
            this.LBcontraseña.TabIndex = 3;
            this.LBcontraseña.Text = "Contraseña";
            // 
            // BNiniciarSesion
            // 
            this.BNiniciarSesion.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BNiniciarSesion.Location = new System.Drawing.Point(308, 338);
            this.BNiniciarSesion.Name = "BNiniciarSesion";
            this.BNiniciarSesion.Size = new System.Drawing.Size(122, 37);
            this.BNiniciarSesion.TabIndex = 4;
            this.BNiniciarSesion.Text = "Iniciar sesion";
            this.BNiniciarSesion.UseVisualStyleBackColor = true;
            this.BNiniciarSesion.Click += new System.EventHandler(this.BNiniciarSesion_Click);
            // 
            // BNcrearCuenta
            // 
            this.BNcrearCuenta.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BNcrearCuenta.Location = new System.Drawing.Point(216, 257);
            this.BNcrearCuenta.Name = "BNcrearCuenta";
            this.BNcrearCuenta.Size = new System.Drawing.Size(122, 37);
            this.BNcrearCuenta.TabIndex = 5;
            this.BNcrearCuenta.Text = "Crear cuenta";
            this.BNcrearCuenta.UseVisualStyleBackColor = true;
            // 
            // BNvolver
            // 
            this.BNvolver.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BNvolver.Location = new System.Drawing.Point(12, 401);
            this.BNvolver.Name = "BNvolver";
            this.BNvolver.Size = new System.Drawing.Size(104, 37);
            this.BNvolver.TabIndex = 6;
            this.BNvolver.Text = "Volver";
            this.BNvolver.UseVisualStyleBackColor = true;
            this.BNvolver.Click += new System.EventHandler(this.BNvolver_Click);
            // 
            // BNeliminar
            // 
            this.BNeliminar.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BNeliminar.Location = new System.Drawing.Point(38, 256);
            this.BNeliminar.Name = "BNeliminar";
            this.BNeliminar.Size = new System.Drawing.Size(145, 38);
            this.BNeliminar.TabIndex = 7;
            this.BNeliminar.Text = "Eliminar cuenta";
            this.BNeliminar.UseVisualStyleBackColor = true;
            // 
            // BNmodificar
            // 
            this.BNmodificar.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BNmodificar.Location = new System.Drawing.Point(625, 257);
            this.BNmodificar.Name = "BNmodificar";
            this.BNmodificar.Size = new System.Drawing.Size(122, 37);
            this.BNmodificar.TabIndex = 8;
            this.BNmodificar.Text = "Modificar cuenta";
            this.BNmodificar.UseVisualStyleBackColor = true;
            // 
            // BNconsultarcuentas
            // 
            this.BNconsultarcuentas.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BNconsultarcuentas.Location = new System.Drawing.Point(396, 251);
            this.BNconsultarcuentas.Name = "BNconsultarcuentas";
            this.BNconsultarcuentas.Size = new System.Drawing.Size(167, 43);
            this.BNconsultarcuentas.TabIndex = 9;
            this.BNconsultarcuentas.Text = "Consultar cuentas";
            this.BNconsultarcuentas.UseVisualStyleBackColor = true;
            // 
            // Usuario
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.BNconsultarcuentas);
            this.Controls.Add(this.BNmodificar);
            this.Controls.Add(this.BNeliminar);
            this.Controls.Add(this.BNvolver);
            this.Controls.Add(this.BNcrearCuenta);
            this.Controls.Add(this.BNiniciarSesion);
            this.Controls.Add(this.LBcontraseña);
            this.Controls.Add(this.LBusuario);
            this.Controls.Add(this.textBox2);
            this.Controls.Add(this.TB);
            this.Name = "Usuario";
            this.Text = "Usuario";
            this.Load += new System.EventHandler(this.Usuario_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox TB;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.Label LBusuario;
        private System.Windows.Forms.Label LBcontraseña;
        private System.Windows.Forms.Button BNiniciarSesion;
        private System.Windows.Forms.Button BNcrearCuenta;
        private System.Windows.Forms.Button BNvolver;
        private System.Windows.Forms.Button BNeliminar;
        private System.Windows.Forms.Button BNmodificar;
        private System.Windows.Forms.Button BNconsultarcuentas;
    }
}