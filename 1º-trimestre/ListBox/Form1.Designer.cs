namespace ListBox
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
            this.buttonCopiar1 = new System.Windows.Forms.Button();
            this.buttonCopiar2 = new System.Windows.Forms.Button();
            this.buttonMover2 = new System.Windows.Forms.Button();
            this.buttonMover1 = new System.Windows.Forms.Button();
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
            this.listBox1.Location = new System.Drawing.Point(83, 61);
            this.listBox1.Name = "listBox1";
            this.listBox1.Size = new System.Drawing.Size(187, 290);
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
            this.listBox2.Location = new System.Drawing.Point(507, 61);
            this.listBox2.Name = "listBox2";
            this.listBox2.Size = new System.Drawing.Size(187, 290);
            this.listBox2.TabIndex = 1;
            // 
            // buttonCopiar1
            // 
            this.buttonCopiar1.Location = new System.Drawing.Point(344, 103);
            this.buttonCopiar1.Name = "buttonCopiar1";
            this.buttonCopiar1.Size = new System.Drawing.Size(75, 23);
            this.buttonCopiar1.TabIndex = 2;
            this.buttonCopiar1.Text = "Copiar -->";
            this.buttonCopiar1.UseVisualStyleBackColor = true;
            this.buttonCopiar1.Click += new System.EventHandler(this.buttonCopiar1_Click);
            // 
            // buttonCopiar2
            // 
            this.buttonCopiar2.Location = new System.Drawing.Point(344, 132);
            this.buttonCopiar2.Name = "buttonCopiar2";
            this.buttonCopiar2.Size = new System.Drawing.Size(75, 23);
            this.buttonCopiar2.TabIndex = 3;
            this.buttonCopiar2.Text = "<-- Copiar";
            this.buttonCopiar2.UseVisualStyleBackColor = true;
            this.buttonCopiar2.Click += new System.EventHandler(this.buttonCopiar2_Click);
            // 
            // buttonMover2
            // 
            this.buttonMover2.Location = new System.Drawing.Point(344, 233);
            this.buttonMover2.Name = "buttonMover2";
            this.buttonMover2.Size = new System.Drawing.Size(75, 23);
            this.buttonMover2.TabIndex = 5;
            this.buttonMover2.Text = "<-- Mover";
            this.buttonMover2.UseVisualStyleBackColor = true;
            this.buttonMover2.Click += new System.EventHandler(this.buttonMover2_Click);
            // 
            // buttonMover1
            // 
            this.buttonMover1.Location = new System.Drawing.Point(344, 204);
            this.buttonMover1.Name = "buttonMover1";
            this.buttonMover1.Size = new System.Drawing.Size(75, 23);
            this.buttonMover1.TabIndex = 4;
            this.buttonMover1.Text = "Mover -->";
            this.buttonMover1.UseVisualStyleBackColor = true;
            this.buttonMover1.Click += new System.EventHandler(this.buttonMover1_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.buttonMover2);
            this.Controls.Add(this.buttonMover1);
            this.Controls.Add(this.buttonCopiar2);
            this.Controls.Add(this.buttonCopiar1);
            this.Controls.Add(this.listBox2);
            this.Controls.Add(this.listBox1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ListBox listBox1;
        private System.Windows.Forms.ListBox listBox2;
        private System.Windows.Forms.Button buttonCopiar1;
        private System.Windows.Forms.Button buttonCopiar2;
        private System.Windows.Forms.Button buttonMover2;
        private System.Windows.Forms.Button buttonMover1;
    }
}

