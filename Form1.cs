using System;
using System.Windows.Forms;

namespace KalkulatorVers1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnTambah_Click(object sender, EventArgs e)
        {
            double angka1 = Convert.ToDouble(txtAngkaPertama.Text);
            double angka2 = Convert.ToDouble(txtAngkaKedua.Text);
            txtHasil.Text = (angka1 + angka2).ToString();
        }

        private void btnKurang_Click(object sender, EventArgs e)
        {
            double angka1 = Convert.ToDouble(txtAngkaPertama.Text);
            double angka2 = Convert.ToDouble(txtAngkaKedua.Text);
            txtHasil.Text = (angka1 - angka2).ToString();
        }

        private void btnKali_Click(object sender, EventArgs e)
        {
            double angka1 = Convert.ToDouble(txtAngkaPertama.Text);
            double angka2 = Convert.ToDouble(txtAngkaKedua.Text);
            txtHasil.Text = (angka1 * angka2).ToString();
        }

        private void btnBagi_Click(object sender, EventArgs e)
        {
            double angka1 = Convert.ToDouble(txtAngkaPertama.Text);
            double angka2 = Convert.ToDouble(txtAngkaKedua.Text);

            if (angka2 == 0)
            {
                MessageBox.Show("Tidak bisa dibagi dengan nol!");
                return;
            }

            txtHasil.Text = (angka1 / angka2).ToString();
        }
    }
}
