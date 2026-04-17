namespace SQL
{
    partial class Ventas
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle16 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle17 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle18 = new System.Windows.Forms.DataGridViewCellStyle();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.BNagregararticulo = new System.Windows.Forms.Button();
            this.BNeiminararticulo = new System.Windows.Forms.Button();
            this.BNmodificararticulo = new System.Windows.Forms.Button();
            this.BNconsultararticulo = new System.Windows.Forms.Button();
            this.TBarticulo = new System.Windows.Forms.TextBox();
            this.TBprecio = new System.Windows.Forms.TextBox();
            this.TBid = new System.Windows.Forms.TextBox();
            this.LBarticulo = new System.Windows.Forms.Label();
            this.LBprecio = new System.Windows.Forms.Label();
            this.LBid = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridViewCellStyle16.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle16.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle16.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle16.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle16.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle16.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle16.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle16;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle17.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle17.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle17.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle17.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle17.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle17.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle17.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridView1.DefaultCellStyle = dataGridViewCellStyle17;
            this.dataGridView1.Location = new System.Drawing.Point(29, 36);
            this.dataGridView1.Name = "dataGridView1";
            dataGridViewCellStyle18.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle18.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle18.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle18.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle18.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle18.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle18.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridView1.RowHeadersDefaultCellStyle = dataGridViewCellStyle18;
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(556, 265);
            this.dataGridView1.TabIndex = 0;
            // 
            // BNagregararticulo
            // 
            this.BNagregararticulo.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BNagregararticulo.Location = new System.Drawing.Point(684, 65);
            this.BNagregararticulo.Name = "BNagregararticulo";
            this.BNagregararticulo.Size = new System.Drawing.Size(158, 46);
            this.BNagregararticulo.TabIndex = 1;
            this.BNagregararticulo.Text = "Agregar Articulo";
            this.BNagregararticulo.UseVisualStyleBackColor = true;
            this.BNagregararticulo.Click += new System.EventHandler(this.BNagregararticulo_Click);
            // 
            // BNeiminararticulo
            // 
            this.BNeiminararticulo.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BNeiminararticulo.Location = new System.Drawing.Point(684, 117);
            this.BNeiminararticulo.Name = "BNeiminararticulo";
            this.BNeiminararticulo.Size = new System.Drawing.Size(158, 46);
            this.BNeiminararticulo.TabIndex = 2;
            this.BNeiminararticulo.Text = "Eliminar articulo";
            this.BNeiminararticulo.UseVisualStyleBackColor = true;
            this.BNeiminararticulo.Click += new System.EventHandler(this.BNeiminararticulo_Click);
            // 
            // BNmodificararticulo
            // 
            this.BNmodificararticulo.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BNmodificararticulo.Location = new System.Drawing.Point(684, 169);
            this.BNmodificararticulo.Name = "BNmodificararticulo";
            this.BNmodificararticulo.Size = new System.Drawing.Size(158, 42);
            this.BNmodificararticulo.TabIndex = 3;
            this.BNmodificararticulo.Text = "Modificar articulo";
            this.BNmodificararticulo.UseVisualStyleBackColor = true;
            this.BNmodificararticulo.Click += new System.EventHandler(this.BNmodificararticulo_Click);
            // 
            // BNconsultararticulo
            // 
            this.BNconsultararticulo.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BNconsultararticulo.Location = new System.Drawing.Point(684, 217);
            this.BNconsultararticulo.Name = "BNconsultararticulo";
            this.BNconsultararticulo.Size = new System.Drawing.Size(158, 49);
            this.BNconsultararticulo.TabIndex = 4;
            this.BNconsultararticulo.Text = "Consultar articulo";
            this.BNconsultararticulo.UseVisualStyleBackColor = true;
            this.BNconsultararticulo.Click += new System.EventHandler(this.BNconsultararticulo_Click);
            // 
            // TBarticulo
            // 
            this.TBarticulo.Location = new System.Drawing.Point(29, 346);
            this.TBarticulo.Name = "TBarticulo";
            this.TBarticulo.Size = new System.Drawing.Size(151, 22);
            this.TBarticulo.TabIndex = 5;
            this.TBarticulo.TextChanged += new System.EventHandler(this.TBarticulo_TextChanged);
            // 
            // TBprecio
            // 
            this.TBprecio.Location = new System.Drawing.Point(29, 424);
            this.TBprecio.Name = "TBprecio";
            this.TBprecio.Size = new System.Drawing.Size(151, 22);
            this.TBprecio.TabIndex = 6;
            this.TBprecio.TextChanged += new System.EventHandler(this.TBprecio_TextChanged);
            // 
            // TBid
            // 
            this.TBid.Location = new System.Drawing.Point(302, 346);
            this.TBid.Name = "TBid";
            this.TBid.Size = new System.Drawing.Size(151, 22);
            this.TBid.TabIndex = 7;
            this.TBid.TextChanged += new System.EventHandler(this.TBid_TextChanged);
            // 
            // LBarticulo
            // 
            this.LBarticulo.AutoSize = true;
            this.LBarticulo.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LBarticulo.Location = new System.Drawing.Point(25, 323);
            this.LBarticulo.Name = "LBarticulo";
            this.LBarticulo.Size = new System.Drawing.Size(66, 20);
            this.LBarticulo.TabIndex = 8;
            this.LBarticulo.Text = "Articulo";
            // 
            // LBprecio
            // 
            this.LBprecio.AutoSize = true;
            this.LBprecio.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LBprecio.Location = new System.Drawing.Point(25, 401);
            this.LBprecio.Name = "LBprecio";
            this.LBprecio.Size = new System.Drawing.Size(57, 20);
            this.LBprecio.TabIndex = 9;
            this.LBprecio.Text = "Precio";
            // 
            // LBid
            // 
            this.LBid.AutoSize = true;
            this.LBid.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LBid.Location = new System.Drawing.Point(298, 323);
            this.LBid.Name = "LBid";
            this.LBid.Size = new System.Drawing.Size(26, 20);
            this.LBid.TabIndex = 10;
            this.LBid.Text = "ID";
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.Location = new System.Drawing.Point(684, 309);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(148, 46);
            this.button1.TabIndex = 11;
            this.button1.Text = "Login";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button2
            // 
            this.button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2.Location = new System.Drawing.Point(684, 361);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(148, 46);
            this.button2.TabIndex = 12;
            this.button2.Text = "Añadir Producto ";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // Ventas
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(923, 481);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.LBid);
            this.Controls.Add(this.LBprecio);
            this.Controls.Add(this.LBarticulo);
            this.Controls.Add(this.TBid);
            this.Controls.Add(this.TBprecio);
            this.Controls.Add(this.TBarticulo);
            this.Controls.Add(this.BNconsultararticulo);
            this.Controls.Add(this.BNmodificararticulo);
            this.Controls.Add(this.BNeiminararticulo);
            this.Controls.Add(this.BNagregararticulo);
            this.Controls.Add(this.dataGridView1);
            this.Name = "Ventas";
            this.Text = "Ventas";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button BNagregararticulo;
        private System.Windows.Forms.Button BNeiminararticulo;
        private System.Windows.Forms.Button BNmodificararticulo;
        private System.Windows.Forms.Button BNconsultararticulo;
        private System.Windows.Forms.TextBox TBarticulo;
        private System.Windows.Forms.TextBox TBprecio;
        private System.Windows.Forms.TextBox TBid;
        private System.Windows.Forms.Label LBarticulo;
        private System.Windows.Forms.Label LBprecio;
        private System.Windows.Forms.Label LBid;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
    }
}

