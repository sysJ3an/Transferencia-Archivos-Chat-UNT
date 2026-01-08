using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.IO.Ports;
using System.Windows.Forms; // de manera temporal 

using System.Threading;
using System.IO;

namespace winProyEnlace
{
    class classEnlace
    {
            //delegado
            public delegate void MiManejadorDeEventos(object o, string s);
            public event MiManejadorDeEventos llegoMensaje;

            //puerto serial
            SerialPort sPuerto;

            //tramas
            private byte[] arregloTramaEnvio;
            private byte[] arregloTramaRelleno;
            private byte[] arregloTramaCabecera;
            private byte[] tramaRecibida;

            //mensaje
            private string mensajeEnviado;
            private string mensajeRecibido;

            //hebra
            private Thread procesoEnvio;
            private Thread procesoRecibirMensaje;

            //capacidad
            public int capacidad;

            private Thread procesoEnvioArchivo;

            private ClaseArchivo archivoEnviar;//Guarda  información del archivo que vamos a enviar
            private FileStream FlujoArchivoEnviar; //Establece un flujo del archivo a enviar
            private BinaryReader LeyendoArchivo; //Con el BinaryReader leermos el archivo abierto que queremos transmitir


            private ClaseArchivo archivoRecibir; //Guarda  información del archivo que estamos recibiendo
            private FileStream FlujoArchivoRecibir; //Establece un flujo del archivo a recibir
            private BinaryWriter EscribiendoArchivo; //Con el BinaryWriter vamos a escribir en el archivo que hemos creado

            //ARREGLOS PARA EL ENVÍO DE LA PRIMERA TRAMA(NOMBRE Y TAMAÑO DEL ARCHIVO A CREAR)
            byte[] TramaLongitudNombreNewArchivo;
            byte[] TramaNombreNewArchivo;
            byte[] TramaTamanoNewArchivo;
            byte[] TramaLongitudTamanoNewArchivo;


            //Definimos un evento que notificará el progreso actualizado(Barra)
            public delegate void ProgresoActualizadoEventHandler(long avance, long tamanio);
            public event ProgresoActualizadoEventHandler ProgresoActualizado;

        public void iniciaConexion() 
        { 
            sPuerto = new SerialPort();
            sPuerto.DataReceived += new SerialDataReceivedEventHandler(sPuerto_DataReceived); 

            sPuerto.PortName = "COM1"; 
            sPuerto.DataBits = 8; 
            sPuerto.Parity = System.IO.Ports.Parity.Odd; 
            sPuerto.StopBits = System.IO.Ports.StopBits.Two; 
            sPuerto.BaudRate = 57600;

            capacidad = 1024;

            sPuerto.ReceivedBytesThreshold = 1024; 
            sPuerto.Open();

            archivoEnviar = new ClaseArchivo();
            archivoRecibir = new ClaseArchivo();

            //tramas
            arregloTramaEnvio = new byte[capacidad];
            arregloTramaRelleno = new byte[capacidad];
            arregloTramaCabecera = new byte[8];
            tramaRecibida = new byte[capacidad];
            //relleno de @ a la trama
            for (int i = 0; i < capacidad; i++)
            {
                arregloTramaRelleno[i] = 64;
            }

            MessageBox.Show("SE ABRIO EL PUERTO DE COMUNICACIONES"); 
        }

        private void sPuerto_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            if (sPuerto.BytesToRead >= 1024)
            {
                sPuerto.Read(tramaRecibida, 0, 1024);

                string TAREA = ASCIIEncoding.UTF8.GetString(tramaRecibida, 0, 2);

                switch (TAREA)
                {
                    case "00":
                        procesoRecibirMensaje = new Thread(RecibiendoMensaje);
                        procesoRecibirMensaje.Start();
                        break;

                    case "AI":

                        int longitudNombre = Convert.ToInt32(Encoding.UTF8.GetString(tramaRecibida, 5, 2)); 
                        string nombreNewArchivo = Encoding.UTF8.GetString(tramaRecibida, 7, longitudNombre);

                        int longitudArchivo = Convert.ToInt32(Encoding.UTF8.GetString(tramaRecibida, 7 + longitudNombre, 1));
                        long tamanoNewArchivo = long.Parse(Encoding.UTF8.GetString(tramaRecibida, 7 + longitudNombre + 1, longitudArchivo));

                        InicioConstruirArchivo(nombreNewArchivo, tamanoNewArchivo);
                        break;

                    case "AC":
                        ConstruirArchivo();
                        break;

                    default:
                        MessageBox.Show("trama no reconocida");
                        break;
                }

            }
        }

        //enviar mensaje
        public void EnviarMensaje(string mensaje)
        {
            mensajeEnviado = mensaje;
            procesoEnvio = new Thread(EnviandoMensaje);
            procesoEnvio.Start();
        }

        //enviando mensaje
        public void EnviandoMensaje()
        {
            int tamano;
            int tamanodTamano;

            try
            {
                arregloTramaEnvio = Encoding.UTF8.GetBytes(mensajeEnviado);
                tamano = arregloTramaEnvio.Length;
                tamanodTamano = tamano.ToString().Length;

                if (arregloTramaEnvio.Length > 1016)
                {
                    throw new Exception("Por favor, vuelva a enviar un mensaje");
                }

                //Valor de 1 si los mensajes contiene hasta 9 caracteres
                //Valor de 2 si los mensajes contiene hasta 10-99 caracteres
                //Valor de 3 si los mensajes contiene hasta 100-999 caracteres
                //Valor de 4 si los mensajes contiene hasta 1000-1015 caracteres

                if (tamanodTamano == 1)
                {
                    arregloTramaCabecera = ASCIIEncoding.UTF8.GetBytes("0000000" + tamano.ToString());
                }
                if (tamanodTamano == 2)
                {
                    arregloTramaCabecera = ASCIIEncoding.UTF8.GetBytes("000000" + tamano.ToString());
                }
                if (tamanodTamano == 3)
                {
                    arregloTramaCabecera = ASCIIEncoding.UTF8.GetBytes("00000" + tamano.ToString());
                }
                if (tamanodTamano == 4)
                {
                    arregloTramaCabecera = ASCIIEncoding.UTF8.GetBytes("0000" + tamano.ToString());
                }

                //Este método "write" espera que salgan todos los bytes para que después recién se ejecute el MessageBox
                sPuerto.Write(arregloTramaCabecera, 0, 8);
                sPuerto.Write(arregloTramaEnvio, 0, tamano);

                sPuerto.Write(arregloTramaRelleno, 0, 1016 - tamano);
            }
            catch (Exception e)
            {
                MessageBox.Show("El mensaje tiene que contener máximo 1016 bytes " + e);
            }
        }

        //recibiendo mensaje
        private void RecibiendoMensaje()
        {
            try
            {
                int LongValMsgeRecibido = 0;

                LongValMsgeRecibido = Convert.ToInt32(ASCIIEncoding.UTF8.GetString(tramaRecibida, 0, 8));

                mensajeRecibido = ASCIIEncoding.UTF8.GetString(tramaRecibida, 8, LongValMsgeRecibido);

                LlegadaDelMensaje(mensajeRecibido);
            }
            catch (Exception e)
            {
                MessageBox.Show("Ocurrió un error" + e);
            }

        }

        protected virtual void LlegadaDelMensaje(string mensaje)
        {
            if (llegoMensaje != null)
                llegoMensaje(this, mensaje);
        }

        //------------------------ENVÍO DE ARCHIVO---------------------------------

        //Este es el método que configura lo necesario para enviar un archivo
        public void IniciaEnvioArchivo(string nombreEnviarArchivo, string nombreNewArchivo)
        {
            FlujoArchivoEnviar = new FileStream(nombreEnviarArchivo, FileMode.Open, FileAccess.Read);
            LeyendoArchivo = new BinaryReader(FlujoArchivoEnviar);

            archivoEnviar.Nombre = nombreEnviarArchivo;
            archivoEnviar.Tamaño = Convert.ToInt32(FlujoArchivoEnviar.Length);
            archivoEnviar.Avance = 0; //Avance de lectura que en primera instancia es 0 porque no hemos leído nada.
            archivoEnviar.Num = 1; //El número de archivo abierto 


            archivoEnviar.newNombreCompleto = nombreNewArchivo;  //"C:\PRUEBA1\"

            archivoEnviar.longitudNombre = nombreNewArchivo.Length; 

            archivoEnviar.tamañoString = archivoEnviar.Tamaño.ToString();
            archivoEnviar.longitudTamaño = archivoEnviar.tamañoString.Length;

            archivoEnviar.primeraTramaActiva = true;

            procesoEnvioArchivo = new Thread(EnviandoArchivo);
            procesoEnvioArchivo.Start();
        }

        private void EnviandoArchivo()
        {
            byte[] TramaEnvioArchivo;
            byte[] TramCabaceraEnvioArchivo;

            TramaEnvioArchivo = new byte[1019];
            TramCabaceraEnvioArchivo = new byte[5];


            //ENVIAR LA PRIMERA TRAMA CON EL NOMBRE Y TAMAÑO DEL NUEVO ARCHIVO;
            if (archivoEnviar.primeraTramaActiva == true)
            {
                TramCabaceraEnvioArchivo = ASCIIEncoding.UTF8.GetBytes("AI001");

                TramaLongitudNombreNewArchivo = Encoding.UTF8.GetBytes(archivoEnviar.longitudNombre.ToString());
                TramaNombreNewArchivo = Encoding.UTF8.GetBytes(archivoEnviar.newNombreCompleto);

                TramaLongitudTamanoNewArchivo = ASCIIEncoding.UTF8.GetBytes(archivoEnviar.longitudTamaño.ToString());       
                TramaTamanoNewArchivo = ASCIIEncoding.UTF8.GetBytes(archivoEnviar.tamañoString); 

                archivoEnviar.primeraTramaActiva = false;

                //ENVIO DE LA PRIMERA TRAMA---------------------------------------
                sPuerto.Write(TramCabaceraEnvioArchivo, 0, 5);

                //LONGITUD DEL NOMBRE Y NOMBRE
                sPuerto.Write(TramaLongitudNombreNewArchivo, 0, TramaLongitudNombreNewArchivo.Length);
                sPuerto.Write(TramaNombreNewArchivo, 0, TramaNombreNewArchivo.Length);

                //LONGITUD DEL TAMAÑO ARCHIVO Y TAMAÑO
                sPuerto.Write(TramaLongitudTamanoNewArchivo, 0, TramaLongitudTamanoNewArchivo.Length);
                sPuerto.Write(TramaTamanoNewArchivo, 0, TramaTamanoNewArchivo.Length);

                int rellenoLength = 1019 - (TramaLongitudNombreNewArchivo.Length + TramaNombreNewArchivo.Length +
                                TramaLongitudTamanoNewArchivo.Length + TramaTamanoNewArchivo.Length);
                sPuerto.Write(arregloTramaRelleno, 0, rellenoLength);
            }


            Thread.Sleep(1000); // Pausa de 1 segundo

            if (archivoEnviar.primeraTramaActiva == false)
            {
                //ENVIAR LAS TRAMAS DEL ARCHIVO
                TramCabaceraEnvioArchivo = ASCIIEncoding.UTF8.GetBytes("AC001");

                while (archivoEnviar.Avance <= archivoEnviar.Tamaño - 1019)
                {
                    LeyendoArchivo.Read(TramaEnvioArchivo, 0, 1019); //Extraemos 1019 bytes de flujo y se lo pasamos a TramaEnvioArchivo
                                                                     //LeyendoArchivo es el BinaryReader que lee el flujo donde está el archivo a transmitir                                                                  
                    Thread.Sleep(100); // Pausa de 100 milisegundos

                    archivoEnviar.Avance = archivoEnviar.Avance + 1019;

                    sPuerto.Write(TramCabaceraEnvioArchivo, 0, 5);
                    sPuerto.Write(TramaEnvioArchivo, 0, 1019);
                }
                int tamanito = Convert.ToInt16(archivoEnviar.Tamaño - archivoEnviar.Avance);
                LeyendoArchivo.Read(TramaEnvioArchivo, 0, tamanito);
                Thread.Sleep(100); // Pausa de 100 milisegundos

                sPuerto.Write(TramCabaceraEnvioArchivo, 0, 5);
                sPuerto.Write(TramaEnvioArchivo, 0, tamanito);
                sPuerto.Write(arregloTramaRelleno, 0, 1019 - tamanito);

                LeyendoArchivo.Close();
                FlujoArchivoEnviar.Close();
            }
        }

        //------------------------CREACIÓN DE ARCHIVO---------------------------------
        private void InicioConstruirArchivo(string nombre, long tama)
        {
            FlujoArchivoRecibir = new FileStream(nombre, FileMode.Create, FileAccess.Write);
            EscribiendoArchivo = new BinaryWriter(FlujoArchivoRecibir);
            archivoRecibir.Nombre = nombre;
            archivoRecibir.Num = 1;
            archivoRecibir.Tamaño = tama;
            archivoRecibir.Avance = 0;
        }

        //------------------------ENVÍO DE ARCHIVO---------------------------------
        private void ConstruirArchivo()
        {
            long avancerecep;

            // debe realizarse en funcion del tamaño 1019 y la ultima será tamanito

            if (archivoRecibir.Avance <= archivoRecibir.Tamaño - 1019)
            {
                EscribiendoArchivo.Write(tramaRecibida, 5, 1019);

                archivoRecibir.Avance = archivoRecibir.Avance + 1019;
                avancerecep = archivoRecibir.Avance;
            }

            else
            {
                int tamanito = Convert.ToInt16(archivoRecibir.Tamaño - archivoRecibir.Avance);
                EscribiendoArchivo.Write(tramaRecibida, 5, tamanito);
                avancerecep = archivoRecibir.Avance + tamanito;

                EscribiendoArchivo.Close();
                FlujoArchivoRecibir.Close();
            }
            long tamanio = archivoRecibir.Tamaño;

            //Notificar el progreso actualizado a través del evento
            ProgresoActualizado?.Invoke(avancerecep, tamanio);
        }

    }
}
