namespace act2
{
    partial class Form1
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
            this.components = new System.ComponentModel.Container();
            this.dosB = new System.Windows.Forms.BindingSource(this.components);
            this.unoD = new System.Windows.Forms.DataGridView();
            this.modificar = new System.Windows.Forms.Button();
            this.eliminar = new System.Windows.Forms.Button();
            this.agregar = new System.Windows.Forms.Button();
            this.nuevoRegistro = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dosB)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.unoD)).BeginInit();
            this.SuspendLayout();
            // 
            // unoD
            // 
            this.unoD.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.unoD.Location = new System.Drawing.Point(12, 222);
            this.unoD.Name = "unoD";
            this.unoD.Size = new System.Drawing.Size(763, 25);
            this.unoD.TabIndex = 0;
            // 
            // modificar
            // 
            this.modificar.Location = new System.Drawing.Point(12, 185);
            this.modificar.Name = "modificar";
            this.modificar.Size = new System.Drawing.Size(82, 32);
            this.modificar.TabIndex = 1;
            this.modificar.Text = "modificar";
            this.modificar.UseVisualStyleBackColor = true;
            this.modificar.Click += new System.EventHandler(this.modificar_Click);
            // 
            // eliminar
            // 
            this.eliminar.Location = new System.Drawing.Point(110, 185);
            this.eliminar.Name = "eliminar";
            this.eliminar.Size = new System.Drawing.Size(86, 31);
            this.eliminar.TabIndex = 2;
            this.eliminar.Text = "eliminar";
            this.eliminar.UseVisualStyleBackColor = true;
            this.eliminar.Click += new System.EventHandler(this.eliminar_Click);
            // 
            // agregar
            // 
            this.agregar.Location = new System.Drawing.Point(211, 185);
            this.agregar.Name = "agregar";
            this.agregar.Size = new System.Drawing.Size(81, 32);
            this.agregar.TabIndex = 3;
            this.agregar.Text = "agregar";
            this.agregar.UseVisualStyleBackColor = true;
            this.agregar.Click += new System.EventHandler(this.agregar_Click);
            // 
            // nuevoRegistro
            // 
            this.nuevoRegistro.Location = new System.Drawing.Point(298, 186);
            this.nuevoRegistro.Name = "nuevoRegistro";
            this.nuevoRegistro.Size = new System.Drawing.Size(103, 30);
            this.nuevoRegistro.TabIndex = 4;
            this.nuevoRegistro.Text = "Nuevo Registro";
            this.nuevoRegistro.UseVisualStyleBackColor = true;
            this.nuevoRegistro.Click += new System.EventHandler(this.nuevoRegistro_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.nuevoRegistro);
            this.Controls.Add(this.agregar);
            this.Controls.Add(this.eliminar);
            this.Controls.Add(this.modificar);
            this.Controls.Add(this.unoD);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.dosB)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.unoD)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.BindingSource dosB;
        private System.Windows.Forms.DataGridView unoD;
        private System.Windows.Forms.Button modificar;
        private System.Windows.Forms.Button eliminar;
        private System.Windows.Forms.Button agregar;
        private System.Windows.Forms.Button nuevoRegistro;
    }
}

