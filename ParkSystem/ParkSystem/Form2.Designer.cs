namespace ParkSystem
{
    partial class Form2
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
            txtName = new TextBox();
            txtPhoneNumber = new TextBox();
            txtAge = new TextBox();
            txtAddress = new TextBox();
            txtChildAge = new TextBox();
            txtChildName = new TextBox();
            chkHasChildren = new CheckBox();
            panel1 = new Panel();
            button1 = new Button();
            button5 = new Button();
            button10 = new Button();
            button17 = new Button();
            button12 = new Button();
            txtChildBalance = new TextBox();
            cmbGuardianRelationship = new ComboBox();
            pictureBox2 = new PictureBox();
            pictureBox3 = new PictureBox();
            txtBalance = new TextBox();
            pictureBox1 = new PictureBox();
            textBox1 = new TextBox();
            resultPictureBox = new PictureBox();
            button3 = new Button();
            button4 = new Button();
            btnRegister = new Button();
            button6 = new Button();
            button7 = new Button();
            button8 = new Button();
            button2 = new Button();
            button9 = new Button();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)resultPictureBox).BeginInit();
            SuspendLayout();
            // 
            // txtName
            // 
            txtName.Location = new Point(189, 19);
            txtName.Name = "txtName";
            txtName.Size = new Size(402, 27);
            txtName.TabIndex = 0;
            // 
            // txtPhoneNumber
            // 
            txtPhoneNumber.Location = new Point(404, 62);
            txtPhoneNumber.Name = "txtPhoneNumber";
            txtPhoneNumber.Size = new Size(187, 27);
            txtPhoneNumber.TabIndex = 2;
            // 
            // txtAge
            // 
            txtAge.Location = new Point(404, 163);
            txtAge.Name = "txtAge";
            txtAge.Size = new Size(187, 27);
            txtAge.TabIndex = 3;
            // 
            // txtAddress
            // 
            txtAddress.Location = new Point(404, 108);
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(187, 27);
            txtAddress.TabIndex = 4;
            // 
            // txtChildAge
            // 
            txtChildAge.Location = new Point(392, 65);
            txtChildAge.Name = "txtChildAge";
            txtChildAge.Size = new Size(184, 27);
            txtChildAge.TabIndex = 14;
            // 
            // txtChildName
            // 
            txtChildName.Location = new Point(15, 19);
            txtChildName.Name = "txtChildName";
            txtChildName.Size = new Size(550, 27);
            txtChildName.TabIndex = 13;
            // 
            // chkHasChildren
            // 
            chkHasChildren.AutoSize = true;
            chkHasChildren.Image = Properties.Resources._83;
            chkHasChildren.ImageAlign = ContentAlignment.MiddleRight;
            chkHasChildren.Location = new Point(240, 261);
            chkHasChildren.Name = "chkHasChildren";
            chkHasChildren.Size = new Size(158, 40);
            chkHasChildren.TabIndex = 24;
            chkHasChildren.UseVisualStyleBackColor = true;
            chkHasChildren.CheckedChanged += chkHasChildren_CheckedChanged;
            // 
            // panel1
            // 
            panel1.Controls.Add(button1);
            panel1.Controls.Add(button5);
            panel1.Controls.Add(button10);
            panel1.Controls.Add(button17);
            panel1.Controls.Add(button12);
            panel1.Controls.Add(txtChildBalance);
            panel1.Controls.Add(cmbGuardianRelationship);
            panel1.Controls.Add(txtChildName);
            panel1.Controls.Add(txtChildAge);
            panel1.Controls.Add(pictureBox2);
            panel1.Controls.Add(pictureBox3);
            panel1.Location = new Point(12, 324);
            panel1.Name = "panel1";
            panel1.Size = new Size(731, 263);
            panel1.TabIndex = 27;
            // 
            // button1
            // 
            button1.AutoSize = true;
            button1.Image = Properties.Resources._72;
            button1.ImageAlign = ContentAlignment.MiddleRight;
            button1.Location = new Point(577, 196);
            button1.Name = "button1";
            button1.Size = new Size(146, 46);
            button1.TabIndex = 48;
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button5
            // 
            button5.Image = Properties.Resources._112;
            button5.Location = new Point(582, 104);
            button5.Name = "button5";
            button5.Size = new Size(140, 40);
            button5.TabIndex = 49;
            button5.UseVisualStyleBackColor = true;
            // 
            // button10
            // 
            button10.Image = Properties.Resources._103;
            button10.Location = new Point(582, 58);
            button10.Name = "button10";
            button10.Size = new Size(140, 40);
            button10.TabIndex = 47;
            button10.UseVisualStyleBackColor = true;
            // 
            // button17
            // 
            button17.Image = Properties.Resources._92;
            button17.Location = new Point(582, 12);
            button17.Name = "button17";
            button17.Size = new Size(140, 40);
            button17.TabIndex = 49;
            button17.UseVisualStyleBackColor = true;
            // 
            // button12
            // 
            button12.Image = Properties.Resources._123;
            button12.Location = new Point(582, 150);
            button12.Name = "button12";
            button12.Size = new Size(140, 40);
            button12.TabIndex = 45;
            button12.UseVisualStyleBackColor = true;
            // 
            // txtChildBalance
            // 
            txtChildBalance.Location = new Point(392, 109);
            txtChildBalance.Name = "txtChildBalance";
            txtChildBalance.Size = new Size(184, 27);
            txtChildBalance.TabIndex = 27;
            // 
            // cmbGuardianRelationship
            // 
            cmbGuardianRelationship.FormattingEnabled = true;
            cmbGuardianRelationship.Location = new Point(392, 150);
            cmbGuardianRelationship.Name = "cmbGuardianRelationship";
            cmbGuardianRelationship.Size = new Size(184, 28);
            cmbGuardianRelationship.TabIndex = 26;
            // 
            // pictureBox2
            // 
            pictureBox2.Location = new Point(214, 109);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(159, 143);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 37;
            pictureBox2.TabStop = false;
            // 
            // pictureBox3
            // 
            pictureBox3.BackgroundImageLayout = ImageLayout.Center;
            pictureBox3.Image = Properties.Resources._8790c84e_2fa0_44c8_8a95_3919886d11d7;
            pictureBox3.Location = new Point(3, 52);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(383, 208);
            pictureBox3.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox3.TabIndex = 36;
            pictureBox3.TabStop = false;
            // 
            // txtBalance
            // 
            txtBalance.Location = new Point(404, 214);
            txtBalance.Name = "txtBalance";
            txtBalance.Size = new Size(187, 27);
            txtBalance.TabIndex = 28;
            // 
            // pictureBox1
            // 
            pictureBox1.BackgroundImageLayout = ImageLayout.Center;
            pictureBox1.Image = Properties.Resources.Screenshot_2025_02_03_0011162;
            pictureBox1.Location = new Point(15, 62);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(383, 195);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 33;
            pictureBox1.TabStop = false;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(58, 19);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(125, 27);
            textBox1.TabIndex = 34;
            // 
            // resultPictureBox
            // 
            resultPictureBox.Location = new Point(27, 108);
            resultPictureBox.Name = "resultPictureBox";
            resultPictureBox.Size = new Size(156, 141);
            resultPictureBox.SizeMode = PictureBoxSizeMode.StretchImage;
            resultPictureBox.TabIndex = 35;
            resultPictureBox.TabStop = false;
            // 
            // button3
            // 
            button3.Image = Properties.Resources._16;
            button3.Location = new Point(603, 12);
            button3.Name = "button3";
            button3.Size = new Size(140, 40);
            button3.TabIndex = 39;
            button3.UseVisualStyleBackColor = true;
            // 
            // button4
            // 
            button4.Image = Properties.Resources._32;
            button4.Location = new Point(603, 155);
            button4.Name = "button4";
            button4.Size = new Size(140, 40);
            button4.TabIndex = 40;
            button4.UseVisualStyleBackColor = true;
            // 
            // btnRegister
            // 
            btnRegister.AutoSize = true;
            btnRegister.BackgroundImage = Properties.Resources._52;
            btnRegister.Image = Properties.Resources._52;
            btnRegister.Location = new Point(573, 257);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(170, 46);
            btnRegister.TabIndex = 41;
            btnRegister.UseVisualStyleBackColor = true;
            btnRegister.Click += btnRegister_Click_1;
            // 
            // button6
            // 
            button6.Image = Properties.Resources._23;
            button6.Location = new Point(603, 54);
            button6.Name = "button6";
            button6.Size = new Size(140, 40);
            button6.TabIndex = 42;
            button6.UseVisualStyleBackColor = true;
            // 
            // button7
            // 
            button7.Image = Properties.Resources._43;
            button7.Location = new Point(603, 201);
            button7.Name = "button7";
            button7.Size = new Size(140, 40);
            button7.TabIndex = 43;
            button7.UseVisualStyleBackColor = true;
            // 
            // button8
            // 
            button8.Image = Properties.Resources.رقم_الهاتق;
            button8.Location = new Point(603, 100);
            button8.Name = "button8";
            button8.Size = new Size(140, 40);
            button8.TabIndex = 44;
            button8.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            button2.AutoSize = true;
            button2.Image = Properties.Resources._63;
            button2.Location = new Point(421, 257);
            button2.Name = "button2";
            button2.Size = new Size(146, 46);
            button2.TabIndex = 45;
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click_1;
            // 
            // button9
            // 
            button9.Image = Properties.Resources.Untitled_design__2_;
            button9.Location = new Point(12, 12);
            button9.Name = "button9";
            button9.Size = new Size(40, 40);
            button9.TabIndex = 46;
            button9.UseVisualStyleBackColor = true;
            button9.Click += button9_Click;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            ClientSize = new Size(755, 613);
            Controls.Add(button9);
            Controls.Add(button2);
            Controls.Add(button8);
            Controls.Add(button7);
            Controls.Add(button6);
            Controls.Add(btnRegister);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(resultPictureBox);
            Controls.Add(textBox1);
            Controls.Add(pictureBox1);
            Controls.Add(txtBalance);
            Controls.Add(panel1);
            Controls.Add(chkHasChildren);
            Controls.Add(txtAddress);
            Controls.Add(txtAge);
            Controls.Add(txtPhoneNumber);
            Controls.Add(txtName);
            Name = "Form2";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "تسجيل الزوار";
            Load += Form2_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)resultPictureBox).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtName;
        private TextBox txtPhoneNumber;
        private TextBox txtAge;
        private TextBox txtAddress;
        private TextBox txtChildAge;
        private TextBox txtChildName;
        private CheckBox chkHasChildren;
        private Panel panel1;
        private TextBox txtBalance;
        private ComboBox cmbGuardianRelationship;
        private TextBox txtChildBalance;
        private PictureBox pictureBox1;
        private TextBox textBox1;
        private PictureBox resultPictureBox;
        private PictureBox pictureBox2;
        private PictureBox pictureBox3;
        private Button button3;
        private Button button4;
        private Button btnRegister;
        private Button button6;
        private Button button7;
        private Button button8;
        private Button button2;
        private Button button5;
        private Button button1;
        private Button button10;
        private Button button12;
        private Button button17;
        private Button button9;
    }
}