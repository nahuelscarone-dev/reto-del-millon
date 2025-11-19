namespace TPLab2v1
{
    partial class frmEstadisticas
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmEstadisticas));
            this.labelDineroSalvadoAcumulado = new System.Windows.Forms.Label();
            this.labelDineroNoSalvadoAcumulado = new System.Windows.Forms.Label();
            this.labelPartidasGanadas = new System.Windows.Forms.Label();
            this.labelPartidasPerdidas = new System.Windows.Forms.Label();
            this.buttonSalir = new System.Windows.Forms.Button();
            this.buttonBorrarDatos = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.labelMillonesGanados = new System.Windows.Forms.Label();
            this.labelPartidasJugadas = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // labelDineroSalvadoAcumulado
            // 
            this.labelDineroSalvadoAcumulado.AutoSize = true;
            this.labelDineroSalvadoAcumulado.Font = new System.Drawing.Font("Segoe UI Semibold", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelDineroSalvadoAcumulado.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(242)))), ((int)(((byte)(109)))));
            this.labelDineroSalvadoAcumulado.Location = new System.Drawing.Point(6, 37);
            this.labelDineroSalvadoAcumulado.Name = "labelDineroSalvadoAcumulado";
            this.labelDineroSalvadoAcumulado.Size = new System.Drawing.Size(429, 50);
            this.labelDineroSalvadoAcumulado.TabIndex = 0;
            this.labelDineroSalvadoAcumulado.Text = "Dinero total acumulado:";
            // 
            // labelDineroNoSalvadoAcumulado
            // 
            this.labelDineroNoSalvadoAcumulado.AutoSize = true;
            this.labelDineroNoSalvadoAcumulado.Font = new System.Drawing.Font("Segoe UI Semibold", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelDineroNoSalvadoAcumulado.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(47)))), ((int)(((byte)(121)))));
            this.labelDineroNoSalvadoAcumulado.Location = new System.Drawing.Point(6, 121);
            this.labelDineroNoSalvadoAcumulado.Name = "labelDineroNoSalvadoAcumulado";
            this.labelDineroNoSalvadoAcumulado.Size = new System.Drawing.Size(423, 50);
            this.labelDineroNoSalvadoAcumulado.TabIndex = 1;
            this.labelDineroNoSalvadoAcumulado.Text = "Dinero total no salvado:";
            // 
            // labelPartidasGanadas
            // 
            this.labelPartidasGanadas.AutoSize = true;
            this.labelPartidasGanadas.Font = new System.Drawing.Font("Segoe UI Semibold", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelPartidasGanadas.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(242)))), ((int)(((byte)(109)))));
            this.labelPartidasGanadas.Location = new System.Drawing.Point(6, 205);
            this.labelPartidasGanadas.Name = "labelPartidasGanadas";
            this.labelPartidasGanadas.Size = new System.Drawing.Size(528, 50);
            this.labelPartidasGanadas.TabIndex = 2;
            this.labelPartidasGanadas.Text = "Cantidad de partidas ganadas:";
            // 
            // labelPartidasPerdidas
            // 
            this.labelPartidasPerdidas.AutoSize = true;
            this.labelPartidasPerdidas.Font = new System.Drawing.Font("Segoe UI Semibold", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelPartidasPerdidas.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(47)))), ((int)(((byte)(121)))));
            this.labelPartidasPerdidas.Location = new System.Drawing.Point(6, 289);
            this.labelPartidasPerdidas.Name = "labelPartidasPerdidas";
            this.labelPartidasPerdidas.Size = new System.Drawing.Size(534, 50);
            this.labelPartidasPerdidas.TabIndex = 3;
            this.labelPartidasPerdidas.Text = "Cantidad de partidas perdidas:";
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
            this.buttonSalir.Location = new System.Drawing.Point(12, 659);
            this.buttonSalir.Name = "buttonSalir";
            this.buttonSalir.Size = new System.Drawing.Size(201, 58);
            this.buttonSalir.TabIndex = 26;
            this.buttonSalir.Text = "Volver al menú";
            this.buttonSalir.UseVisualStyleBackColor = false;
            this.buttonSalir.Click += new System.EventHandler(this.buttonSalir_Click);
            // 
            // buttonBorrarDatos
            // 
            this.buttonBorrarDatos.BackColor = System.Drawing.Color.White;
            this.buttonBorrarDatos.Cursor = System.Windows.Forms.Cursors.Default;
            this.buttonBorrarDatos.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.buttonBorrarDatos.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(47)))), ((int)(((byte)(121)))));
            this.buttonBorrarDatos.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(47)))), ((int)(((byte)(121)))));
            this.buttonBorrarDatos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonBorrarDatos.Font = new System.Drawing.Font("Segoe UI Semibold", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonBorrarDatos.Location = new System.Drawing.Point(795, 659);
            this.buttonBorrarDatos.Name = "buttonBorrarDatos";
            this.buttonBorrarDatos.Size = new System.Drawing.Size(201, 58);
            this.buttonBorrarDatos.TabIndex = 27;
            this.buttonBorrarDatos.Text = "Borrar datos";
            this.buttonBorrarDatos.UseVisualStyleBackColor = false;
            this.buttonBorrarDatos.Click += new System.EventHandler(this.buttonBorrarDatos_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(200)))), ((int)(((byte)(255)))));
            this.label1.Location = new System.Drawing.Point(278, 22);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(452, 65);
            this.label1.TabIndex = 28;
            this.label1.Text = "MIS ESTADÍSTICAS";
            // 
            // labelMillonesGanados
            // 
            this.labelMillonesGanados.AutoSize = true;
            this.labelMillonesGanados.Cursor = System.Windows.Forms.Cursors.Default;
            this.labelMillonesGanados.Font = new System.Drawing.Font("Segoe UI Semibold", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelMillonesGanados.ForeColor = System.Drawing.Color.Gold;
            this.labelMillonesGanados.Location = new System.Drawing.Point(6, 457);
            this.labelMillonesGanados.Name = "labelMillonesGanados";
            this.labelMillonesGanados.Size = new System.Drawing.Size(498, 50);
            this.labelMillonesGanados.TabIndex = 29;
            this.labelMillonesGanados.Text = "Veces que ganaste el millón:";
            // 
            // labelPartidasJugadas
            // 
            this.labelPartidasJugadas.AutoSize = true;
            this.labelPartidasJugadas.Font = new System.Drawing.Font("Segoe UI Semibold", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelPartidasJugadas.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(200)))), ((int)(((byte)(255)))));
            this.labelPartidasJugadas.Location = new System.Drawing.Point(6, 373);
            this.labelPartidasJugadas.Name = "labelPartidasJugadas";
            this.labelPartidasJugadas.Size = new System.Drawing.Size(519, 50);
            this.labelPartidasJugadas.TabIndex = 30;
            this.labelPartidasJugadas.Text = "Cantidad de partidas jugadas:";
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(19)))), ((int)(((byte)(38)))));
            this.groupBox1.Controls.Add(this.labelMillonesGanados);
            this.groupBox1.Controls.Add(this.labelPartidasJugadas);
            this.groupBox1.Controls.Add(this.labelPartidasPerdidas);
            this.groupBox1.Controls.Add(this.labelPartidasGanadas);
            this.groupBox1.Controls.Add(this.labelDineroNoSalvadoAcumulado);
            this.groupBox1.Controls.Add(this.labelDineroSalvadoAcumulado);
            this.groupBox1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.groupBox1.Location = new System.Drawing.Point(13, 94);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(983, 540);
            this.groupBox1.TabIndex = 31;
            this.groupBox1.TabStop = false;
            // 
            // frmEstadisticas
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(31)))), ((int)(((byte)(63)))));
            this.ClientSize = new System.Drawing.Size(1008, 729);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.buttonBorrarDatos);
            this.Controls.Add(this.buttonSalir);
            this.Controls.Add(this.groupBox1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmEstadisticas";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "El Reto Del Millón";
            this.Load += new System.EventHandler(this.frmEstadisticas_Load);
            this.Shown += new System.EventHandler(this.frmEstadisticas_Shown);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label labelDineroSalvadoAcumulado;
        private System.Windows.Forms.Label labelDineroNoSalvadoAcumulado;
        private System.Windows.Forms.Label labelPartidasGanadas;
        private System.Windows.Forms.Label labelPartidasPerdidas;
        private System.Windows.Forms.Button buttonSalir;
        private System.Windows.Forms.Button buttonBorrarDatos;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label labelMillonesGanados;
        private System.Windows.Forms.Label labelPartidasJugadas;
        private System.Windows.Forms.GroupBox groupBox1;
    }
}