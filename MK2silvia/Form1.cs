namespace MK2silvia
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                double saldoAwal = Convert.ToDouble(txtsaldoawal.Text);
                double jumlahUang = Convert.ToDouble(txtjumlahuang.Text);

                if (jumlahUang > saldoAwal)
                {
                    MessageBox.Show("Saldo tidak mencukupi!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    double saldoAkhir = saldoAwal - jumlahUang;
                    txtsaldoakhir.Text = saldoAkhir.ToString();
                }

            }
            catch
            {
                MessageBox.Show("Masukkan angka yang valid!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        private void btnsetor_Click_1(object sender, EventArgs e)
        {
            try
            {
                double saldoAwal = Convert.ToDouble(txtsaldoawal.Text);
                double jumlahUang = Convert.ToDouble(txtjumlahuang.Text);

                double saldoAkhir = saldoAwal + jumlahUang;
                txtsaldoakhir.Text = saldoAkhir.ToString();
            }
            catch
            {
                MessageBox.Show("Masukkan angka yang valid!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnreset_Click(object sender, EventArgs e)
        {
            txtsaldoawal.Clear();
            txtjumlahuang.Clear();
            txtsaldoakhir.Clear();
        }

        private void txtsaldoakhir_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
    


   

