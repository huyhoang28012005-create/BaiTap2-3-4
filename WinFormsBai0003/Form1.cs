namespace WinFormsBai0003
{
    public partial class FrmBai3 : Form
    {
        public FrmBai3()
        {
            InitializeComponent();
        }
        private bool IsPrime(int n)
        {
            if (n < 2) return false;
            if (n == 2) return true;
            if (n % 2 == 0) return false;
            int limit = (int)Math.Sqrt(n);
            for (int i = 3; i <= limit; i += 2)
                if (n % i == 0) return false;
            return true;
        }
        private void FrmBai3_Load(object sender, EventArgs e)
        {
            txtSo.Clear();
            cboSo.Items.Clear();
            lstTinh.Items.Clear();
            txtSo.Focus();
        }
        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void lblNhap_Click(object sender, EventArgs e)
        {

        }
        private void lstTinh_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnTong_Click(object sender, EventArgs e)
        {
            if (lstTinh.Items.Count == 0)
            {
                MessageBox.Show("Chưa có ước số. Vui lòng chọn số trong ComboBox.", "Thông báo",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int tong = 0;
            foreach (var item in lstTinh.Items)
                tong += int.Parse(item.ToString());

            MessageBox.Show("Tổng các ước số = " + tong, "Kết quả",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            DialogResult dr = MessageBox.Show("Bạn có chắc muốn thoát?", "Xác nhận",
                                              MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dr == DialogResult.Yes)
                Application.Exit();
        }

        private void txtSo_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            string text = txtSo.Text.Trim();
            if (!int.TryParse(text, out int so) || so < 1)
            {
                MessageBox.Show("Vui lòng nhập số nguyên dương (>=1).", "Lỗi nhập",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSo.SelectAll();
                txtSo.Focus();
                return;
            }

            string sSo = so.ToString();
            if (cboSo.Items.Contains(sSo))
            {
                MessageBox.Show("Số này đã tồn tại trong danh sách.", "Thông báo",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtSo.Clear();
                txtSo.Focus();
                return;
            }

            cboSo.Items.Add(sSo);
            cboSo.SelectedItem = sSo; // chọn số vừa thêm
            txtSo.Clear();
            txtSo.Focus();
        }

        private void cboSo_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            lstTinh.Items.Clear();
            if (cboSo.SelectedItem == null) return;
            int so = int.Parse(cboSo.SelectedItem.ToString());

            for (int i = 1; i <= so; i++)
            {
                if (so % i == 0)
                    lstTinh.Items.Add(i);
            }
        }

        private void btnChan_Click(object sender, EventArgs e)
        {
            if (lstTinh.Items.Count == 0)
            {
                MessageBox.Show("Chưa có ước số. Vui lòng chọn số trong ComboBox.", "Thông báo",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int dem = 0;
            foreach (var item in lstTinh.Items)
            {
                int v = int.Parse(item.ToString());
                if (v % 2 == 0) dem++;
            }

            MessageBox.Show("Số lượng ước số chẵn = " + dem, "Kết quả",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void InitializeComponent()
        {
            groupBox1 = new GroupBox();
            txtSo = new TextBox();
            btnCapNhat = new Button();
            cboSo = new ComboBox();
            lstTinh = new ListBox();
            groupBox2 = new GroupBox();
            btnTong = new Button();
            btnChan = new Button();
            btnNguyenTo = new Button();
            btnThoat = new Button();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(cboSo);
            groupBox1.Controls.Add(btnCapNhat);
            groupBox1.Controls.Add(txtSo);
            groupBox1.Location = new Point(33, 22);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(348, 150);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Nhập Số";
            // 
            // txtSo
            // 
            txtSo.Location = new Point(25, 40);
            txtSo.Name = "txtSo";
            txtSo.Size = new Size(150, 33);
            txtSo.TabIndex = 0;
            // 
            // btnCapNhat
            // 
            btnCapNhat.Location = new Point(200, 40);
            btnCapNhat.Name = "btnCapNhat";
            btnCapNhat.Size = new Size(112, 34);
            btnCapNhat.TabIndex = 1;
            btnCapNhat.Text = "Cập Nhật";
            btnCapNhat.UseVisualStyleBackColor = true;
            btnCapNhat.Click += btnCapNhat_Click_1;
            // 
            // cboSo
            // 
            cboSo.DropDownStyle = ComboBoxStyle.DropDownList;
            cboSo.FormattingEnabled = true;
            cboSo.Location = new Point(25, 93);
            cboSo.Name = "cboSo";
            cboSo.Size = new Size(287, 33);
            cboSo.TabIndex = 2;
            // 
            // lstTinh
            // 
            lstTinh.FormattingEnabled = true;
            lstTinh.ItemHeight = 25;
            lstTinh.Location = new Point(21, 40);
            lstTinh.Name = "lstTinh";
            lstTinh.Size = new Size(180, 104);
            lstTinh.TabIndex = 3;
            lstTinh.SelectedIndexChanged += lstTinh_SelectedIndexChanged_1;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(lstTinh);
            groupBox2.Location = new Point(409, 22);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(228, 150);
            groupBox2.TabIndex = 2;
            groupBox2.TabStop = false;
            groupBox2.Text = "Danh sách các ước số";
            // 
            // btnTong
            // 
            btnTong.Location = new Point(409, 194);
            btnTong.Name = "btnTong";
            btnTong.Size = new Size(228, 34);
            btnTong.TabIndex = 3;
            btnTong.Text = "Tổng các ước số";
            btnTong.UseVisualStyleBackColor = true;
            btnTong.Click += button1_Click;
            // 
            // btnChan
            // 
            btnChan.Location = new Point(409, 247);
            btnChan.Name = "btnChan";
            btnChan.Size = new Size(228, 34);
            btnChan.TabIndex = 4;
            btnChan.Text = "Số lượng ước số chẵn";
            btnChan.UseVisualStyleBackColor = true;
            // 
            // btnNguyenTo
            // 
            btnNguyenTo.Location = new Point(409, 299);
            btnNguyenTo.Name = "btnNguyenTo";
            btnNguyenTo.Size = new Size(228, 34);
            btnNguyenTo.TabIndex = 5;
            btnNguyenTo.Text = "Số lượng ước số nguyên tố";
            btnNguyenTo.UseVisualStyleBackColor = true;
            // 
            // btnThoat
            // 
            btnThoat.Location = new Point(269, 299);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(112, 34);
            btnThoat.TabIndex = 6;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = true;
            // 
            // FrmBai3
            // 
            AcceptButton = btnCapNhat;
            ClientSize = new Size(672, 355);
            Controls.Add(btnThoat);
            Controls.Add(btnNguyenTo);
            Controls.Add(btnChan);
            Controls.Add(btnTong);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Font = new Font("Times New Roman", 11F);
            Name = "FrmBai3";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Combobox";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            ResumeLayout(false);

        }

        private void btnNguyenTo_Click(object sender, EventArgs e)
        {
            if (lstTinh.Items.Count == 0)
            {
                MessageBox.Show("Chưa có ước số. Vui lòng chọn số trong ComboBox.", "Thông báo",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int dem = 0;
            foreach (var item in lstTinh.Items)
            {
                int v = int.Parse(item.ToString());
                if (IsPrime(v)) dem++;
            }

            MessageBox.Show("Số lượng ước số nguyên tố = " + dem, "Kết quả",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnCapNhat_Click_1(object sender, EventArgs e)
        {

        }

        private void lstTinh_SelectedIndexChanged_1(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private GroupBox groupBox1;
        private ComboBox cboSo;
        private Button btnCapNhat;
        private ListBox lstTinh;
        private GroupBox groupBox2;
        private Button btnTong;
        private Button btnChan;
        private Button btnNguyenTo;
        private Button btnThoat;
        private TextBox txtSo;
    }
}
