namespace Secuenciales
{
    public partial class Form1 : Form
    {
        private string archivoActual = string.Empty;

        public Form1()
        {
            InitializeComponent();
        }

        private void btnAbrir_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                archivoActual = openFileDialog1.FileName;
                txtRuta.Text = archivoActual;
                txtContenido.Clear();
                MessageBox.Show("Archivo seleccionado. Presione 'Leer Archivo' para ver su contenido.", 
                    "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnLeer_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(archivoActual))
            {
                MessageBox.Show("Por favor, primero seleccione un archivo con 'Abrir Archivo'.", 
                    "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (StreamReader sr = new StreamReader(archivoActual))
                {
                    txtContenido.Text = sr.ReadToEnd();
                }
                MessageBox.Show("Archivo leído correctamente.", 
                    "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al leer el archivo: {ex.Message}", 
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEscribir_Click(object sender, EventArgs e)
        {
            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    using (StreamWriter sw = new StreamWriter(saveFileDialog1.FileName))
                    {
                        sw.Write(txtContenido.Text);
                    }
                    archivoActual = saveFileDialog1.FileName;
                    txtRuta.Text = archivoActual;
                    MessageBox.Show("Archivo guardado correctamente.", 
                        "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al escribir el archivo: {ex.Message}", 
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
