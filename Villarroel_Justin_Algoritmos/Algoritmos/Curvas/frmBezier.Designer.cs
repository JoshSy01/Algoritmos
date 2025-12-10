namespace Algoritmos.Curvas
{
    partial class frmBezier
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
            this.gbPic = new System.Windows.Forms.GroupBox();
            this.picCirculo = new System.Windows.Forms.PictureBox();
            this.numPasos = new System.Windows.Forms.NumericUpDown();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.lbPasos = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.numericPuntos = new System.Windows.Forms.NumericUpDown();
            this.gbPic.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picCirculo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPasos)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericPuntos)).BeginInit();
            this.SuspendLayout();
            // 
            // gbPic
            // 
            this.gbPic.Controls.Add(this.picCirculo);
            this.gbPic.Location = new System.Drawing.Point(379, 12);
            this.gbPic.Name = "gbPic";
            this.gbPic.Size = new System.Drawing.Size(740, 594);
            this.gbPic.TabIndex = 23;
            this.gbPic.TabStop = false;
            this.gbPic.Text = "Grafico";
            // 
            // picCirculo
            // 
            this.picCirculo.Location = new System.Drawing.Point(18, 21);
            this.picCirculo.Name = "picCirculo";
            this.picCirculo.Size = new System.Drawing.Size(695, 543);
            this.picCirculo.TabIndex = 0;
            this.picCirculo.TabStop = false;
            this.picCirculo.MouseDown += new System.Windows.Forms.MouseEventHandler(this.picCirculo_MouseDown);
            // 
            // numPasos
            // 
            this.numPasos.Location = new System.Drawing.Point(172, 148);
            this.numPasos.Name = "numPasos";
            this.numPasos.Size = new System.Drawing.Size(120, 22);
            this.numPasos.TabIndex = 24;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(96, 211);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 25;
            this.button1.Text = "Graficar";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(96, 259);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(75, 23);
            this.button2.TabIndex = 26;
            this.button2.Text = "Resetear";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // lbPasos
            // 
            this.lbPasos.AutoSize = true;
            this.lbPasos.Location = new System.Drawing.Point(46, 150);
            this.lbPasos.Name = "lbPasos";
            this.lbPasos.Size = new System.Drawing.Size(49, 16);
            this.lbPasos.TabIndex = 27;
            this.lbPasos.Text = "Pasos:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(46, 185);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(120, 16);
            this.label1.TabIndex = 29;
            this.label1.Text = "Número de puntos:";
            // 
            // numericPuntos
            // 
            this.numericPuntos.Location = new System.Drawing.Point(172, 183);
            this.numericPuntos.Name = "numericPuntos";
            this.numericPuntos.Size = new System.Drawing.Size(120, 22);
            this.numericPuntos.TabIndex = 28;
            // 
            // frmBezier
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1226, 619);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.numericPuntos);
            this.Controls.Add(this.lbPasos);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.numPasos);
            this.Controls.Add(this.gbPic);
            this.Name = "frmBezier";
            this.Text = "frmBezier";
            this.gbPic.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picCirculo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPasos)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericPuntos)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox gbPic;
        private System.Windows.Forms.PictureBox picCirculo;
        private System.Windows.Forms.NumericUpDown numPasos;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Label lbPasos;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.NumericUpDown numericPuntos;
    }
}