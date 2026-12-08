namespace Buoi3_B2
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
            lblHoTen = new Label();
            label2 = new Label();
            label3 = new Label();
            btnHo = new Button();
            btnTen = new Button();
            btnHoTen = new Button();
            btnThoat = new Button();
            txtHo = new TextBox();
            txtTen = new TextBox();
            SuspendLayout();
            // 
            // lblHoTen
            // 
            lblHoTen.BackColor = SystemColors.ActiveCaption;
            lblHoTen.ForeColor = SystemColors.Control;
            lblHoTen.Location = new Point(0, 0);
            lblHoTen.Name = "lblHoTen";
            lblHoTen.Size = new Size(904, 59);
            lblHoTen.TabIndex = 0;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(142, 70);
            label2.Name = "label2";
            label2.Size = new Size(43, 15);
            label2.TabIndex = 1;
            label2.Text = "Họ Lót";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(142, 116);
            label3.Name = "label3";
            label3.Size = new Size(26, 15);
            label3.TabIndex = 2;
            label3.Text = "Tên";
            // 
            // btnHo
            // 
            btnHo.Location = new Point(182, 185);
            btnHo.Name = "btnHo";
            btnHo.Size = new Size(75, 23);
            btnHo.TabIndex = 3;
            btnHo.Text = "Họ Lót";
            btnHo.UseVisualStyleBackColor = true;
            btnHo.Click += btnHo_Click;
            // 
            // btnTen
            // 
            btnTen.Location = new Point(360, 185);
            btnTen.Name = "btnTen";
            btnTen.Size = new Size(75, 23);
            btnTen.TabIndex = 4;
            btnTen.Text = "Tên";
            btnTen.UseVisualStyleBackColor = true;
            btnTen.Click += btnTen_Click;
            // 
            // btnHoTen
            // 
            btnHoTen.Location = new Point(535, 185);
            btnHoTen.Name = "btnHoTen";
            btnTen.Size = new Size(75, 23);
            btnHoTen.TabIndex = 5;
            btnHoTen.Text = "Họ và Tên";
            btnHoTen.UseVisualStyleBackColor = true;
            btnHoTen.Click += btnHoTen_Click;
            // 
            // btnThoat
            // 
            btnThoat.Location = new Point(317, 244);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(164, 23);
            btnThoat.TabIndex = 6;
            btnThoat.Text = "Thoát Chương Trình";
            btnThoat.UseVisualStyleBackColor = true;
            btnThoat.Click += btnThoat_Click;
            // 
            // txtHo
            // 
            txtHo.Location = new Point(250, 62);
            txtHo.Name = "txtHo";
            txtHo.Size = new Size(323, 23);
            txtHo.TabIndex = 7;
            // 
            // txtTen
            // 
            txtTen.Location = new Point(250, 108);
            txtTen.Name = "txtTen";
            txtTen.Size = new Size(323, 23);
            txtTen.TabIndex = 8;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(851, 510);
            Controls.Add(txtTen);
            Controls.Add(txtHo);
            Controls.Add(btnThoat);
            Controls.Add(btnHoTen);
            Controls.Add(btnTen);
            Controls.Add(btnHo);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(lblHoTen);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblHoTen;
        private Label label2;
        private Label label3;
        private Button btnHo;
        private Button btnTen;
        private Button btnHoTen;
        private Button btnThoat;
        private TextBox txtHo;
        private TextBox txtTen;
    }
}