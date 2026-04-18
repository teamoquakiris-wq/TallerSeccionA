/*
 * Created by SharpDevelop.
 * User: Rebeca Granoble
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.IO;
using System.Text;

namespace TallerIUJO
{
	class Program
	{
		public static void Main(string[] args)
		{
			Console.WriteLine("=== SISTEMA DE GESTIÓN EDUCATIVA IUJO - INICIADO ===\n");
			
			// 1. Dato inicial simulado
			string registroBruto = " ID_777 ; Jose Cadenas ; EXAMEN_FINAL.PDF ; 95 ";
			
			// 2. Limpieza y separación de datos
			string dataLimpia = registroBruto.Trim();
			string[] partes = dataLimpia.Split(';');
			
			string id = partes[0].Trim();
			string nombre = partes[1].Trim().ToUpper();
			string archivo = partes[2].Trim().ToLower();
			string nota = partes[3].Trim();
			
			// 3. Creación de rutas y carpetas
			string rutaRaiz = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "DatosIUJO");
			string rutaReportes = Path.Combine(rutaRaiz, "Reportes");
			
			if (!Directory.Exists(rutaReportes)) {
				Directory.CreateDirectory(rutaReportes);
				Console.WriteLine("> Carpeta de reportes creada exitosamente.");
			}
			
			// 4. Guardar log en texto
			string archivoTexto = Path.Combine(rutaReportes, "notas.txt");
			using (StreamWriter sw = new StreamWriter(archivoTexto, true)) {
				sw.WriteLine(string.Format("[{0:yyyy-MM-dd HH:mm}] ESTUDIANTE: {1} | NOTA: {2}", DateTime.Now, nombre, nota));
			}
			Console.WriteLine("> Registro de texto persistido en disco.");
			
			// 5. Guardar registro binario
			string archivoBin = Path.Combine(rutaRaiz, "auditoria.dat");
			using (FileStream fs = new FileStream(archivoBin, FileMode.Append, FileAccess.Write)) {
				byte[] bytesID = Encoding.UTF8.GetBytes(id + "|");
				fs.Write(bytesID, 0, bytesID.Length);
			}
			Console.WriteLine("> Auditoría binaria generada.");
			
			// 6. Revisar peso del log
			FileInfo info = new FileInfo(archivoTexto);
			Console.WriteLine(string.Format("\n[ESTADÍSTICAS] El archivo de notas pesa: {0} bytes.", info.Length));
			
			// 7. Mostrar archivo en consola
			Console.WriteLine("\n>>> Contenido actual del Reporte:");
			using (StreamReader sr = new StreamReader(archivoTexto)) {
				string linea;
				while ((linea = sr.ReadLine()) != null) {
					Console.WriteLine(" LÍNEA: " + linea);
				}
			}
			
			// --- RESOLUCIÓN DE DESAFÍOS ---
			Console.WriteLine("\n=== RESOLUCIÓN DE DESAFÍOS ===");
			
			// Desafío 1: Validar clave débil
			Console.WriteLine("\n> Desafío 1: El Validador de Seguridad");
			string inputSeguridad = "rebeca.granoble;miclave123secreta";
			string[] partesSeguridad = inputSeguridad.Split(';');
			if (partesSeguridad.Length > 1 && partesSeguridad[1].Contains("123")) {
				string archivoSeguridad = Path.Combine(rutaReportes, "seguridad.txt");
				using (StreamWriter sw = new StreamWriter(archivoSeguridad, true)) {
					sw.WriteLine(string.Format("[{0:HH:mm:ss}] Clave Débil detectada para usuario: {1}", DateTime.Now, partesSeguridad[0]));
				}
				Console.WriteLine("  > Aviso de seguridad guardado en 'seguridad.txt'.");
			}
			
			// Desafío 2: Clonar imagen byte a byte
			Console.WriteLine("\n> Desafío 2: El Clonador de Imágenes");
			string avatarOriginal = Path.Combine(rutaRaiz, "avatar.jpg");
			string avatarRespaldo = Path.Combine(rutaRaiz, "respaldo.jpg");
			
			// Archivo de prueba para evitar errores
			if (!File.Exists(avatarOriginal)) {
				File.WriteAllBytes(avatarOriginal, new byte[] { 255, 216, 255, 224, 0, 16, 74, 70, 73, 70 });
			}
			
			using (FileStream fsOrigen = new FileStream(avatarOriginal, FileMode.Open, FileAccess.Read))
			using (FileStream fsDestino = new FileStream(avatarRespaldo, FileMode.Create, FileAccess.Write)) {
				byte[] buffer = new byte[1024];
				int bytesLeidos;
				while ((bytesLeidos = fsOrigen.Read(buffer, 0, buffer.Length)) > 0) {
					fsDestino.Write(buffer, 0, bytesLeidos);
				}
			}
			Console.WriteLine("  > Imagen copiada byte a byte ('avatar.jpg' a 'respaldo.jpg').");
			
			// Desafío 3: Eliminar archivos > 5KB
			Console.WriteLine("\n> Desafío 3: El Buscador de Archivos Pesados");
			
			// Archivo pesado de prueba
			string archivoPesadoDummy = Path.Combine(rutaRaiz, "archivo_pesado.pdf");
			File.WriteAllBytes(archivoPesadoDummy, new byte[6000]);
			
			string[] archivos = Directory.GetFiles(rutaRaiz);
			foreach (string arch in archivos) {
				FileInfo fi = new FileInfo(arch);
				if (fi.Length > 5120) {
					Console.WriteLine(string.Format("  > Archivo pesado detectado y eliminado: {0} ({1} bytes)", fi.Name, fi.Length));
					fi.Delete();
				}
			}
			
			Console.WriteLine("\n=== PROCESO FINALIZADO. Presione una tecla para salir. ===");
			Console.ReadKey(true);
		}
	}
}