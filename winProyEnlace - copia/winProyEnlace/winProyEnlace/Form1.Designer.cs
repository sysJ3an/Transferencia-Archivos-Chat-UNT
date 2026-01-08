namespace winProyEnlace
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador requerida.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén utilizando.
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
        /// el contenido del método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.txtMensajeEscrito = new System.Windows.Forms.TextBox();
            this.bttEnviar = new System.Windows.Forms.Button();
            this.panelChat = new System.Windows.Forms.Panel();
            this.lblArchivo = new System.Windows.Forms.Label();
            this.lblDirectorio = new System.Windows.Forms.Label();
            this.lblNuevo = new System.Windows.Forms.Label();
            this.txtNombreArchivoEnviar = new System.Windows.Forms.TextBox();
            this.txtRutaRecibida = new System.Windows.Forms.TextBox();
            this.txtNombreArchivoCreado = new System.Windows.Forms.TextBox();
            this.btn_InfoArchivoEnviar = new System.Windows.Forms.Button();
            this.btnInfoDirectorioRecibir = new System.Windows.Forms.Button();
            this.btnEnviarArchivo = new System.Windows.Forms.Button();
            this.porcentajeActual = new System.Windows.Forms.Label();
            this.BarraProgreso = new System.Windows.Forms.ProgressBar();
            this.SuspendLayout();
            // 
            // txtMensajeEscrito
            // 
            this.txtMensajeEscrito.Location = new System.Drawing.Point(29, 298);
            this.txtMensajeEscrito.Multiline = true;
            this.txtMensajeEscrito.Name = "txtMensajeEscrito";
            this.txtMensajeEscrito.Size = new System.Drawing.Size(302, 52);
            this.txtMensajeEscrito.TabIndex = 0;
            // 
            // bttEnviar
            // 
            this.bttEnviar.Location = new System.Drawing.Point(353, 302);
            this.bttEnviar.Name = "bttEnviar";
            this.bttEnviar.Size = new System.Drawing.Size(89, 48);
            this.bttEnviar.TabIndex = 1;
            this.bttEnviar.Text = "Enviar";
            this.bttEnviar.UseVisualStyleBackColor = true;
            this.bttEnviar.Click += new System.EventHandler(this.bttEnviar_Click);
            // 
            // panelChat
            // 
            this.panelChat.AutoScroll = true;
            this.panelChat.Location = new System.Drawing.Point(29, 29);
            this.panelChat.Name = "panelChat";
            this.panelChat.Size = new System.Drawing.Size(413, 251);
            this.panelChat.TabIndex = 2;
            // 
            // lblArchivo
            // 
            this.lblArchivo.AutoSize = true;
            this.lblArchivo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblArchivo.Location = new System.Drawing.Point(507, 43);
            this.lblArchivo.Name = "lblArchivo";
            this.lblArchivo.Size = new System.Drawing.Size(49, 13);
            this.lblArchivo.TabIndex = 3;
            this.lblArchivo.Text = "Archivo: ";
            // 
            // lblDirectorio
            // 
            this.lblDirectorio.AutoSize = true;
            this.lblDirectorio.Location = new System.Drawing.Point(507, 124);
            this.lblDirectorio.Name = "lblDirectorio";
            this.lblDirectorio.Size = new System.Drawing.Size(58, 13);
            this.lblDirectorio.TabIndex = 4;
            this.lblDirectorio.Text = "Directorio: ";
            // 
            // lblNuevo
            // 
            this.lblNuevo.AutoSize = true;
            this.lblNuevo.Location = new System.Drawing.Point(507, 208);
            this.lblNuevo.Name = "lblNuevo";
            this.lblNuevo.Size = new System.Drawing.Size(82, 13);
            this.lblNuevo.TabIndex = 5;
            this.lblNuevo.Text = "Archivo nuevo: ";
            // 
            // txtNombreArchivoEnviar
            // 
            this.txtNombreArchivoEnviar.Location = new System.Drawing.Point(599, 40);
            this.txtNombreArchivoEnviar.Name = "txtNombreArchivoEnviar";
            this.txtNombreArchivoEnviar.Size = new System.Drawing.Size(247, 20);
            this.txtNombreArchivoEnviar.TabIndex = 6;
            // 
            // txtRutaRecibida
            // 
            this.txtRutaRecibida.Location = new System.Drawing.Point(599, 121);
            this.txtRutaRecibida.Name = "txtRutaRecibida";
            this.txtRutaRecibida.Size = new System.Drawing.Size(247, 20);
            this.txtRutaRecibida.TabIndex = 7;
            // 
            // txtNombreArchivoCreado
            // 
            this.txtNombreArchivoCreado.Location = new System.Drawing.Point(599, 205);
            this.txtNombreArchivoCreado.Name = "txtNombreArchivoCreado";
            this.txtNombreArchivoCreado.Size = new System.Drawing.Size(247, 20);
            this.txtNombreArchivoCreado.TabIndex = 8;
            // 
            // btn_InfoArchivoEnviar
            // 
            this.btn_InfoArchivoEnviar.Location = new System.Drawing.Point(769, 66);
            this.btn_InfoArchivoEnviar.Name = "btn_InfoArchivoEnviar";
            this.btn_InfoArchivoEnviar.Size = new System.Drawing.Size(77, 34);
            this.btn_InfoArchivoEnviar.TabIndex = 9;
            this.btn_InfoArchivoEnviar.Text = "Seleccionar";
            this.btn_InfoArchivoEnviar.UseVisualStyleBackColor = true;
            this.btn_InfoArchivoEnviar.Click += new System.EventHandler(this.btn_InfoArchivoEnviar_Click);
            // 
            // btnInfoDirectorioRecibir
            // 
            this.btnInfoDirectorioRecibir.Location = new System.Drawing.Point(768, 147);
            this.btnInfoDirectorioRecibir.Name = "btnInfoDirectorioRecibir";
            this.btnInfoDirectorioRecibir.Size = new System.Drawing.Size(78, 34);
            this.btnInfoDirectorioRecibir.TabIndex = 10;
            this.btnInfoDirectorioRecibir.Text = "Seleccionar";
            this.btnInfoDirectorioRecibir.UseVisualStyleBackColor = true;
            this.btnInfoDirectorioRecibir.Click += new System.EventHandler(this.btnInfoDirectorioRecibir_Click);
            // 
            // btnEnviarArchivo
            // 
            this.btnEnviarArchivo.Location = new System.Drawing.Point(769, 231);
            this.btnEnviarArchivo.Name = "btnEnviarArchivo";
            this.btnEnviarArchivo.Size = new System.Drawing.Size(77, 33);
            this.btnEnviarArchivo.TabIndex = 11;
            this.btnEnviarArchivo.Text = "Enviar";
            this.btnEnviarArchivo.UseVisualStyleBackColor = true;
            this.btnEnviarArchivo.Click += new System.EventHandler(this.btnEnviarArchivo_Click);
            // 
            // porcentajeActual
            // 
            this.porcentajeActual.AutoSize = true;
            this.porcentajeActual.Location = new System.Drawing.Point(507, 298);
            this.porcentajeActual.Name = "porcentajeActual";
            this.porcentajeActual.Size = new System.Drawing.Size(44, 13);
            this.porcentajeActual.TabIndex = 12;
            this.porcentajeActual.Text = "Avance";
            // 
            // BarraProgreso
            // 
            this.BarraProgreso.Location = new System.Drawing.Point(510, 318);
            this.BarraProgreso.Name = "BarraProgreso";
            this.BarraProgreso.Size = new System.Drawing.Size(336, 23);
            this.BarraProgreso.TabIndex = 14;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.ClientSize = new System.Drawing.Size(893, 379);
            this.Controls.Add(this.BarraProgreso);
            this.Controls.Add(this.porcentajeActual);
            this.Controls.Add(this.btnEnviarArchivo);
            this.Controls.Add(this.btnInfoDirectorioRecibir);
            this.Controls.Add(this.btn_InfoArchivoEnviar);
            this.Controls.Add(this.txtNombreArchivoCreado);
            this.Controls.Add(this.txtRutaRecibida);
            this.Controls.Add(this.txtNombreArchivoEnviar);
            this.Controls.Add(this.lblNuevo);
            this.Controls.Add(this.lblDirectorio);
            this.Controls.Add(this.lblArchivo);
            this.Controls.Add(this.panelChat);
            this.Controls.Add(this.bttEnviar);
            this.Controls.Add(this.txtMensajeEscrito);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtMensajeEscrito;
        private System.Windows.Forms.Button bttEnviar;
        private System.Windows.Forms.Panel panelChat;
        private System.Windows.Forms.Label lblArchivo;
        private System.Windows.Forms.Label lblDirectorio;
        private System.Windows.Forms.Label lblNuevo;
        private System.Windows.Forms.TextBox txtNombreArchivoEnviar;
        private System.Windows.Forms.TextBox txtRutaRecibida;
        private System.Windows.Forms.TextBox txtNombreArchivoCreado;
        private System.Windows.Forms.Button btn_InfoArchivoEnviar;
        private System.Windows.Forms.Button btnInfoDirectorioRecibir;
        private System.Windows.Forms.Button btnEnviarArchivo;
        private System.Windows.Forms.Label porcentajeActual;
        private System.Windows.Forms.ProgressBar BarraProgreso;
    }
}

