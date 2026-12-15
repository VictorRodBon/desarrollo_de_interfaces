namespace BlocDeNotas
{
    partial class Reemplazar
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
            this.BuscarBtn = new System.Windows.Forms.Button();
            this.BuscarText = new System.Windows.Forms.TextBox();
            this.ReemplazarText = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.RemplazarBtn = new System.Windows.Forms.Button();
            this.ReemplazarTodoBtn = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // BuscarBtn
            // 
            this.BuscarBtn.Location = new System.Drawing.Point(145, 24);
            this.BuscarBtn.Name = "BuscarBtn";
            this.BuscarBtn.Size = new System.Drawing.Size(72, 22);
            this.BuscarBtn.TabIndex = 0;
            this.BuscarBtn.Text = "Buscar";
            this.BuscarBtn.UseVisualStyleBackColor = true;
            this.BuscarBtn.Click += new System.EventHandler(this.BuscarBtn_Click);
            // 
            // BuscarText
            // 
            this.BuscarText.Location = new System.Drawing.Point(12, 24);
            this.BuscarText.Name = "BuscarText";
            this.BuscarText.Size = new System.Drawing.Size(100, 20);
            this.BuscarText.TabIndex = 1;
            // 
            // ReemplazarText
            // 
            this.ReemplazarText.Location = new System.Drawing.Point(12, 69);
            this.ReemplazarText.Name = "ReemplazarText";
            this.ReemplazarText.Size = new System.Drawing.Size(100, 20);
            this.ReemplazarText.TabIndex = 2;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(40, 13);
            this.label1.TabIndex = 3;
            this.label1.Text = "Buscar";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(12, 53);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(63, 13);
            this.label3.TabIndex = 5;
            this.label3.Text = "Reemplazar";
            // 
            // RemplazarBtn
            // 
            this.RemplazarBtn.Location = new System.Drawing.Point(145, 67);
            this.RemplazarBtn.Name = "RemplazarBtn";
            this.RemplazarBtn.Size = new System.Drawing.Size(72, 22);
            this.RemplazarBtn.TabIndex = 6;
            this.RemplazarBtn.Text = "Reemplazar";
            this.RemplazarBtn.UseVisualStyleBackColor = true;
            this.RemplazarBtn.Click += new System.EventHandler(this.RemplazarBtn_Click);
            // 
            // ReemplazarTodoBtn
            // 
            this.ReemplazarTodoBtn.Location = new System.Drawing.Point(223, 67);
            this.ReemplazarTodoBtn.Name = "ReemplazarTodoBtn";
            this.ReemplazarTodoBtn.Size = new System.Drawing.Size(95, 22);
            this.ReemplazarTodoBtn.TabIndex = 7;
            this.ReemplazarTodoBtn.Text = "Reemplazar todo";
            this.ReemplazarTodoBtn.UseVisualStyleBackColor = true;
            // 
            // Reemplazar
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(330, 101);
            this.Controls.Add(this.ReemplazarTodoBtn);
            this.Controls.Add(this.RemplazarBtn);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.ReemplazarText);
            this.Controls.Add(this.BuscarText);
            this.Controls.Add(this.BuscarBtn);
            this.Name = "Reemplazar";
            this.Text = "Reemplazar";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button BuscarBtn;
        private System.Windows.Forms.TextBox BuscarText;
        private System.Windows.Forms.TextBox ReemplazarText;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button RemplazarBtn;
        private System.Windows.Forms.Button ReemplazarTodoBtn;
    }
}