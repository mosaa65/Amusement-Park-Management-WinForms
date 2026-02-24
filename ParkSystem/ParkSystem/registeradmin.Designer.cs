namespace ParkSystem
{
    partial class registeradmin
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
            button2 = new Button();
            nameadmin = new TextBox();
            usernameadmin = new TextBox();
            passowrd = new TextBox();
            role = new TextBox();
            button4 = new Button();
            button1 = new Button();
            button3 = new Button();
            button5 = new Button();
            button9 = new Button();
            SuspendLayout();
            // 
            // button2
            // 
            button2.Image = Properties.Resources._17;
            button2.Location = new Point(559, 53);
            button2.Name = "button2";
            button2.Size = new Size(200, 50);
            button2.TabIndex = 29;
            button2.UseVisualStyleBackColor = true;
            // 
            // nameadmin
            // 
            nameadmin.ForeColor = SystemColors.InactiveCaptionText;
            nameadmin.Location = new Point(82, 53);
            nameadmin.Multiline = true;
            nameadmin.Name = "nameadmin";
            nameadmin.PlaceholderText = "الافعوانية";
            nameadmin.Size = new Size(471, 50);
            nameadmin.TabIndex = 27;
            nameadmin.TextAlign = HorizontalAlignment.Center;
            nameadmin.TextChanged += name_TextChanged;
            // 
            // usernameadmin
            // 
            usernameadmin.Location = new Point(82, 117);
            usernameadmin.Multiline = true;
            usernameadmin.Name = "usernameadmin";
            usernameadmin.PlaceholderText = "مغامرات";
            usernameadmin.Size = new Size(471, 50);
            usernameadmin.TabIndex = 26;
            usernameadmin.TextAlign = HorizontalAlignment.Center;
            // 
            // passowrd
            // 
            passowrd.Location = new Point(82, 173);
            passowrd.Multiline = true;
            passowrd.Name = "passowrd";
            passowrd.PlaceholderText = "20.00";
            passowrd.Size = new Size(471, 50);
            passowrd.TabIndex = 25;
            passowrd.TextAlign = HorizontalAlignment.Center;
            // 
            // role
            // 
            role.Location = new Point(82, 237);
            role.Multiline = true;
            role.Name = "role";
            role.PlaceholderText = "10+";
            role.Size = new Size(471, 50);
            role.TabIndex = 24;
            role.TextAlign = HorizontalAlignment.Center;
            // 
            // button4
            // 
            button4.AutoSize = true;
            button4.Image = Properties.Resources.اسم_المستخدم;
            button4.Location = new Point(328, 293);
            button4.Name = "button4";
            button4.Size = new Size(206, 58);
            button4.TabIndex = 32;
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // button1
            // 
            button1.Image = Properties.Resources._24;
            button1.Location = new Point(559, 117);
            button1.Name = "button1";
            button1.Size = new Size(200, 50);
            button1.TabIndex = 33;
            button1.UseVisualStyleBackColor = true;
            // 
            // button3
            // 
            button3.Image = Properties.Resources._33;
            button3.Location = new Point(559, 173);
            button3.Name = "button3";
            button3.Size = new Size(200, 50);
            button3.TabIndex = 34;
            button3.UseVisualStyleBackColor = true;
            // 
            // button5
            // 
            button5.Image = Properties.Resources._44;
            button5.Location = new Point(559, 237);
            button5.Name = "button5";
            button5.Size = new Size(200, 50);
            button5.TabIndex = 35;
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
            // registeradmin
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(837, 400);
            Controls.Add(button9);
            Controls.Add(button5);
            Controls.Add(button3);
            Controls.Add(button1);
            Controls.Add(button4);
            Controls.Add(button2);
            Controls.Add(nameadmin);
            Controls.Add(usernameadmin);
            Controls.Add(passowrd);
            Controls.Add(role);
            Name = "registeradmin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "registeradmin";
            Load += registeradmin_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button button2;
        private TextBox nameadmin;
        protected TextBox usernameadmin;
        private TextBox passowrd;
        private TextBox role;
        private Button button4;
        private Button button1;
        private Button button3;
        private Button button5;
        private Button button9;
    }
}