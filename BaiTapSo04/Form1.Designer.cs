namespace BaiTapSo04
{
    partial class Form1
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
            radChia = new GroupBox();
            radTru = new RadioButton();
            radNhan = new RadioButton();
            radCong = new RadioButton();
            label1 = new Label();
            label2 = new Label();
            txtSo1 = new TextBox();
            txtSo2 = new TextBox();
            txtKQ = new TextBox();
            label3 = new Label();
            radioButton1 = new RadioButton();
            radChia.SuspendLayout();
            SuspendLayout();
            // 
            // radChia
            // 
            radChia.Controls.Add(radioButton1);
            radChia.Controls.Add(radTru);
            radChia.Controls.Add(radNhan);
            radChia.Controls.Add(radCong);
            radChia.Location = new Point(50, 137);
            radChia.Name = "radChia";
            radChia.Size = new Size(560, 150);
            radChia.TabIndex = 3;
            radChia.TabStop = false;
            radChia.Text = "Phép Tính";
            // 
            // radTru
            // 
            radTru.AutoSize = true;
            radTru.Location = new Point(156, 64);
            radTru.Name = "radTru";
            radTru.Size = new Size(61, 29);
            radTru.TabIndex = 3;
            radTru.TabStop = true;
            radTru.Text = "Trừ";
            radTru.UseVisualStyleBackColor = true;
            radTru.CheckedChanged += radTru_CheckedChanged;
            // 
            // radNhan
            // 
            radNhan.AutoSize = true;
            radNhan.Location = new Point(268, 64);
            radNhan.Name = "radNhan";
            radNhan.Size = new Size(79, 29);
            radNhan.TabIndex = 2;
            radNhan.TabStop = true;
            radNhan.Text = "Nhân";
            radNhan.UseVisualStyleBackColor = true;
            radNhan.CheckedChanged += radNhan_CheckedChanged;
            // 
            // radCong
            // 
            radCong.AutoSize = true;
            radCong.Location = new Point(44, 64);
            radCong.Name = "radCong";
            radCong.Size = new Size(80, 29);
            radCong.TabIndex = 0;
            radCong.TabStop = true;
            radCong.Text = "Cộng";
            radCong.UseVisualStyleBackColor = true;
            radCong.CheckedChanged += radCong_CheckedChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(64, 28);
            label1.Name = "label1";
            label1.Size = new Size(48, 25);
            label1.TabIndex = 4;
            label1.Text = "Số 1";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(64, 84);
            label2.Name = "label2";
            label2.Size = new Size(48, 25);
            label2.TabIndex = 5;
            label2.Text = "Số 2";
            // 
            // txtSo1
            // 
            txtSo1.Location = new Point(136, 25);
            txtSo1.Name = "txtSo1";
            txtSo1.Size = new Size(474, 31);
            txtSo1.TabIndex = 6;
            // 
            // txtSo2
            // 
            txtSo2.Location = new Point(136, 78);
            txtSo2.Name = "txtSo2";
            txtSo2.Size = new Size(474, 31);
            txtSo2.TabIndex = 7;
            // 
            // txtKQ
            // 
            txtKQ.Location = new Point(136, 318);
            txtKQ.Name = "txtKQ";
            txtKQ.ReadOnly = true;
            txtKQ.Size = new Size(474, 31);
            txtKQ.TabIndex = 8;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(50, 324);
            label3.Name = "label3";
            label3.Size = new Size(72, 25);
            label3.TabIndex = 9;
            label3.Text = "Kết quả";
            label3.Click += label3_Click;
            // 
            // radioButton1
            // 
            radioButton1.AutoSize = true;
            radioButton1.Location = new Point(420, 64);
            radioButton1.Name = "radioButton1";
            radioButton1.Size = new Size(71, 29);
            radioButton1.TabIndex = 4;
            radioButton1.TabStop = true;
            radioButton1.Text = "Chia";
            radioButton1.UseVisualStyleBackColor = true;
            radioButton1.CheckedChanged += radioButton1_CheckedChanged_2;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(661, 383);
            Controls.Add(label3);
            Controls.Add(txtKQ);
            Controls.Add(txtSo2);
            Controls.Add(txtSo1);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(radChia);
            Name = "Form1";
            RightToLeft = RightToLeft.No;
            Text = "Phép Tính";
            radChia.ResumeLayout(false);
            radChia.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private GroupBox radChia;
        private RadioButton radNhan;
        private RadioButton radCong;
        private Label label1;
        private Label label2;
        private TextBox txtSo1;
        private TextBox txtSo2;
        private TextBox txtKQ;
        private Label label3;
        private RadioButton radTru;
        private RadioButton radioButton1;
    }
}
