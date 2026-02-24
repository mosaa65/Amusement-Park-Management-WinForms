namespace ParkSystem
{
    partial class GetBalanceToVistor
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
            textBox1 = new TextBox();
            resultPictureBox = new PictureBox();
            button1 = new Button();
            btnShowBalance = new Button();
            txtCardID = new TextBox();
            txtCost = new TextBox();
            tnPurchaseTicket = new Button();
            button9 = new Button();
            ((System.ComponentModel.ISupportInitialize)resultPictureBox).BeginInit();
            SuspendLayout();
            // 
            // textBox1
            // 
            textBox1.Font = new Font("Algerian", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBox1.Location = new Point(833, 579);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.PlaceholderText = "20.00";
            textBox1.Size = new Size(326, 54);
            textBox1.TabIndex = 73;
            textBox1.TextAlign = HorizontalAlignment.Center;
            // 
            // resultPictureBox
            // 
            resultPictureBox.Image = Properties.Resources._84;
            resultPictureBox.Location = new Point(296, 183);
            resultPictureBox.Name = "resultPictureBox";
            resultPictureBox.Size = new Size(450, 450);
            resultPictureBox.SizeMode = PictureBoxSizeMode.StretchImage;
            resultPictureBox.TabIndex = 72;
            resultPictureBox.TabStop = false;
            // 
            // button1
            // 
            button1.BackgroundImage = Properties.Resources.الدخول_الئ_العبه__4_;
            button1.BackgroundImageLayout = ImageLayout.Stretch;
            button1.Image = Properties.Resources._46;
            button1.Location = new Point(833, 183);
            button1.Name = "button1";
            button1.Size = new Size(326, 58);
            button1.TabIndex = 71;
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // btnShowBalance
            // 
            btnShowBalance.Image = Properties.Resources._35;
            btnShowBalance.Location = new Point(833, 357);
            btnShowBalance.Name = "btnShowBalance";
            btnShowBalance.Size = new Size(326, 56);
            btnShowBalance.TabIndex = 70;
            btnShowBalance.UseVisualStyleBackColor = true;
            btnShowBalance.Click += btnShowBalance_Click;
            // 
            // txtCardID
            // 
            txtCardID.Font = new Font("Algerian", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtCardID.Location = new Point(833, 247);
            txtCardID.Multiline = true;
            txtCardID.Name = "txtCardID";
            txtCardID.PlaceholderText = "txtCardID";
            txtCardID.Size = new Size(326, 50);
            txtCardID.TabIndex = 69;
            txtCardID.TextAlign = HorizontalAlignment.Center;
            // 
            // txtCost
            // 
            txtCost.Font = new Font("Algerian", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtCost.Location = new Point(833, 419);
            txtCost.Multiline = true;
            txtCost.Name = "txtCost";
            txtCost.PlaceholderText = "20.00";
            txtCost.Size = new Size(326, 54);
            txtCost.TabIndex = 68;
            txtCost.TextAlign = HorizontalAlignment.Center;
            // 
            // tnPurchaseTicket
            // 
            tnPurchaseTicket.BackColor = Color.White;
            tnPurchaseTicket.Image = Properties.Resources.الدخول_الئ_العبه__5_;
            tnPurchaseTicket.Location = new Point(833, 504);
            tnPurchaseTicket.Name = "tnPurchaseTicket";
            tnPurchaseTicket.Size = new Size(326, 60);
            tnPurchaseTicket.TabIndex = 67;
            tnPurchaseTicket.UseVisualStyleBackColor = false;
            tnPurchaseTicket.Click += tnPurchaseTicket_Click;
            // 
            // button9
            // 
            button9.Image = Properties.Resources.Untitled_design__2_;
            button9.Location = new Point(12, 12);
            button9.Name = "button9";
            button9.Size = new Size(40, 40);
            button9.TabIndex = 74;
            button9.UseVisualStyleBackColor = true;
            button9.Click += button9_Click_1;
            // 
            // GetBalanceToVistor
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.Your_paragraph_text__1_2;
            ClientSize = new Size(1481, 820);
            Controls.Add(button9);
            Controls.Add(textBox1);
            Controls.Add(resultPictureBox);
            Controls.Add(button1);
            Controls.Add(btnShowBalance);
            Controls.Add(txtCardID);
            Controls.Add(txtCost);
            Controls.Add(tnPurchaseTicket);
            Name = "GetBalanceToVistor";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "GetBalanceToVistor";
            Load += GetBalanceToVistor_Load;
            ((System.ComponentModel.ISupportInitialize)resultPictureBox).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBox1;
        private PictureBox resultPictureBox;
        private Button button1;
        private Button btnShowBalance;
        private TextBox txtCardID;
        private TextBox txtCost;
        private Button tnPurchaseTicket;
        private Button button9;
    }
}