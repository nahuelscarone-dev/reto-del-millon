namespace TPLab2v1
{
    partial class frmPartida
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmPartida));
            this.labelTiempo = new System.Windows.Forms.Label();
            this.timerTiempo = new System.Windows.Forms.Timer(this.components);
            this.buttonSiguiente = new System.Windows.Forms.Button();
            this.labelNivel = new System.Windows.Forms.Label();
            this.labelPregunta = new System.Windows.Forms.Label();
            this.numericUpDownRespuestaA = new System.Windows.Forms.NumericUpDown();
            this.numericUpDownRespuestaC = new System.Windows.Forms.NumericUpDown();
            this.numericUpDownRespuestaD = new System.Windows.Forms.NumericUpDown();
            this.numericUpDownRespuestaB = new System.Windows.Forms.NumericUpDown();
            this.labelRespuestaB = new System.Windows.Forms.Label();
            this.labelRespuestaC = new System.Windows.Forms.Label();
            this.labelRespuestaA = new System.Windows.Forms.Label();
            this.labelRespuestaD = new System.Windows.Forms.Label();
            this.labelInformacion1 = new System.Windows.Forms.Label();
            this.labelInformacion2 = new System.Windows.Forms.Label();
            this.buttonSalir = new System.Windows.Forms.Button();
            this.pictureBoxRespuestaD = new System.Windows.Forms.PictureBox();
            this.pictureBoxRespuestaC = new System.Windows.Forms.PictureBox();
            this.pictureBoxRespuestaB = new System.Windows.Forms.PictureBox();
            this.pictureBoxRespuestaA = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownRespuestaA)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownRespuestaC)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownRespuestaD)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownRespuestaB)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxRespuestaD)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxRespuestaC)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxRespuestaB)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxRespuestaA)).BeginInit();
            this.SuspendLayout();
            // 
            // labelTiempo
            // 
            this.labelTiempo.BackColor = System.Drawing.Color.Transparent;
            this.labelTiempo.Font = new System.Drawing.Font("Segoe UI", 30F, System.Drawing.FontStyle.Bold);
            this.labelTiempo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(200)))), ((int)(((byte)(255)))));
            this.labelTiempo.Location = new System.Drawing.Point(765, 10);
            this.labelTiempo.Name = "labelTiempo";
            this.labelTiempo.Size = new System.Drawing.Size(231, 53);
            this.labelTiempo.TabIndex = 8;
            this.labelTiempo.Text = "Tiempo";
            this.labelTiempo.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // timerTiempo
            // 
            this.timerTiempo.Interval = 1000;
            this.timerTiempo.Tick += new System.EventHandler(this.tiempo_Tick);
            // 
            // buttonSiguiente
            // 
            this.buttonSiguiente.BackColor = System.Drawing.Color.White;
            this.buttonSiguiente.Cursor = System.Windows.Forms.Cursors.Default;
            this.buttonSiguiente.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.buttonSiguiente.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonSiguiente.Font = new System.Drawing.Font("Segoe UI Semibold", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonSiguiente.Location = new System.Drawing.Point(795, 660);
            this.buttonSiguiente.Name = "buttonSiguiente";
            this.buttonSiguiente.Size = new System.Drawing.Size(201, 58);
            this.buttonSiguiente.TabIndex = 9;
            this.buttonSiguiente.Text = "Siguiente nivel";
            this.buttonSiguiente.UseVisualStyleBackColor = false;
            this.buttonSiguiente.Click += new System.EventHandler(this.buttonSiguiente_Click);
            // 
            // labelNivel
            // 
            this.labelNivel.AutoSize = true;
            this.labelNivel.BackColor = System.Drawing.Color.Transparent;
            this.labelNivel.Font = new System.Drawing.Font("Segoe UI Semibold", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelNivel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(200)))), ((int)(((byte)(255)))));
            this.labelNivel.Location = new System.Drawing.Point(9, 10);
            this.labelNivel.Name = "labelNivel";
            this.labelNivel.Size = new System.Drawing.Size(82, 32);
            this.labelNivel.TabIndex = 10;
            this.labelNivel.Text = "Nivel: ";
            this.labelNivel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // labelPregunta
            // 
            this.labelPregunta.BackColor = System.Drawing.Color.Transparent;
            this.labelPregunta.Font = new System.Drawing.Font("Segoe UI", 30F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelPregunta.ForeColor = System.Drawing.Color.Gold;
            this.labelPregunta.Location = new System.Drawing.Point(31, 63);
            this.labelPregunta.Name = "labelPregunta";
            this.labelPregunta.Size = new System.Drawing.Size(947, 132);
            this.labelPregunta.TabIndex = 22;
            this.labelPregunta.Text = "¿Pregunta abcdefghijk lmnño pqrstu vwxyz?";
            this.labelPregunta.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // numericUpDownRespuestaA
            // 
            this.numericUpDownRespuestaA.BackColor = System.Drawing.Color.White;
            this.numericUpDownRespuestaA.Font = new System.Drawing.Font("Segoe UI Semibold", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numericUpDownRespuestaA.Location = new System.Drawing.Point(31, 480);
            this.numericUpDownRespuestaA.Name = "numericUpDownRespuestaA";
            this.numericUpDownRespuestaA.Size = new System.Drawing.Size(184, 43);
            this.numericUpDownRespuestaA.TabIndex = 1;
            this.numericUpDownRespuestaA.ValueChanged += new System.EventHandler(this.numericUpDownRespuestaA_ValueChanged);
            this.numericUpDownRespuestaA.MouseUp += new System.Windows.Forms.MouseEventHandler(this.numericUpDownRespuestaA_MouseUp);
            // 
            // numericUpDownRespuestaC
            // 
            this.numericUpDownRespuestaC.BackColor = System.Drawing.Color.White;
            this.numericUpDownRespuestaC.Font = new System.Drawing.Font("Segoe UI Semibold", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numericUpDownRespuestaC.Location = new System.Drawing.Point(539, 480);
            this.numericUpDownRespuestaC.Name = "numericUpDownRespuestaC";
            this.numericUpDownRespuestaC.Size = new System.Drawing.Size(184, 43);
            this.numericUpDownRespuestaC.TabIndex = 14;
            this.numericUpDownRespuestaC.ValueChanged += new System.EventHandler(this.numericUpDownRespuestaC_ValueChanged);
            this.numericUpDownRespuestaC.MouseUp += new System.Windows.Forms.MouseEventHandler(this.numericUpDownRespuestaC_MouseUp);
            // 
            // numericUpDownRespuestaD
            // 
            this.numericUpDownRespuestaD.BackColor = System.Drawing.Color.White;
            this.numericUpDownRespuestaD.Font = new System.Drawing.Font("Segoe UI Semibold", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numericUpDownRespuestaD.Location = new System.Drawing.Point(792, 480);
            this.numericUpDownRespuestaD.Name = "numericUpDownRespuestaD";
            this.numericUpDownRespuestaD.Size = new System.Drawing.Size(184, 43);
            this.numericUpDownRespuestaD.TabIndex = 17;
            this.numericUpDownRespuestaD.ValueChanged += new System.EventHandler(this.numericUpDownRespuestaD_ValueChanged);
            this.numericUpDownRespuestaD.MouseUp += new System.Windows.Forms.MouseEventHandler(this.numericUpDownRespuestaD_MouseUp);
            // 
            // numericUpDownRespuestaB
            // 
            this.numericUpDownRespuestaB.BackColor = System.Drawing.Color.White;
            this.numericUpDownRespuestaB.Font = new System.Drawing.Font("Segoe UI Semibold", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numericUpDownRespuestaB.Location = new System.Drawing.Point(284, 480);
            this.numericUpDownRespuestaB.Name = "numericUpDownRespuestaB";
            this.numericUpDownRespuestaB.Size = new System.Drawing.Size(186, 43);
            this.numericUpDownRespuestaB.TabIndex = 13;
            this.numericUpDownRespuestaB.ValueChanged += new System.EventHandler(this.numericUpDownRespuestaB_ValueChanged);
            this.numericUpDownRespuestaB.MouseUp += new System.Windows.Forms.MouseEventHandler(this.numericUpDownRespuestaB_MouseUp);
            // 
            // labelRespuestaB
            // 
            this.labelRespuestaB.BackColor = System.Drawing.Color.Transparent;
            this.labelRespuestaB.Font = new System.Drawing.Font("Segoe UI Semibold", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelRespuestaB.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(200)))), ((int)(((byte)(255)))));
            this.labelRespuestaB.Location = new System.Drawing.Point(285, 195);
            this.labelRespuestaB.Name = "labelRespuestaB";
            this.labelRespuestaB.Size = new System.Drawing.Size(184, 92);
            this.labelRespuestaB.TabIndex = 19;
            this.labelRespuestaB.Text = "Opción B";
            this.labelRespuestaB.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // labelRespuestaC
            // 
            this.labelRespuestaC.BackColor = System.Drawing.Color.Transparent;
            this.labelRespuestaC.Font = new System.Drawing.Font("Segoe UI Semibold", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelRespuestaC.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(200)))), ((int)(((byte)(255)))));
            this.labelRespuestaC.Location = new System.Drawing.Point(539, 195);
            this.labelRespuestaC.Name = "labelRespuestaC";
            this.labelRespuestaC.Size = new System.Drawing.Size(184, 92);
            this.labelRespuestaC.TabIndex = 20;
            this.labelRespuestaC.Text = "Opción C";
            this.labelRespuestaC.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // labelRespuestaA
            // 
            this.labelRespuestaA.BackColor = System.Drawing.Color.Transparent;
            this.labelRespuestaA.Font = new System.Drawing.Font("Segoe UI Semibold", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelRespuestaA.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(200)))), ((int)(((byte)(255)))));
            this.labelRespuestaA.Location = new System.Drawing.Point(31, 195);
            this.labelRespuestaA.Name = "labelRespuestaA";
            this.labelRespuestaA.Size = new System.Drawing.Size(184, 92);
            this.labelRespuestaA.TabIndex = 0;
            this.labelRespuestaA.Text = "Opción A";
            this.labelRespuestaA.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // labelRespuestaD
            // 
            this.labelRespuestaD.BackColor = System.Drawing.Color.Transparent;
            this.labelRespuestaD.Font = new System.Drawing.Font("Segoe UI Semibold", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelRespuestaD.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(200)))), ((int)(((byte)(255)))));
            this.labelRespuestaD.Location = new System.Drawing.Point(793, 195);
            this.labelRespuestaD.Name = "labelRespuestaD";
            this.labelRespuestaD.Size = new System.Drawing.Size(183, 92);
            this.labelRespuestaD.TabIndex = 21;
            this.labelRespuestaD.Text = "Opción D";
            this.labelRespuestaD.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // labelInformacion1
            // 
            this.labelInformacion1.BackColor = System.Drawing.Color.Transparent;
            this.labelInformacion1.Font = new System.Drawing.Font("Segoe UI Semibold", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelInformacion1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(200)))), ((int)(((byte)(255)))));
            this.labelInformacion1.Location = new System.Drawing.Point(31, 556);
            this.labelInformacion1.Name = "labelInformacion1";
            this.labelInformacion1.Size = new System.Drawing.Size(947, 46);
            this.labelInformacion1.TabIndex = 23;
            this.labelInformacion1.Text = "Información 1";
            this.labelInformacion1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // labelInformacion2
            // 
            this.labelInformacion2.BackColor = System.Drawing.Color.Transparent;
            this.labelInformacion2.Font = new System.Drawing.Font("Segoe UI Semibold", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelInformacion2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(200)))), ((int)(((byte)(255)))));
            this.labelInformacion2.Location = new System.Drawing.Point(31, 602);
            this.labelInformacion2.Name = "labelInformacion2";
            this.labelInformacion2.Size = new System.Drawing.Size(945, 46);
            this.labelInformacion2.TabIndex = 24;
            this.labelInformacion2.Text = "Información 2";
            this.labelInformacion2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.labelInformacion2.TextChanged += new System.EventHandler(this.labelInformacion2_TextChanged);
            // 
            // buttonSalir
            // 
            this.buttonSalir.BackColor = System.Drawing.Color.White;
            this.buttonSalir.Cursor = System.Windows.Forms.Cursors.Default;
            this.buttonSalir.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.buttonSalir.FlatAppearance.MouseDownBackColor = System.Drawing.Color.LightGray;
            this.buttonSalir.FlatAppearance.MouseOverBackColor = System.Drawing.Color.LightGray;
            this.buttonSalir.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonSalir.Font = new System.Drawing.Font("Segoe UI Semibold", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonSalir.Location = new System.Drawing.Point(12, 660);
            this.buttonSalir.Name = "buttonSalir";
            this.buttonSalir.Size = new System.Drawing.Size(201, 58);
            this.buttonSalir.TabIndex = 25;
            this.buttonSalir.Text = "Volver al menú";
            this.buttonSalir.UseVisualStyleBackColor = false;
            this.buttonSalir.Click += new System.EventHandler(this.buttonSalir_Click);
            // 
            // pictureBoxRespuestaD
            // 
            this.pictureBoxRespuestaD.Location = new System.Drawing.Point(793, 290);
            this.pictureBoxRespuestaD.Name = "pictureBoxRespuestaD";
            this.pictureBoxRespuestaD.Size = new System.Drawing.Size(184, 184);
            this.pictureBoxRespuestaD.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBoxRespuestaD.TabIndex = 18;
            this.pictureBoxRespuestaD.TabStop = false;
            // 
            // pictureBoxRespuestaC
            // 
            this.pictureBoxRespuestaC.Location = new System.Drawing.Point(539, 290);
            this.pictureBoxRespuestaC.Name = "pictureBoxRespuestaC";
            this.pictureBoxRespuestaC.Size = new System.Drawing.Size(184, 184);
            this.pictureBoxRespuestaC.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBoxRespuestaC.TabIndex = 16;
            this.pictureBoxRespuestaC.TabStop = false;
            // 
            // pictureBoxRespuestaB
            // 
            this.pictureBoxRespuestaB.Location = new System.Drawing.Point(285, 290);
            this.pictureBoxRespuestaB.Name = "pictureBoxRespuestaB";
            this.pictureBoxRespuestaB.Size = new System.Drawing.Size(184, 184);
            this.pictureBoxRespuestaB.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBoxRespuestaB.TabIndex = 15;
            this.pictureBoxRespuestaB.TabStop = false;
            // 
            // pictureBoxRespuestaA
            // 
            this.pictureBoxRespuestaA.Location = new System.Drawing.Point(31, 290);
            this.pictureBoxRespuestaA.Name = "pictureBoxRespuestaA";
            this.pictureBoxRespuestaA.Size = new System.Drawing.Size(184, 184);
            this.pictureBoxRespuestaA.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBoxRespuestaA.TabIndex = 12;
            this.pictureBoxRespuestaA.TabStop = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(31)))), ((int)(((byte)(63)))));
            this.ClientSize = new System.Drawing.Size(1008, 729);
            this.Controls.Add(this.labelPregunta);
            this.Controls.Add(this.labelRespuestaA);
            this.Controls.Add(this.buttonSalir);
            this.Controls.Add(this.labelInformacion2);
            this.Controls.Add(this.labelInformacion1);
            this.Controls.Add(this.labelRespuestaD);
            this.Controls.Add(this.labelRespuestaC);
            this.Controls.Add(this.labelRespuestaB);
            this.Controls.Add(this.pictureBoxRespuestaD);
            this.Controls.Add(this.numericUpDownRespuestaD);
            this.Controls.Add(this.pictureBoxRespuestaC);
            this.Controls.Add(this.pictureBoxRespuestaB);
            this.Controls.Add(this.numericUpDownRespuestaC);
            this.Controls.Add(this.numericUpDownRespuestaB);
            this.Controls.Add(this.pictureBoxRespuestaA);
            this.Controls.Add(this.labelNivel);
            this.Controls.Add(this.buttonSiguiente);
            this.Controls.Add(this.labelTiempo);
            this.Controls.Add(this.numericUpDownRespuestaA);
            this.Font = new System.Drawing.Font("Rockwell", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "El Reto Del Millón";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
            this.Load += new System.EventHandler(this.Form1_Load);
            this.Shown += new System.EventHandler(this.Form1_Shown);
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownRespuestaA)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownRespuestaC)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownRespuestaD)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownRespuestaB)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxRespuestaD)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxRespuestaC)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxRespuestaB)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxRespuestaA)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label labelTiempo;
        private System.Windows.Forms.Timer timerTiempo;
        private System.Windows.Forms.Button buttonSiguiente;
        private System.Windows.Forms.Label labelNivel;
        private System.Windows.Forms.Label labelPregunta;
        private System.Windows.Forms.NumericUpDown numericUpDownRespuestaA;
        private System.Windows.Forms.PictureBox pictureBoxRespuestaB;
        private System.Windows.Forms.NumericUpDown numericUpDownRespuestaC;
        private System.Windows.Forms.NumericUpDown numericUpDownRespuestaD;
        private System.Windows.Forms.NumericUpDown numericUpDownRespuestaB;
        private System.Windows.Forms.PictureBox pictureBoxRespuestaD;
        private System.Windows.Forms.PictureBox pictureBoxRespuestaA;
        private System.Windows.Forms.Label labelRespuestaB;
        private System.Windows.Forms.Label labelRespuestaC;
        private System.Windows.Forms.Label labelRespuestaA;
        private System.Windows.Forms.Label labelRespuestaD;
        private System.Windows.Forms.PictureBox pictureBoxRespuestaC;
        private System.Windows.Forms.Label labelInformacion1;
        private System.Windows.Forms.Label labelInformacion2;
        private System.Windows.Forms.Button buttonSalir;
    }
}

