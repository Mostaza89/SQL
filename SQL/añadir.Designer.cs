namespace SQL
{
    partial class añadir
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
            this.TBnombre = new System.Windows.Forms.TextBox();
            this.TBprecio = new System.Windows.Forms.TextBox();
            this.TBcantidad = new System.Windows.Forms.TextBox();
            this.TBid = new System.Windows.Forms.TextBox();
            this.LBcomprar = new System.Windows.Forms.Label();
            this.LBprecio = new System.Windows.Forms.Label();
            this.LBcantidad = new System.Windows.Forms.Label();
            this.LBid = new System.Windows.Forms.Label();
            this.BNañadir = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // TBnombre
            // 
            this.TBnombre.Location = new System.Drawing.Point(26, 30);
            this.TBnombre.Name = "TBnombre";
            this.TBnombre.Size = new System.Drawing.Size(147, 22);
            this.TBnombre.TabIndex = 0;
            // 
            // TBprecio
            // 
            this.TBprecio.Location = new System.Drawing.Point(26, 82);
            this.TBprecio.Name = "TBprecio";
            this.TBprecio.Size = new System.Drawing.Size(147, 22);
            this.TBprecio.TabIndex = 1;
            // 
            // TBcantidad
            // 
            this.TBcantidad.Location = new System.Drawing.Point(26, 142);
            this.TBcantidad.Name = "TBcantidad";
            this.TBcantidad.Size = new System.Drawing.Size(147, 22);
            this.TBcantidad.TabIndex = 2;
            // 
            // TBid
            // 
            this.TBid.Location = new System.Drawing.Point(26, 204);
            this.TBid.Name = "TBid";
            this.TBid.Size = new System.Drawing.Size(147, 22);
            this.TBid.TabIndex = 3;
            // 
            // LBcomprar
            // 
            this.LBcomprar.AutoSize = true;
            this.LBcomprar.Location = new System.Drawing.Point(23, 9);
            this.LBcomprar.Name = "LBcomprar";
            this.LBcomprar.Size = new System.Drawing.Size(56, 16);
            this.LBcomprar.TabIndex = 5;
            this.LBcomprar.Text = "Nombre";
            // 
            // LBprecio
            // 
            this.LBprecio.AutoSize = true;
            this.LBprecio.Location = new System.Drawing.Point(23, 63);
            this.LBprecio.Name = "LBprecio";
            this.LBprecio.Size = new System.Drawing.Size(46, 16);
            this.LBprecio.TabIndex = 6;
            this.LBprecio.Text = "Precio";
            // 
            // LBcantidad
            // 
            this.LBcantidad.AutoSize = true;
            this.LBcantidad.Location = new System.Drawing.Point(23, 123);
            this.LBcantidad.Name = "LBcantidad";
            this.LBcantidad.Size = new System.Drawing.Size(61, 16);
            this.LBcantidad.TabIndex = 7;
            this.LBcantidad.Text = "Cantidad";
            // 
            // LBid
            // 
            this.LBid.AutoSize = true;
            this.LBid.Location = new System.Drawing.Point(23, 185);
            this.LBid.Name = "LBid";
            this.LBid.Size = new System.Drawing.Size(20, 16);
            this.LBid.TabIndex = 8;
            this.LBid.Text = "ID";
            // 
            // BNañadir
            // 
            this.BNañadir.Location = new System.Drawing.Point(36, 253);
            this.BNañadir.Name = "BNañadir";
            this.BNañadir.Size = new System.Drawing.Size(103, 24);
            this.BNañadir.TabIndex = 9;
            this.BNañadir.Text = "Añadir articulo";
            this.BNañadir.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(36, 315);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(103, 24);
            this.button1.TabIndex = 10;
            this.button1.Text = "Volver";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // añadir
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.BNañadir);
            this.Controls.Add(this.LBid);
            this.Controls.Add(this.LBcantidad);
            this.Controls.Add(this.LBprecio);
            this.Controls.Add(this.LBcomprar);
            this.Controls.Add(this.TBid);
            this.Controls.Add(this.TBcantidad);
            this.Controls.Add(this.TBprecio);
            this.Controls.Add(this.TBnombre);
            this.Name = "añadir";
            this.Text = "añadir";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox TBnombre;
        private System.Windows.Forms.TextBox TBprecio;
        private System.Windows.Forms.TextBox TBcantidad;
        private System.Windows.Forms.TextBox TBid;
        private System.Windows.Forms.Label LBcomprar;
        private System.Windows.Forms.Label LBprecio;
        private System.Windows.Forms.Label LBcantidad;
        private System.Windows.Forms.Label LBid;
        private System.Windows.Forms.Button BNañadir;
        private System.Windows.Forms.Button button1;
    }
}