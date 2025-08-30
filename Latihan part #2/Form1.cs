namespace Latihan_part__2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void progressBar1_Click(object sender, EventArgs e)
        {

        }

        private void tabPage2_Click(object sender, EventArgs e)
        {

        }

        private void tabPage1_Click(object sender, EventArgs e)
        {

        }

        private void checkedListBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void toolStripProgressBar1_Click(object sender, EventArgs e)
        {

        }

        private void toolStripStatusLabel1_Click(object sender, EventArgs e)
        {

        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void splitContainer1_Panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            string datasaya = "HASIL DATA KEREN" + "\n"
                + "NIK  ==> " + nik.Text + "\n"
                + "NAMA ==> " + nama.Text + "\n"
                + "ALAM ==> " + amalat.Text;

            string gender = "KELA ==> diisi dong ah";
            if (cblaki.Checked)
                gender = "KELA ==> laki-lai";
            if (cbperempuan.Checked)
                gender = "KELA ==> perempaun";

            string hobi = "HOBI ==> ";
            List<string> daftarHobi = new List<string>();

            if (cbBasket.Checked) daftarHobi.Add("basket");
            if (cbBrekebun.Checked) daftarHobi.Add("kebun");
            if (cbBiasa.Checked) daftarHobi.Add("aku memang manusia biasa");

            if (daftarHobi.Count > 0)
            {
                hobi += string.Join(", ", daftarHobi);
            }
            else
            {
                hobi += "diisi dulu dong mas";
            }

            string kota = "";
            if (cmbKota.SelectedItem != null)
                kota += "KOTA ==> " + cmbKota.SelectedItem.ToString();
            else
                kota += "di isi dulu";

            hasil.Text = datasaya + "\n" + gender + "\n" + hobi + "\n" + kota ;

            
        }

        private void button1_Click_1(object sender, EventArgs e)
        {

        }

        private void hasil_TextChanged(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void groupBox3_Enter(object sender, EventArgs e)
        {

        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void checkBox3_CheckedChanged(object sender, EventArgs e)
        {

        }
    }
}
