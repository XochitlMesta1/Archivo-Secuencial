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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Archivo_Secuencial
{
    public partial class Form1 : Form
    {
        private const string FiltroArchivos = "Archivos de texto (*.txt)|*.txt|Archivos CSV (*.csv)|*.csv|Archivos de datos (*.dat)|*.dat|Todos los archivos (*.*)|*.*";
        public Form1()
        {
            InitializeComponent();
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            ConfigurarGrid();
        }
        private void ConfigurarGrid()
        {
            dgvDatos.AllowUserToAddRows = true;
            dgvDatos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            if (dgvDatos.Columns.Count == 0) dgvDatos.Columns.Add("Datos", "Contenido del Archivo");

            dgvPropiedades.AllowUserToAddRows = false;
            dgvPropiedades.ReadOnly = true;
            dgvPropiedades.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            if (dgvPropiedades.Columns.Count == 0)
            {
                dgvPropiedades.Columns.Add("Propiedad", "Propiedad");
                dgvPropiedades.Columns.Add("Valor", "Valor");
            }
        }
        private void AbrirCualquierArchivo()
        {
            try
            {
                using (OpenFileDialog ofd = new OpenFileDialog())
                {
                    ofd.Filter = "Todos los archivos (*.*)|*.*";
                    ofd.Title = "Seleccionar cualquier documento o multimedia";

                    if (ofd.ShowDialog() == DialogResult.OK)
                    {
                        string ruta = ofd.FileName;
                        string extension = Path.GetExtension(ruta).ToLower();

                        dgvDatos.Rows.Clear();

                        dgvDatos.Rows.Add("Archivo seleccionado: " + Path.GetFileName(ruta));
                        dgvDatos.Rows.Add("Ruta: " + ruta);
                        dgvDatos.Rows.Add("Tipo: " + extension);

                        DialogResult respuesta = MessageBox.Show($"¿Deseas abrir este archivo con el programa predeterminado de Windows?",
                            "Abrir archivo", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                        if (respuesta == DialogResult.Yes)
                        {
                            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(ruta) { UseShellExecute = true });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"No se pudo procesar el archivo: {ex.Message}", "Error");
            }
        }
        private void CrearArchivo()
        {
            try
            {
                if (dgvDatos.Rows.Count <= 1 && string.IsNullOrWhiteSpace(dgvDatos.Rows[0].Cells[0].Value?.ToString()))
                {
                    MessageBox.Show("Por favor, escriba datos en la tabla antes de guardar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using (SaveFileDialog sfd = new SaveFileDialog { Filter = FiltroArchivos, Title = "Crear nuevo archivo" })
                {
                    if (sfd.ShowDialog() == DialogResult.OK)
                    {
                        File.WriteAllText(sfd.FileName, ObtenerContenidoDesdeDataGridView());
                        MessageBox.Show("Archivo guardado con éxito.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        dgvDatos.Rows.Clear();
                    }
                }
            }
            catch (Exception ex)
            {
                MostrarError("crear", ex);
            }
        }
        private string ObtenerContenidoDesdeDataGridView()
        {
            StringBuilder sb = new StringBuilder();
            foreach (DataGridViewRow row in dgvDatos.Rows)
            {
                if (!row.IsNewRow && row.Cells[0].Value != null)
                {
                    sb.AppendLine(row.Cells[0].Value.ToString());
                }
            }
            return sb.ToString();
        }

        private void MoverArchivo()
        {
            try
            {
                using (OpenFileDialog ofd = new OpenFileDialog { Filter = FiltroArchivos, Title = "Seleccionar archivo para mover" })
                {
                    if (ofd.ShowDialog() == DialogResult.OK)
                    {
                        using (FolderBrowserDialog fbd = new FolderBrowserDialog { Description = "Seleccione la carpeta de destino" })
                        {
                            if (fbd.ShowDialog() == DialogResult.OK)
                            {
                                string rutaDestino = Path.Combine(fbd.SelectedPath, Path.GetFileName(ofd.FileName));

                                if (ValidarSobreescritura(rutaDestino))
                                {
                                    if (File.Exists(rutaDestino)) File.Delete(rutaDestino);
                                    File.Move(ofd.FileName, rutaDestino);
                                    MessageBox.Show("Archivo movido correctamente.", "Operación Exitosa");
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex) { MostrarError("mover", ex); }
        }

        private void CopiarArchivo()
        {
            try
            {
                using (OpenFileDialog ofd = new OpenFileDialog { Filter = FiltroArchivos })
                {
                    if (ofd.ShowDialog() == DialogResult.OK)
                    {
                        using (FolderBrowserDialog fbd = new FolderBrowserDialog())
                        {
                            if (fbd.ShowDialog() == DialogResult.OK)
                            {
                                string rutaDestino = Path.Combine(fbd.SelectedPath, Path.GetFileName(ofd.FileName));
                                if (ValidarSobreescritura(rutaDestino))
                                {
                                    File.Copy(ofd.FileName, rutaDestino, true);
                                    MessageBox.Show("Copia realizada.", "Éxito");
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex) { MostrarError("copiar", ex); }
        }

        private void EliminarArchivo()
        {
            try
            {
                using (OpenFileDialog ofd = new OpenFileDialog { Filter = FiltroArchivos, Title = "Seleccionar archivo a eliminar" })
                {
                    if (ofd.ShowDialog() == DialogResult.OK)
                    {
                        var confirm = MessageBox.Show($"¿Está seguro de eliminar {Path.GetFileName(ofd.FileName)}?", "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                        if (confirm == DialogResult.Yes)
                        {
                            File.Delete(ofd.FileName);
                            MessageBox.Show("Archivo eliminado.");
                        }
                    }
                }
            }
            catch (Exception ex) { MostrarError("eliminar", ex); }
        }

        private void VerPropiedades()
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    FileInfo info = new FileInfo(ofd.FileName);

                    long tamañoEnBytes = info.Length;
                    double tamañoMB = tamañoEnBytes / 1024.0 / 1024.0;

                    dgvPropiedades.Rows.Clear();
                    dgvPropiedades.Rows.Add("Nombre", info.Name);
                    dgvPropiedades.Rows.Add("Tamaño", tamañoMB.ToString("N2") + " MB");
                    dgvPropiedades.Rows.Add("Extensión", info.Extension);
                    dgvPropiedades.Rows.Add("Ruta", info.FullName);
                }
                
            }
        }

        private bool ValidarSobreescritura(string ruta)
        {
            if (File.Exists(ruta))
            {
                return MessageBox.Show("El archivo ya existe. ¿Desea reemplazarlo?", "Confirmar", MessageBoxButtons.YesNo) == DialogResult.Yes;
            }
            return true;
        }

        private void MostrarError(string accion, Exception ex)
        {
            MessageBox.Show($"No se pudo {accion} el archivo. Detalles: {ex.Message}", "Error de Sistema", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        private void LeerArchivoEnTabla()
        {
            try
            {
                using (OpenFileDialog ofd = new OpenFileDialog())
                {
                    ofd.Filter = "Archivos de texto (*.txt)|*.txt|Todos los archivos (*.*)|*.*";
                    ofd.Title = "Seleccionar archivo para leer contenido";

                    if (ofd.ShowDialog() == DialogResult.OK)
                    {
                        string[] lineas = File.ReadAllLines(ofd.FileName);

                        dgvDatos.Rows.Clear();

                        foreach (string linea in lineas)
                        {
                            if (!string.IsNullOrWhiteSpace(linea))
                            {
                                dgvDatos.Rows.Add(linea);
                            }
                        }

                        MessageBox.Show("Archivo cargado correctamente en la tabla.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al leer el archivo: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        private void btnVerPropiedades_Click_1(object sender, EventArgs e)
        {
            VerPropiedades();
        }

        private void btnCrearArchivo_Click(object sender, EventArgs e)
        {
            CrearArchivo();
        }

        private void btnMoverArchivo_Click(object sender, EventArgs e)
        {
            MoverArchivo();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            EliminarArchivo();
        }

        private void btnCopiar_Click(object sender, EventArgs e)
        {
            CopiarArchivo();
        }

        private void btnAbrir_Click(object sender, EventArgs e)
        {
            LeerArchivoEnTabla();
        }

        private void dgvDatos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnAbrirExterno_Click(object sender, EventArgs e)
        {
            AbrirCualquierArchivo();
        }
    }

}

        
     
