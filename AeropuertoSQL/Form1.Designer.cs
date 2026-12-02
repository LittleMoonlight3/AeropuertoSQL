namespace AeropuertoSQL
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
            this.btnVuelos = new System.Windows.Forms.Button();
            this.btnDatosVuelos = new System.Windows.Forms.Button();
            this.btnPasajeros = new System.Windows.Forms.Button();
            this.btnAerolineas = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnVuelos
            // 
            this.btnVuelos.Font = new System.Drawing.Font("Franklin Gothic Medium", 28F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnVuelos.Location = new System.Drawing.Point(636, 210);
            this.btnVuelos.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnVuelos.Name = "btnVuelos";
            this.btnVuelos.Size = new System.Drawing.Size(310, 310);
            this.btnVuelos.TabIndex = 0;
            this.btnVuelos.Text = "Vuelos";
            this.btnVuelos.UseVisualStyleBackColor = true;
            this.btnVuelos.Click += new System.EventHandler(this.btnVuelos_Click);
            // 
            // btnDatosVuelos
            // 
            this.btnDatosVuelos.Font = new System.Drawing.Font("Franklin Gothic Medium", 28F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDatosVuelos.Location = new System.Drawing.Point(954, 210);
            this.btnDatosVuelos.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnDatosVuelos.Name = "btnDatosVuelos";
            this.btnDatosVuelos.Size = new System.Drawing.Size(310, 310);
            this.btnDatosVuelos.TabIndex = 1;
            this.btnDatosVuelos.Text = "Datos de los Vuelos";
            this.btnDatosVuelos.UseVisualStyleBackColor = true;
            this.btnDatosVuelos.Click += new System.EventHandler(this.btnDatosVuelos_Click);
            // 
            // btnPasajeros
            // 
            this.btnPasajeros.Font = new System.Drawing.Font("Franklin Gothic Medium", 28F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPasajeros.Location = new System.Drawing.Point(636, 530);
            this.btnPasajeros.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnPasajeros.Name = "btnPasajeros";
            this.btnPasajeros.Size = new System.Drawing.Size(310, 310);
            this.btnPasajeros.TabIndex = 2;
            this.btnPasajeros.Text = "Pasajeros";
            this.btnPasajeros.UseVisualStyleBackColor = true;
            this.btnPasajeros.Click += new System.EventHandler(this.btnPasajeros_Click);
            // 
            // btnAerolineas
            // 
            this.btnAerolineas.Font = new System.Drawing.Font("Franklin Gothic Medium", 28F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAerolineas.Location = new System.Drawing.Point(954, 530);
            this.btnAerolineas.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnAerolineas.Name = "btnAerolineas";
            this.btnAerolineas.Size = new System.Drawing.Size(310, 310);
            this.btnAerolineas.TabIndex = 3;
            this.btnAerolineas.Text = "Aerolineas";
            this.btnAerolineas.UseVisualStyleBackColor = true;
            this.btnAerolineas.Click += new System.EventHandler(this.btnAerolineas_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1900, 1050);
            this.Controls.Add(this.btnAerolineas);
            this.Controls.Add(this.btnPasajeros);
            this.Controls.Add(this.btnDatosVuelos);
            this.Controls.Add(this.btnVuelos);
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "Form1";
            this.Text = "Form1";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnVuelos;
        private System.Windows.Forms.Button btnDatosVuelos;
        private System.Windows.Forms.Button btnPasajeros;
        private System.Windows.Forms.Button btnAerolineas;
    }
}

