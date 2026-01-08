# Transferencia de Archivos y Chat - UNT

La aplicación permite la comunicación bidireccional mediante mensajes de texto y la transferencia de archivos multimedia entre dos nodos simulados.

### Especificaciones Técnicas:
* **Lenguaje:** C# (.NET Framework).
* **Simulación de Red:** El proyecto está diseñado para funcionar en un entorno de puertos seriales virtuales (Virtual Serial Port), permitiendo la comunicación entre dos instancias en la misma computadora.
* **Formatos Soportados:** Transferencia exitosa de archivos .pdf, .docx, .xlsx y .jpg.

### Estructura del Repositorio
Debido a la naturaleza de la simulación serial, el repositorio contiene dos carpetas de proyecto:
* **winProyEnlace:** Configuración para el primer nodo (ej. Jeanpool).
* **winProyEnlace - copia:** Configuración para el segundo nodo (ej. Xiomara).
* **/docs:** Contiene la guía de usuario detallada con capturas de pantalla del funcionamiento.