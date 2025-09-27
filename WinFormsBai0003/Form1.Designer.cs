namespace WinFormsBai0003
{
    partial class FrmBai3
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
            groupBox1 = new GroupBox();
            cboSo = new ComboBox();
            btnCapNhat = new Button();
            txtSo = new TextBox();
            lstTinh = new ListBox();
            btnTong = new Button();
            btnChan = new Button();
            btnNguyenTo = new Button();
            btnThoat = new Button();
            groupBox2 = new GroupBox();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(cboSo);
            groupBox1.Controls.Add(btnCapNhat);
            groupBox1.Controls.Add(txtSo);
            groupBox1.Location = new Point(60, 43);
            groupBox1.Margin = new Padding(4, 3, 4, 3);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(4, 3, 4, 3);
            groupBox1.Size = new Size(396, 181);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Nhập Số";
            // 
            // cboSo
            // 
            cboSo.DropDownStyle = ComboBoxStyle.DropDownList;
            cboSo.FormattingEnabled = true;
            cboSo.Location = new Point(28, 102);
            cboSo.Name = "cboSo";
            cboSo.Size = new Size(322, 33);
            cboSo.TabIndex = 2;
            cboSo.SelectedIndexChanged += cboSo_SelectedIndexChanged_1;
            // 
            // btnCapNhat
            // 
            btnCapNhat.Location = new Point(238, 41);
            btnCapNhat.Name = "btnCapNhat";
            btnCapNhat.Size = new Size(112, 34);
            btnCapNhat.TabIndex = 1;
            btnCapNhat.Text = "Cập nhật";
            btnCapNhat.UseVisualStyleBackColor = true;
            btnCapNhat.Click += btnCapNhat_Click;
            // 
            // txtSo
            // 
            txtSo.Location = new Point(31, 41);
            txtSo.Margin = new Padding(4, 3, 4, 3);
            txtSo.Name = "txtSo";
            txtSo.Size = new Size(179, 33);
            txtSo.TabIndex = 0;
            txtSo.TextChanged += txtSo_TextChanged;
            // 
            // lstTinh
            // 
            lstTinh.FormattingEnabled = true;
            lstTinh.ItemHeight = 25;
            lstTinh.Location = new Point(24, 41);
            lstTinh.Name = "lstTinh";
            lstTinh.Size = new Size(248, 129);
            lstTinh.TabIndex = 3;
            lstTinh.SelectedIndexChanged += lstTinh_SelectedIndexChanged;
            // 
            // btnTong
            // 
            btnTong.Location = new Point(514, 249);
            btnTong.Name = "btnTong";
            btnTong.Size = new Size(300, 34);
            btnTong.TabIndex = 4;
            btnTong.Text = "Tổng các ước số";
            btnTong.UseVisualStyleBackColor = true;
            btnTong.Click += btnTong_Click;
            // 
            // btnChan
            // 
            btnChan.Location = new Point(514, 300);
            btnChan.Name = "btnChan";
            btnChan.Size = new Size(300, 34);
            btnChan.TabIndex = 5;
            btnChan.Text = "Số lượng ước số chẵn";
            btnChan.UseVisualStyleBackColor = true;
            btnChan.Click += btnChan_Click;
            // 
            // btnNguyenTo
            // 
            btnNguyenTo.Location = new Point(514, 358);
            btnNguyenTo.Name = "btnNguyenTo";
            btnNguyenTo.Size = new Size(300, 34);
            btnNguyenTo.TabIndex = 6;
            btnNguyenTo.Text = "Số lượng ước số nguyên tố";
            btnNguyenTo.UseVisualStyleBackColor = true;
            btnNguyenTo.Click += btnNguyenTo_Click;
            // 
            // btnThoat
            // 
            btnThoat.Location = new Point(344, 358);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(112, 34);
            btnThoat.TabIndex = 7;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = true;
            btnThoat.Click += btnThoat_Click;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(lstTinh);
            groupBox2.Location = new Point(514, 43);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(300, 181);
            groupBox2.TabIndex = 8;
            groupBox2.TabStop = false;
            groupBox2.Text = "Danh sách các ước số";
            // 
            // FrmBai3
            // 
            AutoScaleDimensions = new SizeF(12F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(885, 427);
            Controls.Add(groupBox2);
            Controls.Add(btnThoat);
            Controls.Add(btnNguyenTo);
            Controls.Add(btnChan);
            Controls.Add(btnTong);
            Controls.Add(groupBox1);
            Font = new Font("Times New Roman", 11F);
            Margin = new Padding(4, 3, 4, 3);
            Name = "FrmBai3";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Combobox";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private TextBox txtSo;
        private Button btnCapNhat;
        private ComboBox cboSo;
        private ListBox lstTinh;
        private Button btnTong;
        private Button btnChan;
        private Button btnNguyenTo;
        private Button btnThoat;
        private GroupBox groupBox2;
    }
}
