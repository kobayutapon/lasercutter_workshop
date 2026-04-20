
using System;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;

namespace EpilogLaser_WorkShop
{
    public partial class MainForm : Form
    {

        string jobFolder = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "\\EpilogJobs";

        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            foreach (string p in PrinterSettings.InstalledPrinters)
                CutterSelectComboBox.Items.Add(p);
            if (CutterSelectComboBox.Items.Count > 0)
                CutterSelectComboBox.SelectedIndex = 0;

            if (!Directory.Exists(jobFolder))
                Directory.CreateDirectory(jobFolder);

            ReloadJobs();

            PreviewPictureBox.SizeMode = PictureBoxSizeMode.StretchImage;
            PreviewPictureBox.Image = Properties.Resources.no_image;

        }


        void ReloadJobs()
        {
            CutDatalistBox.Items.Clear();
            foreach (var dir in Directory.GetDirectories(jobFolder))
                CutDatalistBox.Items.Add(Path.GetFileName(dir));
        }

        private void CutDatalistBox_SelectedIndexChanged(object sender, EventArgs e)
        {

            string dir = Path.Combine(jobFolder, CutDatalistBox.SelectedItem.ToString());
            string preview_img = Path.Combine(dir, "cut.png");

            PreviewPictureBox.Image = Image.FromFile(preview_img);

        }

        private void PrintButton_Click(object sender, EventArgs e)
        {
            if (CutDatalistBox.SelectedItem == null) return;
            if (CutterSelectComboBox.SelectedItem == null) return;

            string dir = "";
            string emf = "";

            if (CutDatalistBox.SelectedItems != null)
            {
                dir = Path.Combine(jobFolder, CutDatalistBox.SelectedItem.ToString());
                emf = Path.Combine(dir, "cut.emf");
            }

            if (!File.Exists( emf ))
            {
                MessageBox.Show("cut.emf Ç™å©Ç¬Ç©ÇËÇ‹ÇπÇÒ");
                return;
            }

            if (MessageBox.Show("àÛç¸ämîF", "àÛç¸ÇµÇ‹Ç∑Ç©ÅH",
                MessageBoxButtons.OKCancel) == DialogResult.OK)
            {
                PrintHelperGdi.PrintEmfViaGdi(CutterSelectComboBox.SelectedItem.ToString(), emf, placeAtTopLeft: false);
            }

        }
    }
}
