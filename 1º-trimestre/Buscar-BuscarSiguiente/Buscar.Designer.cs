namespace Buscar_BuscarSiguiente
{
    partial class Buscar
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Buscar));
            this.TextBoxTextoBuscar = new System.Windows.Forms.TextBox();
            this.buttonBuscar = new System.Windows.Forms.Button();
            this.buttonBuscarSiguiente = new System.Windows.Forms.Button();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // TextBoxTextoBuscar
            // 
            this.TextBoxTextoBuscar.Location = new System.Drawing.Point(13, 13);
            this.TextBoxTextoBuscar.Name = "TextBoxTextoBuscar";
            this.TextBoxTextoBuscar.Size = new System.Drawing.Size(100, 20);
            this.TextBoxTextoBuscar.TabIndex = 0;
            // 
            // buttonBuscar
            // 
            this.buttonBuscar.Location = new System.Drawing.Point(129, 11);
            this.buttonBuscar.Name = "buttonBuscar";
            this.buttonBuscar.Size = new System.Drawing.Size(98, 23);
            this.buttonBuscar.TabIndex = 1;
            this.buttonBuscar.Text = "Buscar";
            this.buttonBuscar.UseVisualStyleBackColor = true;
            this.buttonBuscar.Click += new System.EventHandler(this.buttonBuscar_Click);
            // 
            // buttonBuscarSiguiente
            // 
            this.buttonBuscarSiguiente.Enabled = false;
            this.buttonBuscarSiguiente.Location = new System.Drawing.Point(129, 40);
            this.buttonBuscarSiguiente.Name = "buttonBuscarSiguiente";
            this.buttonBuscarSiguiente.Size = new System.Drawing.Size(98, 23);
            this.buttonBuscarSiguiente.TabIndex = 2;
            this.buttonBuscarSiguiente.Text = "Buscar siguiente";
            this.buttonBuscarSiguiente.UseVisualStyleBackColor = true;
            this.buttonBuscarSiguiente.Click += new System.EventHandler(this.buttonBuscarSiguiente_Click);
            // 
            // textBox2
            // 
            this.textBox2.Location = new System.Drawing.Point(9, 85);
            this.textBox2.Multiline = true;
            this.textBox2.Name = "textBox2";
            this.textBox2.ReadOnly = true;
            this.textBox2.Size = new System.Drawing.Size(418, 349);
            this.textBox2.TabIndex = 3;
            this.textBox2.Text = resources.GetString("textBox2.Text");
            // 
            // Buscar
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(437, 450);
            this.Controls.Add(this.textBox2);
            this.Controls.Add(this.buttonBuscarSiguiente);
            this.Controls.Add(this.buttonBuscar);
            this.Controls.Add(this.TextBoxTextoBuscar);
            this.Name = "Buscar";
            this.Text = "Buscar";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox TextBoxTextoBuscar;
        private System.Windows.Forms.Button buttonBuscar;
        private System.Windows.Forms.Button buttonBuscarSiguiente;
        private System.Windows.Forms.TextBox textBox2;
    }
}

