namespace TPLab2v1
{
    partial class frmResultado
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmResultado));
            this.buttonGuardarYVolver = new System.Windows.Forms.Button();
            this.pictureBoxMillon = new System.Windows.Forms.PictureBox();
            this.pictureBoxMensaje = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxMillon)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxMensaje)).BeginInit();
            this.SuspendLayout();
            // 
            // buttonGuardarYVolver
            // 
            this.buttonGuardarYVolver.BackColor = System.Drawing.Color.White;
            this.buttonGuardarYVolver.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(13)))), ((int)(((byte)(13)))));
            this.buttonGuardarYVolver.FlatAppearance.MouseDownBackColor = System.Drawing.Color.LightGray;
            this.buttonGuardarYVolver.FlatAppearance.MouseOverBackColor = System.Drawing.Color.LightGray;
            this.buttonGuardarYVolver.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonGuardarYVolver.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonGuardarYVolver.Location = new System.Drawing.Point(62, 627);
            this.buttonGuardarYVolver.Name = "buttonGuardarYVolver";
            this.buttonGuardarYVolver.Size = new System.Drawing.Size(884, 61);
            this.buttonGuardarYVolver.TabIndex = 2;
            this.buttonGuardarYVolver.Text = "Guardar progreso y volver al menú";
            this.buttonGuardarYVolver.UseVisualStyleBackColor = false;
            this.buttonGuardarYVolver.Click += new System.EventHandler(this.buttonGuardarYVolver_Click);
            // 
            // pictureBoxMillon
            // 
            this.pictureBoxMillon.Image = global::TPLab2v1.Properties.Resources.Pila_de_billetes;
            this.pictureBoxMillon.Location = new System.Drawing.Point(-15, 223);
            this.pictureBoxMillon.Name = "pictureBoxMillon";
            this.pictureBoxMillon.Size = new System.Drawing.Size(1062, 628);
            this.pictureBoxMillon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBoxMillon.TabIndex = 3;
            this.pictureBoxMillon.TabStop = false;
            // 
            // pictureBoxMensaje
            // 
            this.pictureBoxMensaje.Location = new System.Drawing.Point(62, 241);
            this.pictureBoxMensaje.Name = "pictureBoxMensaje";
            this.pictureBoxMensaje.Size = new System.Drawing.Size(884, 246);
            this.pictureBoxMensaje.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBoxMensaje.TabIndex = 4;
            this.pictureBoxMensaje.TabStop = false;
            // 
            // frmResultado
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(31)))), ((int)(((byte)(63)))));
            this.ClientSize = new System.Drawing.Size(1008, 729);
            this.Controls.Add(this.pictureBoxMensaje);
            this.Controls.Add(this.buttonGuardarYVolver);
            this.Controls.Add(this.pictureBoxMillon);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmResultado";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "El Reto Del Millón";
            this.Load += new System.EventHandler(this.frmResultado_Load);
            this.Shown += new System.EventHandler(this.frmResultado_Shown);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxMillon)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxMensaje)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button buttonGuardarYVolver;
        private System.Windows.Forms.PictureBox pictureBoxMillon;
        private System.Windows.Forms.PictureBox pictureBoxMensaje;
    }
}