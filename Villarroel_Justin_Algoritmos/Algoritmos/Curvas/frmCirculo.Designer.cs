namespace Algoritmos
{
    partial class frmCirculo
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
            this.txtRadio = new System.Windows.Forms.TextBox();
            this.txtYi = new System.Windows.Forms.TextBox();
            this.gbIngreso = new System.Windows.Forms.GroupBox();
            this.txtXi = new System.Windows.Forms.TextBox();
            this.btnSalir = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.btnGraficar = new System.Windows.Forms.Button();
            this.lbInicio = new System.Windows.Forms.Label();
            this.lbX1 = new System.Windows.Forms.Label();
            this.lbRadio = new System.Windows.Forms.Label();
            this.lbY1 = new System.Windows.Forms.Label();
            this.gbPic.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picCirculo)).BeginInit();
            this.gbIngreso.SuspendLayout();
            this.SuspendLayout();
            // 
            // gbPic
            // 
            this.gbPic.Controls.Add(this.picCirculo);
            this.gbPic.Location = new System.Drawing.Point(405, 6);
            this.gbPic.Name = "gbPic";
            this.gbPic.Size = new System.Drawing.Size(740, 594);
            this.gbPic.TabIndex = 22;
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
            // 
            // txtRadio
            // 
            this.txtRadio.Location = new System.Drawing.Point(125, 139);
            this.txtRadio.Name = "txtRadio";
            this.txtRadio.Size = new System.Drawing.Size(100, 22);
            this.txtRadio.TabIndex = 21;
            // 
            // txtYi
            // 
            this.txtYi.Location = new System.Drawing.Point(292, 255);
            this.txtYi.Name = "txtYi";
            this.txtYi.Size = new System.Drawing.Size(100, 22);
            this.txtYi.TabIndex = 20;
            // 
            // gbIngreso
            // 
            this.gbIngreso.Controls.Add(this.txtXi);
            this.gbIngreso.Controls.Add(this.txtRadio);
            this.gbIngreso.Controls.Add(this.btnSalir);
            this.gbIngreso.Controls.Add(this.btnReset);
            this.gbIngreso.Controls.Add(this.btnGraficar);
            this.gbIngreso.Controls.Add(this.lbInicio);
            this.gbIngreso.Controls.Add(this.lbX1);
            this.gbIngreso.Controls.Add(this.lbRadio);
            this.gbIngreso.Controls.Add(this.lbY1);
            this.gbIngreso.Location = new System.Drawing.Point(12, 177);
            this.gbIngreso.Name = "gbIngreso";
            this.gbIngreso.Size = new System.Drawing.Size(405, 230);
            this.gbIngreso.TabIndex = 23;
            this.gbIngreso.TabStop = false;
            this.gbIngreso.Text = "Ingreso de Datos";
            // 
            // txtXi
            // 
            this.txtXi.Location = new System.Drawing.Point(73, 78);
            this.txtXi.Name = "txtXi";
            this.txtXi.Size = new System.Drawing.Size(100, 22);
            this.txtXi.TabIndex = 24;
            // 
            // btnSalir
            // 
            this.btnSalir.Location = new System.Drawing.Point(258, 184);
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.Size = new System.Drawing.Size(75, 23);
            this.btnSalir.TabIndex = 7;
            this.btnSalir.Text = "Salir";
            this.btnSalir.UseVisualStyleBackColor = true;
            // 
            // btnReset
            // 
            this.btnReset.Location = new System.Drawing.Point(145, 184);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(75, 23);
            this.btnReset.TabIndex = 6;
            this.btnReset.Text = "Resetear";
            this.btnReset.UseVisualStyleBackColor = true;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // btnGraficar
            // 
            this.btnGraficar.Location = new System.Drawing.Point(37, 184);
            this.btnGraficar.Name = "btnGraficar";
            this.btnGraficar.Size = new System.Drawing.Size(75, 23);
            this.btnGraficar.TabIndex = 0;
            this.btnGraficar.Text = "Graficar";
            this.btnGraficar.UseVisualStyleBackColor = true;
            this.btnGraficar.Click += new System.EventHandler(this.btnGraficar_Click);
            // 
            // lbInicio
            // 
            this.lbInicio.AutoSize = true;
            this.lbInicio.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbInicio.Location = new System.Drawing.Point(97, 40);
            this.lbInicio.Name = "lbInicio";
            this.lbInicio.Size = new System.Drawing.Size(91, 29);
            this.lbInicio.TabIndex = 8;
            this.lbInicio.Text = "Centro";
            // 
            // lbX1
            // 
            this.lbX1.AutoSize = true;
            this.lbX1.Location = new System.Drawing.Point(49, 81);
            this.lbX1.Name = "lbX1";
            this.lbX1.Size = new System.Drawing.Size(18, 16);
            this.lbX1.TabIndex = 0;
            this.lbX1.Text = "Xi";
            // 
            // lbRadio
            // 
            this.lbRadio.AutoSize = true;
            this.lbRadio.Location = new System.Drawing.Point(75, 142);
            this.lbRadio.Name = "lbRadio";
            this.lbRadio.Size = new System.Drawing.Size(44, 16);
            this.lbRadio.TabIndex = 5;
            this.lbRadio.Text = "Radio";
            // 
            // lbY1
            // 
            this.lbY1.AutoSize = true;
            this.lbY1.Location = new System.Drawing.Point(255, 81);
            this.lbY1.Name = "lbY1";
            this.lbY1.Size = new System.Drawing.Size(19, 16);
            this.lbY1.TabIndex = 1;
            this.lbY1.Text = "Yi";
            // 
            // frmCirculo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1139, 607);
            this.Controls.Add(this.gbPic);
            this.Controls.Add(this.txtYi);
            this.Controls.Add(this.gbIngreso);
            this.Name = "frmCirculo";
            this.Text = "frmCirculo";
            this.gbPic.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picCirculo)).EndInit();
            this.gbIngreso.ResumeLayout(false);
            this.gbIngreso.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox gbPic;
        private System.Windows.Forms.PictureBox picCirculo;
        private System.Windows.Forms.TextBox txtRadio;
        private System.Windows.Forms.TextBox txtYi;
        private System.Windows.Forms.GroupBox gbIngreso;
        private System.Windows.Forms.Button btnSalir;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Button btnGraficar;
        private System.Windows.Forms.Label lbInicio;
        private System.Windows.Forms.Label lbX1;
        private System.Windows.Forms.Label lbRadio;
        private System.Windows.Forms.Label lbY1;
        private System.Windows.Forms.TextBox txtXi;
    }
}