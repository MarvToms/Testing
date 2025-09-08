namespace TwoTest
{
    partial class MainFomr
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
            btn1 = new Button();
            txtBox1 = new TextBox();
            txtBox2 = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label4 = new Label();
            lblOne = new Label();
            ClearBtn = new Button();
            registerBtn = new Button();
            SuspendLayout();
            // 
            // btn1
            // 
            btn1.Location = new Point(196, 224);
            btn1.Name = "btn1";
            btn1.Size = new Size(75, 23);
            btn1.TabIndex = 0;
            btn1.Text = "Login";
            btn1.UseVisualStyleBackColor = true;
            btn1.Click += button1_Click;
            // 
            // txtBox1
            // 
            txtBox1.Location = new Point(226, 83);
            txtBox1.Name = "txtBox1";
            txtBox1.Size = new Size(100, 23);
            txtBox1.TabIndex = 1;
            txtBox1.TextChanged += textBox1_TextChanged;
            // 
            // txtBox2
            // 
            txtBox2.Location = new Point(226, 150);
            txtBox2.Name = "txtBox2";
            txtBox2.Size = new Size(100, 23);
            txtBox2.TabIndex = 2;
            txtBox2.TextChanged += textBox2_TextChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(137, 86);
            label1.Name = "label1";
            label1.Size = new Size(60, 15);
            label1.TabIndex = 3;
            label1.Text = "Username";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(137, 153);
            label2.Name = "label2";
            label2.Size = new Size(57, 15);
            label2.TabIndex = 4;
            label2.Text = "Password";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.ImageAlign = ContentAlignment.BottomLeft;
            label4.Location = new Point(138, 28);
            label4.Name = "label4";
            label4.Size = new Size(188, 32);
            label4.TabIndex = 6;
            label4.Text = "Gurt Login Form";
            label4.Click += label4_Click;
            // 
            // lblOne
            // 
            lblOne.BackColor = SystemColors.ActiveBorder;
            lblOne.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblOne.Location = new Point(97, 271);
            lblOne.Name = "lblOne";
            lblOne.Size = new Size(282, 23);
            lblOne.TabIndex = 7;
            lblOne.Text = "Text Holder";
            lblOne.TextAlign = ContentAlignment.TopCenter;
            lblOne.Click += button1_Click;
            // 
            // ClearBtn
            // 
            ClearBtn.Location = new Point(115, 224);
            ClearBtn.Name = "ClearBtn";
            ClearBtn.Size = new Size(75, 23);
            ClearBtn.TabIndex = 9;
            ClearBtn.Text = "Clear";
            ClearBtn.UseVisualStyleBackColor = true;
            ClearBtn.Click += ClearBtn_Click;
            // 
            // registerBtn
            // 
            registerBtn.Location = new Point(277, 224);
            registerBtn.Name = "registerBtn";
            registerBtn.Size = new Size(75, 23);
            registerBtn.TabIndex = 12;
            registerBtn.Text = "Register";
            registerBtn.UseVisualStyleBackColor = true;
            registerBtn.Click += button1_Click_1;
            // 
            // MainFomr
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(453, 365);
            Controls.Add(registerBtn);
            Controls.Add(ClearBtn);
            Controls.Add(lblOne);
            Controls.Add(label4);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtBox2);
            Controls.Add(txtBox1);
            Controls.Add(btn1);
            Name = "MainFomr";
            Text = "TestLogin";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btn1;
        private TextBox txtBox1;
        private TextBox txtBox2;
        private Label label1;
        private Label label2;
        private Label label4;
        private Label lblOne;
        private Button ClearBtn;
        private Button registerBtn;
    }
}
