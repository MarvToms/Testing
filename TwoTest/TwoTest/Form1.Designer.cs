namespace TwoTest
{
    partial class registerForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            ClearBtn = new Button();
            label4 = new Label();
            label2 = new Label();
            label1 = new Label();
            regUser = new TextBox();
            regPass = new TextBox();
            regBtn1 = new Button();
            SuspendLayout();
            // 
            // ClearBtn
            // 
            ClearBtn.Location = new Point(217, 240);
            ClearBtn.Name = "ClearBtn";
            ClearBtn.Size = new Size(75, 23);
            ClearBtn.TabIndex = 16;
            ClearBtn.Text = "Clear";
            ClearBtn.UseVisualStyleBackColor = true;
            ClearBtn.Click += ClearBtn_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.ImageAlign = ContentAlignment.BottomLeft;
            label4.Location = new Point(196, 66);
            label4.Name = "label4";
            label4.Size = new Size(214, 32);
            label4.TabIndex = 15;
            label4.Text = "Gurt Register Form";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(209, 192);
            label2.Name = "label2";
            label2.Size = new Size(57, 15);
            label2.TabIndex = 14;
            label2.Text = "Password";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(209, 125);
            label1.Name = "label1";
            label1.Size = new Size(60, 15);
            label1.TabIndex = 13;
            label1.Text = "Username";
            // 
            // regUser
            // 
            regUser.Location = new Point(284, 122);
            regUser.Name = "regUser";
            regUser.Size = new Size(100, 23);
            regUser.TabIndex = 12;
            // 
            // regPass
            // 
            regPass.Location = new Point(284, 189);
            regPass.Name = "regPass";
            regPass.Size = new Size(100, 23);
            regPass.TabIndex = 11;
            // 
            // regBtn1
            // 
            regBtn1.Location = new Point(309, 240);
            regBtn1.Name = "regBtn1";
            regBtn1.Size = new Size(75, 23);
            regBtn1.TabIndex = 10;
            regBtn1.Text = "Register";
            regBtn1.UseVisualStyleBackColor = true;
            regBtn1.Click += regBtn1_Click;
            // 
            // registerForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(647, 450);
            Controls.Add(ClearBtn);
            Controls.Add(label4);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(regUser);
            Controls.Add(regPass);
            Controls.Add(regBtn1);
            Name = "registerForm";
            Text = "RegisterForm";
            Load += registerForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button ClearBtn;
        private Label label4;
        private Label label2;
        private Label label1;
        private TextBox regUser;
        private TextBox regPass;
        private Button regBtn1;
    }
}