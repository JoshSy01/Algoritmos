namespace Algoritmos
{
    partial class frmPuntoMedio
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
            this.gbDatos = new System.Windows.Forms.GroupBox();
            this.btnSiguiente = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.lbX = new System.Windows.Forms.Label();
            this.txtY = new System.Windows.Forms.TextBox();
            this.txtX = new System.Windows.Forms.TextBox();
            this.lbY = new System.Windows.Forms.Label();
            this.gbPic = new System.Windows.Forms.GroupBox();
            this.picPuntoMedio = new System.Windows.Forms.PictureBox();
            this.txtYf = new System.Windows.Forms.TextBox();
            this.txtXf = new System.Windows.Forms.TextBox();
            this.txtYi = new System.Windows.Forms.TextBox();
            this.txtXi = new System.Windows.Forms.TextBox();
            this.gbIngreso = new System.Windows.Forms.GroupBox();
            this.btnSalir = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.lbFin = new System.Windows.Forms.Label();
            this.btnGraficar = new System.Windows.Forms.Button();
            this.lbInicio = new System.Windows.Forms.Label();
            this.lbXf = new System.Windows.Forms.Label();
            this.lbX1 = new System.Windows.Forms.Label();
            this.lbYf = new System.Windows.Forms.Label();
            this.lbY1 = new System.Windows.Forms.Label();
            this.gbDatos.SuspendLayout();
            this.gbPic.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picPuntoMedio)).BeginInit();
            this.gbIngreso.SuspendLayout();
            this.SuspendLayout();
            // 
            // gbDatos
            // 
            this.gbDatos.Controls.Add(this.btnSiguiente);
            this.gbDatos.Controls.Add(this.label1);
            this.gbDatos.Controls.Add(this.lbX);
            this.gbDatos.Controls.Add(this.txtY);
            this.gbDatos.Controls.Add(this.txtX);
            this.gbDatos.Controls.Add(this.lbY);
            this.gbDatos.Location = new System.Drawing.Point(12, 330);
            this.gbDatos.Name = "gbDatos";
            this.gbDatos.Size = new System.Drawing.Size(380, 274);
            this.gbDatos.TabIndex = 26;
            this.gbDatos.TabStop = false;
            this.gbDatos.Text = "Puntos ";
            // 
            // btnSiguiente
            // 
            this.btnSiguiente.Location = new System.Drawing.Point(145, 165);
            this.btnSiguiente.Name = "btnSiguiente";
            this.btnSiguiente.Size = new System.Drawing.Size(99, 34);
            this.btnSiguiente.TabIndex = 8;
            this.btnSiguiente.Text = "Siguiente";
            this.btnSiguiente.UseVisualStyleBackColor = true;
            this.btnSiguiente.Click += new System.EventHandler(this.btnSiguiente_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(140, 59);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(104, 29);
            this.label1.TabIndex = 12;
            this.label1.Text = "Punto K";
            // 
            // lbX
            // 
            this.lbX.AutoSize = true;
            this.lbX.Location = new System.Drawing.Point(34, 110);
            this.lbX.Name = "lbX";
            this.lbX.Size = new System.Drawing.Size(15, 16);
            this.lbX.TabIndex = 8;
            this.lbX.Text = "X";
            // 
            // txtY
            // 
            this.txtY.Enabled = false;
            this.txtY.Location = new System.Drawing.Point(258, 107);
            this.txtY.Name = "txtY";
            this.txtY.Size = new System.Drawing.Size(100, 22);
            this.txtY.TabIndex = 11;
            // 
            // txtX
            // 
            this.txtX.Enabled = false;
            this.txtX.Location = new System.Drawing.Point(62, 107);
            this.txtX.Name = "txtX";
            this.txtX.Size = new System.Drawing.Size(100, 22);
            this.txtX.TabIndex = 10;
            // 
            // lbY
            // 
            this.lbY.AutoSize = true;
            this.lbY.Location = new System.Drawing.Point(233, 107);
            this.lbY.Name = "lbY";
            this.lbY.Size = new System.Drawing.Size(16, 16);
            this.lbY.TabIndex = 9;
            this.lbY.Text = "Y";
            // 
            // gbPic
            // 
            this.gbPic.Controls.Add(this.picPuntoMedio);
            this.gbPic.Location = new System.Drawing.Point(423, 37);
            this.gbPic.Name = "gbPic";
            this.gbPic.Size = new System.Drawing.Size(740, 594);
            this.gbPic.TabIndex = 24;
            this.gbPic.TabStop = false;
            this.gbPic.Text = "Grafico";
            // 
            // picPuntoMedio
            // 
            this.picPuntoMedio.Location = new System.Drawing.Point(25, 37);
            this.picPuntoMedio.Name = "picPuntoMedio";
            this.picPuntoMedio.Size = new System.Drawing.Size(695, 543);
            this.picPuntoMedio.TabIndex = 0;
            this.picPuntoMedio.TabStop = false;
            // 
            // txtYf
            // 
            this.txtYf.Location = new System.Drawing.Point(292, 218);
            this.txtYf.Name = "txtYf";
            this.txtYf.Size = new System.Drawing.Size(100, 22);
            this.txtYf.TabIndex = 23;
            // 
            // txtXf
            // 
            this.txtXf.Location = new System.Drawing.Point(96, 218);
            this.txtXf.Name = "txtXf";
            this.txtXf.Size = new System.Drawing.Size(100, 22);
            this.txtXf.TabIndex = 22;
            // 
            // txtYi
            // 
            this.txtYi.Location = new System.Drawing.Point(292, 152);
            this.txtYi.Name = "txtYi";
            this.txtYi.Size = new System.Drawing.Size(100, 22);
            this.txtYi.TabIndex = 21;
            // 
            // txtXi
            // 
            this.txtXi.Location = new System.Drawing.Point(96, 152);
            this.txtXi.Name = "txtXi";
            this.txtXi.Size = new System.Drawing.Size(100, 22);
            this.txtXi.TabIndex = 20;
            // 
            // gbIngreso
            // 
            this.gbIngreso.Controls.Add(this.btnSalir);
            this.gbIngreso.Controls.Add(this.btnReset);
            this.gbIngreso.Controls.Add(this.lbFin);
            this.gbIngreso.Controls.Add(this.btnGraficar);
            this.gbIngreso.Controls.Add(this.lbInicio);
            this.gbIngreso.Controls.Add(this.lbXf);
            this.gbIngreso.Controls.Add(this.lbX1);
            this.gbIngreso.Controls.Add(this.lbYf);
            this.gbIngreso.Controls.Add(this.lbY1);
            this.gbIngreso.Location = new System.Drawing.Point(12, 74);
            this.gbIngreso.Name = "gbIngreso";
            this.gbIngreso.Size = new System.Drawing.Size(405, 230);
            this.gbIngreso.TabIndex = 25;
            this.gbIngreso.TabStop = false;
            this.gbIngreso.Text = "Ingreso de Datos";
            // 
            // btnSalir
            // 
            this.btnSalir.Location = new System.Drawing.Point(258, 184);
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.Size = new System.Drawing.Size(75, 23);
            this.btnSalir.TabIndex = 7;
            this.btnSalir.Text = "Salir";
            this.btnSalir.UseVisualStyleBackColor = true;
            this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);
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
            // lbFin
            // 
            this.lbFin.AutoSize = true;
            this.lbFin.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbFin.Location = new System.Drawing.Point(97, 113);
            this.lbFin.Name = "lbFin";
            this.lbFin.Size = new System.Drawing.Size(50, 29);
            this.lbFin.TabIndex = 9;
            this.lbFin.Text = "Fin";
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
            this.lbInicio.Size = new System.Drawing.Size(76, 29);
            this.lbInicio.TabIndex = 8;
            this.lbInicio.Text = "Inicio";
            // 
            // lbXf
            // 
            this.lbXf.AutoSize = true;
            this.lbXf.Location = new System.Drawing.Point(49, 147);
            this.lbXf.Name = "lbXf";
            this.lbXf.Size = new System.Drawing.Size(18, 16);
            this.lbXf.TabIndex = 4;
            this.lbXf.Text = "Xf";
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
            // lbYf
            // 
            this.lbYf.AutoSize = true;
            this.lbYf.Location = new System.Drawing.Point(255, 144);
            this.lbYf.Name = "lbYf";
            this.lbYf.Size = new System.Drawing.Size(19, 16);
            this.lbYf.TabIndex = 5;
            this.lbYf.Text = "Yf";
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
            // frmPuntoMedio
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 656);
            this.Controls.Add(this.gbDatos);
            this.Controls.Add(this.gbPic);
            this.Controls.Add(this.txtYf);
            this.Controls.Add(this.txtXf);
            this.Controls.Add(this.txtYi);
            this.Controls.Add(this.txtXi);
            this.Controls.Add(this.gbIngreso);
            this.Name = "frmPuntoMedio";
            this.Text = "frmPuntoMedio";
            this.gbDatos.ResumeLayout(false);
            this.gbDatos.PerformLayout();
            this.gbPic.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picPuntoMedio)).EndInit();
            this.gbIngreso.ResumeLayout(false);
            this.gbIngreso.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox gbDatos;
        private System.Windows.Forms.Button btnSiguiente;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lbX;
        private System.Windows.Forms.TextBox txtY;
        private System.Windows.Forms.TextBox txtX;
        private System.Windows.Forms.Label lbY;
        private System.Windows.Forms.GroupBox gbPic;
        private System.Windows.Forms.PictureBox picPuntoMedio;
        private System.Windows.Forms.TextBox txtYf;
        private System.Windows.Forms.TextBox txtXf;
        private System.Windows.Forms.TextBox txtYi;
        private System.Windows.Forms.TextBox txtXi;
        private System.Windows.Forms.GroupBox gbIngreso;
        private System.Windows.Forms.Button btnSalir;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Label lbFin;
        private System.Windows.Forms.Button btnGraficar;
        private System.Windows.Forms.Label lbInicio;
        private System.Windows.Forms.Label lbXf;
        private System.Windows.Forms.Label lbX1;
        private System.Windows.Forms.Label lbYf;
        private System.Windows.Forms.Label lbY1;
    }
}