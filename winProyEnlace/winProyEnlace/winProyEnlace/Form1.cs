using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace winProyEnlace
{
    public partial class Form1 : Form
    {
        classEnlace enlaceComunica;

        // Posición inicial de los mensajes
        private int posicionY = 5;

        // Controlador de mensajes
        private bool control;

        //Envio
        private string rutaCompletaArchivoEnviar;
        private long progresoTotal;  // Variable para realizar el seguimiento del progreso total
        private string extension;

        //Recibir
        private string rutaDirectorioDestino;

        public Form1()
        {
            InitializeComponent();
            enlaceComunica = new classEnlace();
            enlaceComunica.llegoMensaje += new classEnlace.MiManejadorDeEventos(MostrarMensaje);

            enlaceComunica.ProgresoActualizado += ActualizarBarraCarga;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            enlaceComunica.iniciaConexion();
        }

        // Mostrar mensaje
        public void MostrarMensaje(object o, string s)
        {
            string[] partes = s.Split(new string[] { ": " }, StringSplitOptions.None);
            if (partes.Length == 2)
            {
                string nombre = partes[0];
                string mensaje = partes[1];
                control = true;
                AgregarMensajeAlChat(nombre + ": " + mensaje);
            }
        }

        // Agregar mensaje al chat
        public void AgregarMensajeAlChat(string s)
        {
            if (panelChat.InvokeRequired)
            {
                if (control)
                {
                    panelChat.Invoke(new Action(() =>
                    {
                        AgregarMensajeAlPanel(s, Color.FromArgb(34, 36, 35), ContentAlignment.MiddleLeft, false);
                    }));
                }
                else
                {
                    panelChat.Invoke(new Action(() =>
                    {
                        AgregarMensajeAlPanel(s, Color.FromArgb(25, 66, 159), ContentAlignment.MiddleRight, true);
                    }));
                }
            }
            else
            {
                if (control)
                {
                    AgregarMensajeAlPanel(s, Color.FromArgb(34, 36, 35), ContentAlignment.MiddleLeft, false);
                }
                else
                {
                    AgregarMensajeAlPanel(s, Color.FromArgb(25, 66, 159), ContentAlignment.MiddleRight, true);
                }
            }
        }

        private void AgregarMensajeAlPanel(string s, Color backColor, ContentAlignment textAlign, bool esEnviado)
        {
            Label lbl = new Label();
            lbl.Text = s;
            lbl.ForeColor = Color.White;
            lbl.BackColor = backColor;
            lbl.Font = new Font("Rubik Light", 10, FontStyle.Regular);
            lbl.Padding = new Padding(5);
            lbl.Margin = new Padding(5);
            lbl.TextAlign = textAlign;
            lbl.MaximumSize = new Size(panelChat.ClientSize.Width - 20, 0); // Ajusta el ancho máximo al ancho del panel con un pequeño margen
            lbl.AutoSize = true;

            // Calcular la posición vertical del nuevo mensaje
            int nuevaPosicionY = panelChat.Controls.Count > 0 ?
                                panelChat.Controls[panelChat.Controls.Count - 1].Bottom + 10 :
                                posicionY;

            // Calcular la posición horizontal del nuevo mensaje
            int posicionX = esEnviado ? panelChat.ClientSize.Width - lbl.PreferredWidth - 10 : 5;

            lbl.Location = new Point(posicionX, nuevaPosicionY);

            panelChat.Controls.Add(lbl);

            // Actualizar la posición Y global para el próximo mensaje
            posicionY = nuevaPosicionY + lbl.Height;

            // Asegurarse de que el panel se desplace hacia abajo
            panelChat.ScrollControlIntoView(lbl);
        }


        private void bttEnviar_Click(object sender, EventArgs e)
        {
            string mensaje = "Jeanpool: " + txtMensajeEscrito.Text;

            // Verificar si el mensaje está vacío
            if (string.IsNullOrWhiteSpace(txtMensajeEscrito.Text))
            {
                MessageBox.Show("Escribe un mensaje", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; // Salir del método si el mensaje está vacío
            }

            enlaceComunica.EnviarMensaje(mensaje);
            control = false;
            if (txtMensajeEscrito.Text.Length < enlaceComunica.capacidad)
                AgregarMensajeAlChat(mensaje);

            txtMensajeEscrito.Text = "";
        }

        private void btn_InfoArchivoEnviar_Click(object sender, EventArgs e)
        {
            using (var dialog = new OpenFileDialog())
            {

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    /*Se asigna la ruta del archivo seleccionado a la variable.*/
                    rutaCompletaArchivoEnviar = dialog.FileName;
                    extension = Path.GetExtension(rutaCompletaArchivoEnviar);

                    txtNombreArchivoEnviar.Text = rutaCompletaArchivoEnviar;

                }
            }
        }

        private void btnInfoDirectorioRecibir_Click(object sender, EventArgs e)
        {
            /* Declaración using para crear una instancia del diálogo 
            de selección de carpeta */
            using (var dialog = new FolderBrowserDialog())
            {
                /* Selección de carpeta e indica que el usuario ha seleccionado una carpeta y ha hecho clic 
                en el botón "Aceptar".*/
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    /*Aquí se asigna la ruta de la carpeta seleccionada a rutaNuevoAchivo.*/
                    rutaDirectorioDestino = dialog.SelectedPath;
                    txtRutaRecibida.Text = rutaDirectorioDestino;
                }
            }
        }

        private void btnEnviarArchivo_Click(object sender, EventArgs e)
        {
            BarraProgreso.Value = 0;
            progresoTotal = 0;
            string rutaCompletaDestino = rutaDirectorioDestino + "\\" + txtNombreArchivoCreado.Text + extension;

            enlaceComunica.IniciaEnvioArchivo(rutaCompletaArchivoEnviar, rutaCompletaDestino);
        }

        private void ActualizarBarraCarga(long avance, long tamanio)
        {
            // Incrementar el progreso total
            progresoTotal = avance;

            // Calcular el valor porcentual
            int porcentaje = Convert.ToInt32(((decimal)progresoTotal / tamanio) * 100);

            // Asegurarse de que el porcentaje esté dentro del rango válido
            porcentaje = Math.Max(Math.Min(porcentaje, 100), 0);

            // Actualizar la barra de carga en el hilo de la interfaz de usuario
            Invoke((MethodInvoker)delegate
            {
                BarraProgreso.Value = porcentaje;

                if (porcentaje == 100)
                {
                    porcentajeActual.Text = "Envio Completado";
                }
                else
                {
                    // Establecer el valor de avance de la barra de carga
                    porcentajeActual.Text = porcentaje.ToString() + "%";
                }
            });
        }

    }
}
