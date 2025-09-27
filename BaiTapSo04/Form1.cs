namespace BaiTapSo04
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
        private bool KiemTraNhap(out double a, out double b)
        {
            a = 0; b = 0;

            if (!double.TryParse(txtSo1.Text.Trim(), out a))
            {
                MessageBox.Show("S? 1 không h?p l?!", "L?i",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSo1.Focus();
                return false;
            }

            if (!double.TryParse(txtSo2.Text.Trim(), out b))
            {
                MessageBox.Show("S? 2 không h?p l?!", "L?i",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSo2.Focus();
                return false;
            }

            return true;
        }

        private void radCong_CheckedChanged(object sender, EventArgs e)
        {
            if (radCong.Checked && KiemTraNhap(out double a, out double b))
                txtKQ.Text = (a + b).ToString();
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void radNhan_CheckedChanged(object sender, EventArgs e)
        {
            if (radNhan.Checked && KiemTraNhap(out double a, out double b))
                txtKQ.Text = (a * b).ToString();
        }

        private void radioButton4_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void radTru_CheckedChanged(object sender, EventArgs e)
        {
            if (radTru.Checked && KiemTraNhap(out double a, out double b))
                txtKQ.Text = (a - b).ToString();
        }

        private void radioButton1_CheckedChanged_1(object sender, EventArgs e)
        {

        }

        private void radioButton1_CheckedChanged_2(object sender, EventArgs e)//Chia
        {
            if (radioButton1.Checked && KiemTraNhap(out double a, out double b))
            {
                if (b == 0)
                {
                    MessageBox.Show("Không th? chia cho 0!", "L?i",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtSo2.Focus();
                    return;
                }
                txtKQ.Text = (a / b).ToString();
            }
        }
        private void FrmBai4_Load(object sender, EventArgs e)
        {
            txtSo1.Clear();
            txtSo2.Clear();
            txtKQ.Clear();
            radCong.Checked = false;
            radTru.Checked = false;
            radNhan.Checked = false;
            radioButton1.Checked = false;//Chia
            txtSo1.Focus();
        }
    }
}
