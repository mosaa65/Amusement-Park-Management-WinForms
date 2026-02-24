namespace ParkSystem
{
    partial class adminstarator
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
            usernamead = new TextBox();
            password = new TextBox();
            button1 = new Button();
            button4 = new Button();
            button5 = new Button();
            button9 = new Button();
            button2 = new Button();
            SuspendLayout();
            // 
            // usernamead
            // 
            usernamead.ForeColor = SystemColors.InactiveCaptionText;
            usernamead.Location = new Point(84, 82);
            usernamead.Multiline = true;
            usernamead.Name = "usernamead";
            usernamead.PlaceholderText = "UserName";
            usernamead.Size = new Size(398, 50);
            usernamead.TabIndex = 32;
            usernamead.TextAlign = HorizontalAlignment.Center;
            // 
            // password
            // 
            password.Location = new Point(84, 138);
            password.Multiline = true;
            password.Name = "password";
            password.PlaceholderText = "Password";
            password.Size = new Size(398, 50);
            password.TabIndex = 31;
            password.TextAlign = HorizontalAlignment.Center;
            // 
            // button1
            // 
            button1.AutoSize = true;
            button1.Image = Properties.Resources.اسم_المستخدم__1_;
            button1.Location = new Point(426, 203);
            button1.Name = "button1";
            button1.Size = new Size(206, 58);
            button1.TabIndex = 35;
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button4
            // 
            button4.Image = Properties.Resources._33;
            button4.Location = new Point(488, 138);
            button4.Name = "button4";
            button4.Size = new Size(200, 50);
            button4.TabIndex = 37;
            button4.UseVisualStyleBackColor = true;
            // 
            // button5
            // 
            button5.Image = Properties.Resources._24;
            button5.Location = new Point(488, 82);
            button5.Name = "button5";
            button5.Size = new Size(200, 50);
            button5.TabIndex = 36;
            button5.UseVisualStyleBackColor = true;
            // 
            // button9
            // 
            button9.Image = Properties.Resources.Untitled_design__2_;
            button9.Location = new Point(12, 12);
            button9.Name = "button9";
            button9.Size = new Size(40, 40);
            button9.TabIndex = 47;
            button9.UseVisualStyleBackColor = true;
            button9.Click += button9_Click;
            // 
            // button2
            // 
            button2.AutoSize = true;
            button2.Image = Properties.Resources.اسم_المستخدم__2_;
            button2.Location = new Point(162, 203);
            button2.Name = "button2";
            button2.Size = new Size(206, 58);
            button2.TabIndex = 48;
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // adminstarator
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 331);
            Controls.Add(button2);
            Controls.Add(button9);
            Controls.Add(button4);
            Controls.Add(button5);
            Controls.Add(button1);
            Controls.Add(usernamead);
            Controls.Add(password);
            Name = "adminstarator";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "adminstarator";
            Load += adminstarator_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private TextBox usernamead;
        protected TextBox password;
        private Button button1;
        private Button button4;
        private Button button5;
        private Button button9;
        private Button button2;
    }
}