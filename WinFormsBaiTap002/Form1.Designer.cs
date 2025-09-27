namespace WinFormsBaiTap002
{
    partial class FrmBai2
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            linkLabel1 = new LinkLabel();
            txtHoTen = new TextBox();
            btnXoa = new Button();
            btnDung = new Button();
            rad1 = new RadioButton();
            groupBox1 = new GroupBox();
            rad2 = new RadioButton();
            btnKQ = new Button();
            txtKQ = new TextBox();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // linkLabel1
            // 
            linkLabel1.AutoSize = true;
            linkLabel1.LinkColor = Color.Black;
            linkLabel1.Location = new Point(83, 41);
            linkLabel1.Margin = new Padding(4, 0, 4, 0);
            linkLabel1.Name = "linkLabel1";
            linkLabel1.RightToLeft = RightToLeft.No;
            linkLabel1.Size = new Size(171, 27);
            linkLabel1.TabIndex = 0;
            linkLabel1.TabStop = true;
            linkLabel1.Text = "Nhập Họ và Tên";
            linkLabel1.UseWaitCursor = true;
            // 
            // txtHoTen
            // 
            txtHoTen.Location = new Point(285, 35);
            txtHoTen.Margin = new Padding(4, 3, 4, 3);
            txtHoTen.Name = "txtHoTen";
            txtHoTen.Size = new Size(553, 35);
            txtHoTen.TabIndex = 1;
            // 
            // btnXoa
            // 
            btnXoa.Location = new Point(722, 119);
            btnXoa.Margin = new Padding(4, 3, 4, 3);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(116, 150);
            btnXoa.TabIndex = 2;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnDung
            // 
            btnDung.Location = new Point(722, 298);
            btnDung.Margin = new Padding(4, 3, 4, 3);
            btnDung.Name = "btnDung";
            btnDung.Size = new Size(116, 37);
            btnDung.TabIndex = 3;
            btnDung.Text = "Dừng";
            btnDung.UseVisualStyleBackColor = true;
            btnDung.Click += btnDung_Click;
            // 
            // rad1
            // 
            rad1.AutoSize = true;
            rad1.Checked = true;
            rad1.Location = new Point(24, 45);
            rad1.Margin = new Padding(4, 3, 4, 3);
            rad1.Name = "rad1";
            rad1.Size = new Size(147, 31);
            rad1.TabIndex = 4;
            rad1.TabStop = true;
            rad1.Text = "chữ thường";
            rad1.UseVisualStyleBackColor = true;
            rad1.CheckedChanged += radioButton1_CheckedChanged;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(rad2);
            groupBox1.Controls.Add(rad1);
            groupBox1.Location = new Point(83, 119);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(620, 150);
            groupBox1.TabIndex = 5;
            groupBox1.TabStop = false;
            groupBox1.Text = "Chọn kiểu chữ";
            // 
            // rad2
            // 
            rad2.AutoSize = true;
            rad2.Location = new Point(24, 92);
            rad2.Name = "rad2";
            rad2.Size = new Size(177, 31);
            rad2.TabIndex = 5;
            rad2.TabStop = true;
            rad2.Text = "CHỮ IN HOA";
            rad2.UseVisualStyleBackColor = true;
            // 
            // btnKQ
            // 
            btnKQ.Location = new Point(83, 298);
            btnKQ.Name = "btnKQ";
            btnKQ.Size = new Size(112, 34);
            btnKQ.TabIndex = 6;
            btnKQ.Text = "Kết Quả";
            btnKQ.UseVisualStyleBackColor = true;
            btnKQ.Click += btnKQ_Click;
            // 
            // txtKQ
            // 
            txtKQ.Location = new Point(213, 297);
            txtKQ.Name = "txtKQ";
            txtKQ.ReadOnly = true;
            txtKQ.Size = new Size(490, 35);
            txtKQ.TabIndex = 7;
            // 
            // FrmBai2
            // 
            AutoScaleDimensions = new SizeF(13F, 27F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            ClientSize = new Size(918, 374);
            Controls.Add(txtKQ);
            Controls.Add(btnKQ);
            Controls.Add(groupBox1);
            Controls.Add(btnDung);
            Controls.Add(btnXoa);
            Controls.Add(txtHoTen);
            Controls.Add(linkLabel1);
            Font = new Font("Times New Roman", 12F);
            Margin = new Padding(4, 3, 4, 3);
            Name = "FrmBai2";
            Text = "Đổi Kiểu Chữ";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private LinkLabel linkLabel1;
        private TextBox txtHoTen;
        private Button btnXoa;
        private Button btnDung;
        private RadioButton rad1;
        private GroupBox groupBox1;
        private RadioButton rad2;
        private Button btnKQ;
        private TextBox txtKQ;
    }
}
