namespace ListBox_SeleccionMultiple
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
            this.listBox1 = new System.Windows.Forms.ListBox();
            this.listBox2 = new System.Windows.Forms.ListBox();
            this.Copiar1 = new System.Windows.Forms.Button();
            this.Mover1 = new System.Windows.Forms.Button();
            this.Copiar2 = new System.Windows.Forms.Button();
            this.Mover2 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // listBox1
            // 
            this.listBox1.FormattingEnabled = true;
            this.listBox1.Items.AddRange(new object[] {
            "Uno",
            "Dos",
            "Tres",
            "Cuatro",
            "Cinco",
            "Seis",
            "Siete",
            "Ocho",
            "Nueve",
            "Diez"});
            this.listBox1.Location = new System.Drawing.Point(46, 18);
            this.listBox1.Name = "listBox1";
            this.listBox1.SelectionMode = System.Windows.Forms.SelectionMode.MultiSimple;
            this.listBox1.Size = new System.Drawing.Size(193, 303);
            this.listBox1.TabIndex = 0;
            // 
            // listBox2
            // 
            this.listBox2.FormattingEnabled = true;
            this.listBox2.Items.AddRange(new object[] {
            "1",
            "2",
            "3",
            "4",
            "5",
            "6",
            "7",
            "8",
            "9",
            "10"});
            this.listBox2.Location = new System.Drawing.Point(527, 18);
            this.listBox2.Name = "listBox2";
            this.listBox2.SelectionMode = System.Windows.Forms.SelectionMode.MultiSimple;
            this.listBox2.Size = new System.Drawing.Size(193, 303);
            this.listBox2.TabIndex = 1;
            // 
            // Copiar1
            // 
            this.Copiar1.Location = new System.Drawing.Point(344, 94);
            this.Copiar1.Name = "Copiar1";
            this.Copiar1.Size = new System.Drawing.Size(75, 23);
            this.Copiar1.TabIndex = 2;
            this.Copiar1.Text = "Copiar -->";
            this.Copiar1.UseVisualStyleBackColor = true;
            this.Copiar1.Click += new System.EventHandler(this.Copiar1_Click);
            // 
            // Mover1
            // 
            this.Mover1.Location = new System.Drawing.Point(344, 172);
            this.Mover1.Name = "Mover1";
            this.Mover1.Size = new System.Drawing.Size(75, 23);
            this.Mover1.TabIndex = 3;
            this.Mover1.Text = "Mover -->";
            this.Mover1.UseVisualStyleBackColor = true;
            this.Mover1.Click += new System.EventHandler(this.Mover1_Click);
            // 
            // Copiar2
            // 
            this.Copiar2.Location = new System.Drawing.Point(344, 123);
            this.Copiar2.Name = "Copiar2";
            this.Copiar2.Size = new System.Drawing.Size(75, 23);
            this.Copiar2.TabIndex = 4;
            this.Copiar2.Text = "<-- Copiar";
            this.Copiar2.UseVisualStyleBackColor = true;
            this.Copiar2.Click += new System.EventHandler(this.Copiar2_Click);
            // 
            // Mover2
            // 
            this.Mover2.Location = new System.Drawing.Point(344, 201);
            this.Mover2.Name = "Mover2";
            this.Mover2.Size = new System.Drawing.Size(75, 23);
            this.Mover2.TabIndex = 5;
            this.Mover2.Text = "<-- Mover";
            this.Mover2.UseVisualStyleBackColor = true;
            this.Mover2.Click += new System.EventHandler(this.Mover2_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.Mover2);
            this.Controls.Add(this.Copiar2);
            this.Controls.Add(this.Mover1);
            this.Controls.Add(this.Copiar1);
            this.Controls.Add(this.listBox2);
            this.Controls.Add(this.listBox1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ListBox listBox1;
        private System.Windows.Forms.ListBox listBox2;
        private System.Windows.Forms.Button Copiar1;
        private System.Windows.Forms.Button Mover1;
        private System.Windows.Forms.Button Copiar2;
        private System.Windows.Forms.Button Mover2;
    }
}

