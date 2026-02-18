namespace Archivo_Secuencial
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
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.dgvDatos = new System.Windows.Forms.DataGridView();
            this.dgvPropiedades = new System.Windows.Forms.DataGridView();
            this.btnCopiar = new System.Windows.Forms.Button();
            this.btnMoverArchivo = new System.Windows.Forms.Button();
            this.btnVerPropiedades = new System.Windows.Forms.Button();
            this.btnEliminar = new System.Windows.Forms.Button();
            this.btnCrearArchivo = new System.Windows.Forms.Button();
            this.btnAbrir = new System.Windows.Forms.Button();
            this.btnAbrirExterno = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDatos)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPropiedades)).BeginInit();
            this.SuspendLayout();
            // 
            // statusStrip1
            // 
            this.statusStrip1.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.statusStrip1.Location = new System.Drawing.Point(0, 428);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(800, 22);
            this.statusStrip1.TabIndex = 0;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // dgvDatos
            // 
            this.dgvDatos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDatos.Location = new System.Drawing.Point(0, 0);
            this.dgvDatos.Name = "dgvDatos";
            this.dgvDatos.RowHeadersWidth = 62;
            this.dgvDatos.RowTemplate.Height = 28;
            this.dgvDatos.Size = new System.Drawing.Size(491, 310);
            this.dgvDatos.TabIndex = 1;
            this.dgvDatos.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDatos_CellContentClick);
            // 
            // dgvPropiedades
            // 
            this.dgvPropiedades.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPropiedades.Location = new System.Drawing.Point(506, 0);
            this.dgvPropiedades.Name = "dgvPropiedades";
            this.dgvPropiedades.RowHeadersWidth = 62;
            this.dgvPropiedades.RowTemplate.Height = 28;
            this.dgvPropiedades.Size = new System.Drawing.Size(294, 310);
            this.dgvPropiedades.TabIndex = 3;
            // 
            // btnCopiar
            // 
            this.btnCopiar.Location = new System.Drawing.Point(30, 337);
            this.btnCopiar.Name = "btnCopiar";
            this.btnCopiar.Size = new System.Drawing.Size(102, 39);
            this.btnCopiar.TabIndex = 4;
            this.btnCopiar.Text = "Copiar Archivo";
            this.btnCopiar.UseVisualStyleBackColor = true;
            this.btnCopiar.Click += new System.EventHandler(this.btnCopiar_Click);
            // 
            // btnMoverArchivo
            // 
            this.btnMoverArchivo.Location = new System.Drawing.Point(138, 334);
            this.btnMoverArchivo.Name = "btnMoverArchivo";
            this.btnMoverArchivo.Size = new System.Drawing.Size(90, 60);
            this.btnMoverArchivo.TabIndex = 5;
            this.btnMoverArchivo.Text = "Mover Archivo";
            this.btnMoverArchivo.UseVisualStyleBackColor = true;
            this.btnMoverArchivo.Click += new System.EventHandler(this.btnMoverArchivo_Click);
            // 
            // btnVerPropiedades
            // 
            this.btnVerPropiedades.Location = new System.Drawing.Point(447, 334);
            this.btnVerPropiedades.Name = "btnVerPropiedades";
            this.btnVerPropiedades.Size = new System.Drawing.Size(90, 59);
            this.btnVerPropiedades.TabIndex = 6;
            this.btnVerPropiedades.Text = "Ver Propiedades";
            this.btnVerPropiedades.UseVisualStyleBackColor = true;
            this.btnVerPropiedades.Click += new System.EventHandler(this.btnVerPropiedades_Click_1);
            // 
            // btnEliminar
            // 
            this.btnEliminar.Location = new System.Drawing.Point(342, 337);
            this.btnEliminar.Name = "btnEliminar";
            this.btnEliminar.Size = new System.Drawing.Size(90, 39);
            this.btnEliminar.TabIndex = 7;
            this.btnEliminar.Text = "Eliminar";
            this.btnEliminar.UseVisualStyleBackColor = true;
            this.btnEliminar.Click += new System.EventHandler(this.btnEliminar_Click);
            // 
            // btnCrearArchivo
            // 
            this.btnCrearArchivo.Location = new System.Drawing.Point(234, 337);
            this.btnCrearArchivo.Name = "btnCrearArchivo";
            this.btnCrearArchivo.Size = new System.Drawing.Size(90, 57);
            this.btnCrearArchivo.TabIndex = 8;
            this.btnCrearArchivo.Text = "Crear Archivo";
            this.btnCrearArchivo.UseVisualStyleBackColor = true;
            this.btnCrearArchivo.Click += new System.EventHandler(this.btnCrearArchivo_Click);
            // 
            // btnAbrir
            // 
            this.btnAbrir.Location = new System.Drawing.Point(555, 337);
            this.btnAbrir.Name = "btnAbrir";
            this.btnAbrir.Size = new System.Drawing.Size(102, 29);
            this.btnAbrir.TabIndex = 9;
            this.btnAbrir.Text = "Abrir";
            this.btnAbrir.UseVisualStyleBackColor = true;
            this.btnAbrir.Click += new System.EventHandler(this.btnAbrir_Click);
            // 
            // btnAbrirExterno
            // 
            this.btnAbrirExterno.Location = new System.Drawing.Point(686, 337);
            this.btnAbrirExterno.Name = "btnAbrirExterno";
            this.btnAbrirExterno.Size = new System.Drawing.Size(102, 56);
            this.btnAbrirExterno.TabIndex = 10;
            this.btnAbrirExterno.Text = "Abrir Externo";
            this.btnAbrirExterno.UseVisualStyleBackColor = true;
            this.btnAbrirExterno.Click += new System.EventHandler(this.btnAbrirExterno_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnAbrirExterno);
            this.Controls.Add(this.btnAbrir);
            this.Controls.Add(this.btnCrearArchivo);
            this.Controls.Add(this.btnEliminar);
            this.Controls.Add(this.btnVerPropiedades);
            this.Controls.Add(this.btnMoverArchivo);
            this.Controls.Add(this.btnCopiar);
            this.Controls.Add(this.dgvPropiedades);
            this.Controls.Add(this.dgvDatos);
            this.Controls.Add(this.statusStrip1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDatos)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPropiedades)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.DataGridView dgvDatos;
        private System.Windows.Forms.DataGridView dgvPropiedades;
        private System.Windows.Forms.Button btnCopiar;
        private System.Windows.Forms.Button btnMoverArchivo;
        private System.Windows.Forms.Button btnVerPropiedades;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.Button btnCrearArchivo;
        private System.Windows.Forms.Button btnAbrir;
        private System.Windows.Forms.Button btnAbrirExterno;
    }
}

