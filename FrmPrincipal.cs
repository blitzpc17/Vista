using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Vista
{
    public partial class FrmPrincipal : Form
    {
        private XDocument _xml;
        private readonly XmlSplitterService _splitter = new XmlSplitterService();
        private List<SplitResult> _generatedFiles = new List<SplitResult>();

        public FrmPrincipal()
        {
            InitializeComponent();
            InicializarFormulario();
        }

        private void InicializarFormulario()
        {
            cmbOrigen.Items.Clear();
            cmbOrigen.Items.Add("ENTREGAS");
            cmbOrigen.Items.Add("RECEPCIONES");
            cmbOrigen.SelectedIndex = 0;

            progressBar1.Minimum = 0;
            progressBar1.Maximum = 100;
            progressBar1.Value = 0;

            lblEstado.Text = "Listo.";
        }

        private void btnCargarXml_Click(object sender, EventArgs e)
        {
            try
            {
                using (OpenFileDialog ofd = new OpenFileDialog())
                {
                    ofd.Filter = "Archivos XML (*.xml)|*.xml";
                    ofd.Title = "Selecciona el XML principal";

                    if (ofd.ShowDialog() != DialogResult.OK)
                        return;

                    txtRutaXml.Text = ofd.FileName;

                    _xml = XDocument.Load(ofd.FileName);

                    treeViewXml.Nodes.Clear();

                    if (_xml.Root != null)
                    {
                        treeViewXml.Nodes.Add(XmlTreeBuilder.BuildNode(_xml.Root));
                        treeViewXml.ExpandAll();
                    }

                    lstArchivos.Items.Clear();
                    progressBar1.Value = 0;
                    lblEstado.Text = "XML cargado correctamente.";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al cargar XML: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnSeleccionarSalida_Click(object sender, EventArgs e)
        {
            try
            {
                using (FolderBrowserDialog fbd = new FolderBrowserDialog())
                {
                    fbd.Description = "Selecciona la carpeta donde se generarán los XML";

                    if (fbd.ShowDialog() != DialogResult.OK)
                        return;

                    txtCarpetaSalida.Text = fbd.SelectedPath;
                    lblEstado.Text = "Carpeta de salida seleccionada.";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al seleccionar carpeta: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnPrevisualizar_Click(object sender, EventArgs e)
        {
            try
            {
                ValidarEntradasBasicas();

                XDocument doc = XDocument.Load(txtRutaXml.Text);
                List<XElement> items = _splitter.GetSourceItems(doc, cmbOrigen.Text);

                lstArchivos.Items.Clear();

                for (int i = 0; i < items.Count; i++)
                {
                    string cfdi = ObtenerValorDescendiente(items[i], "CFDI");
                    string fecha = ObtenerValorDescendiente(items[i], "FechaYHoraTransaccion");

                    if (string.IsNullOrWhiteSpace(cfdi))
                        cfdi = "SIN_CFDI";

                    if (string.IsNullOrWhiteSpace(fecha))
                        fecha = "SIN_FECHA";

                    lstArchivos.Items.Add(string.Format(
                        "{0:000000} | {1} | {2}",
                        i + 1,
                        cfdi,
                        fecha));
                }

                lblEstado.Text = "Items encontrados: " + items.Count;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error en previsualización: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private async void btnGenerar_Click(object sender, EventArgs e)
        {
            try
            {
                ValidarEntradasBasicas();

                ToggleButtons(false);
                progressBar1.Value = 0;
                lstArchivos.Items.Clear();
                lblEstado.Text = "Generando archivos...";

                string xmlPath = txtRutaXml.Text;
                string outputFolder = txtCarpetaSalida.Text;
                string sourceType = cmbOrigen.Text;

                var progress = new Progress<int>(value =>
                {
                    if (value < progressBar1.Minimum) value = progressBar1.Minimum;
                    if (value > progressBar1.Maximum) value = progressBar1.Maximum;

                    progressBar1.Value = value;
                    lblEstado.Text = "Progreso: " + value + "%";
                });

                _generatedFiles = await Task.Run(() =>
                    _splitter.GenerateFiles(xmlPath, outputFolder, sourceType, progress)
                );

                lstArchivos.Items.Clear();
                foreach (SplitResult file in _generatedFiles)
                {
                    lstArchivos.Items.Add(file.FileName);
                }

                lblEstado.Text = string.Format(
                    "Proceso completado. Archivos generados: {0}",
                    _generatedFiles.Count);

                MessageBox.Show(
                    "Archivos generados correctamente.",
                    "Proceso terminado",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                lblEstado.Text = "Error en el proceso.";
                MessageBox.Show(
                    "Error al generar archivos: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                ToggleButtons(true);
            }
        }

        private void btnComprimirZip_Click(object sender, EventArgs e)
        {
            try
            {
                ValidarCarpetaSalida();

                string sourceFolder = txtCarpetaSalida.Text;
                string parentFolder = Directory.GetParent(sourceFolder).FullName;
                string zipName = new DirectoryInfo(sourceFolder).Name + ".zip";
                string zipPath = Path.Combine(parentFolder, zipName);

                CompressionService.CreateZip(sourceFolder, zipPath);

                lblEstado.Text = "ZIP generado correctamente.";

                MessageBox.Show(
                    "ZIP generado en:\n" + zipPath,
                    "ZIP generado",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al comprimir en ZIP: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnComprimirRar_Click(object sender, EventArgs e)
        {
            try
            {
                ValidarCarpetaSalida();

                string winRarPath = @"C:\Program Files\WinRAR\WinRAR.exe";
                if (!File.Exists(winRarPath))
                    winRarPath = @"C:\Program Files (x86)\WinRAR\WinRAR.exe";

                if (!File.Exists(winRarPath))
                    throw new Exception("No se encontró WinRAR instalado.");

                string sourceFolder = txtCarpetaSalida.Text;
                string parentFolder = Directory.GetParent(sourceFolder).FullName;
                string rarName = new DirectoryInfo(sourceFolder).Name + ".rar";
                string rarPath = Path.Combine(parentFolder, rarName);

                CompressionService.CreateRar(winRarPath, sourceFolder, rarPath);

                lblEstado.Text = "RAR generado correctamente.";

                MessageBox.Show(
                    "RAR generado en:\n" + rarPath,
                    "RAR generado",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al comprimir en RAR: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void ValidarEntradasBasicas()
        {
            if (string.IsNullOrWhiteSpace(txtRutaXml.Text))
                throw new Exception("Selecciona un archivo XML.");

            if (!File.Exists(txtRutaXml.Text))
                throw new Exception("El archivo XML no existe.");

            if (string.IsNullOrWhiteSpace(txtCarpetaSalida.Text))
                throw new Exception("Selecciona una carpeta de salida.");

            if (!Directory.Exists(txtCarpetaSalida.Text))
                Directory.CreateDirectory(txtCarpetaSalida.Text);

            if (cmbOrigen.SelectedIndex < 0)
                throw new Exception("Selecciona el origen: ENTREGAS o RECEPCIONES.");
        }

        private void ValidarCarpetaSalida()
        {
            if (string.IsNullOrWhiteSpace(txtCarpetaSalida.Text))
                throw new Exception("Selecciona una carpeta de salida.");

            if (!Directory.Exists(txtCarpetaSalida.Text))
                throw new Exception("La carpeta de salida no existe.");
        }

        private void ToggleButtons(bool enabled)
        {
            btnCargarXml.Enabled = enabled;
            btnSeleccionarSalida.Enabled = enabled;
            btnPrevisualizar.Enabled = enabled;
            btnGenerar.Enabled = enabled;
            btnComprimirZip.Enabled = enabled;
            btnComprimirRar.Enabled = enabled;
        }

        private string ObtenerValorDescendiente(XElement item, string localName)
        {
            XElement found = null;

            foreach (XElement node in item.Descendants())
            {
                if (node.Name.LocalName == localName)
                {
                    found = node;
                    break;
                }
            }

            return found == null ? string.Empty : found.Value;
        }
    }
}