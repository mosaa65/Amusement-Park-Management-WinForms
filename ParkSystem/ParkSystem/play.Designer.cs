namespace ParkSystem
{
    partial class PLay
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
            button6 = new Button();
            button5 = new Button();
            button3 = new Button();
            button2 = new Button();
            button1 = new Button();
            btnShowBalance = new Button();
            txtCardID = new TextBox();
            txtRideName = new TextBox();
            txtRideType = new TextBox();
            txtCost = new TextBox();
            txtMaxCapacity = new TextBox();
            txtStatus = new TextBox();
            btnNext = new Button();
            btnPrevious = new Button();
            tnPurchaseTicket = new Button();
            pictureBoxRide = new PictureBox();
            resultPictureBox = new PictureBox();
            button9 = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBoxRide).BeginInit();
            ((System.ComponentModel.ISupportInitialize)resultPictureBox).BeginInit();
            SuspendLayout();
            // 
            // button6
            // 
            button6.Image = Properties.Resources._31;
            button6.Location = new Point(1167, 314);
            button6.Name = "button6";
            button6.Size = new Size(180, 58);
            button6.TabIndex = 40;
            button6.UseVisualStyleBackColor = true;
            // 
            // button5
            // 
            button5.Image = Properties.Resources._71;
            button5.Location = new Point(1167, 250);
            button5.Name = "button5";
            button5.Size = new Size(180, 58);
            button5.TabIndex = 39;
            button5.UseVisualStyleBackColor = true;
            // 
            // button3
            // 
            button3.Image = Properties.Resources._51;
            button3.Location = new Point(1167, 186);
            button3.Name = "button3";
            button3.Size = new Size(180, 58);
            button3.TabIndex = 38;
            button3.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            button2.Image = Properties.Resources._42;
            button2.Location = new Point(1167, 122);
            button2.Name = "button2";
            button2.Size = new Size(180, 58);
            button2.TabIndex = 37;
            button2.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            button1.BackgroundImage = Properties.Resources._311__58__1_;
            button1.BackgroundImageLayout = ImageLayout.Stretch;
            button1.Location = new Point(1036, 410);
            button1.Name = "button1";
            button1.Size = new Size(311, 58);
            button1.TabIndex = 36;
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // btnShowBalance
            // 
            btnShowBalance.Image = Properties.Resources.الدخول_الئ_العبه__1_;
            btnShowBalance.Location = new Point(109, 602);
            btnShowBalance.Name = "btnShowBalance";
            btnShowBalance.Size = new Size(450, 56);
            btnShowBalance.TabIndex = 35;
            btnShowBalance.UseVisualStyleBackColor = true;
            btnShowBalance.Click += btnShowBalance_Click;
            // 
            // txtCardID
            // 
            txtCardID.Font = new Font("Algerian", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtCardID.Location = new Point(1036, 487);
            txtCardID.Multiline = true;
            txtCardID.Name = "txtCardID";
            txtCardID.PlaceholderText = "txtCardID";
            txtCardID.Size = new Size(311, 50);
            txtCardID.TabIndex = 34;
            txtCardID.TextAlign = HorizontalAlignment.Center;
            // 
            // txtRideName
            // 
            txtRideName.Font = new Font("Algerian", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtRideName.ForeColor = SystemColors.InactiveCaptionText;
            txtRideName.Location = new Point(1036, 122);
            txtRideName.Multiline = true;
            txtRideName.Name = "txtRideName";
            txtRideName.PlaceholderText = "الافعوانية";
            txtRideName.Size = new Size(125, 58);
            txtRideName.TabIndex = 33;
            txtRideName.TextAlign = HorizontalAlignment.Center;
            // 
            // txtRideType
            // 
            txtRideType.Font = new Font("Algerian", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtRideType.Location = new Point(1036, 186);
            txtRideType.Multiline = true;
            txtRideType.Name = "txtRideType";
            txtRideType.PlaceholderText = "مغامرات";
            txtRideType.Size = new Size(125, 58);
            txtRideType.TabIndex = 32;
            txtRideType.TextAlign = HorizontalAlignment.Center;
            // 
            // txtCost
            // 
            txtCost.Font = new Font("Algerian", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtCost.Location = new Point(1021, 598);
            txtCost.Multiline = true;
            txtCost.Name = "txtCost";
            txtCost.PlaceholderText = "20.00";
            txtCost.Size = new Size(326, 60);
            txtCost.TabIndex = 31;
            txtCost.TextAlign = HorizontalAlignment.Center;
            txtCost.TextChanged += txtCost_TextChanged;
            // 
            // txtMaxCapacity
            // 
            txtMaxCapacity.Font = new Font("Elephant", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtMaxCapacity.Location = new Point(1036, 250);
            txtMaxCapacity.Multiline = true;
            txtMaxCapacity.Name = "txtMaxCapacity";
            txtMaxCapacity.PlaceholderText = "10+";
            txtMaxCapacity.Size = new Size(125, 58);
            txtMaxCapacity.TabIndex = 30;
            txtMaxCapacity.TextAlign = HorizontalAlignment.Center;
            // 
            // txtStatus
            // 
            txtStatus.Font = new Font("Showcard Gothic", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtStatus.Location = new Point(1036, 314);
            txtStatus.Multiline = true;
            txtStatus.Name = "txtStatus";
            txtStatus.PlaceholderText = "متاحة";
            txtStatus.Size = new Size(125, 58);
            txtStatus.TabIndex = 29;
            txtStatus.TextAlign = HorizontalAlignment.Center;
            // 
            // btnNext
            // 
            btnNext.BackColor = Color.Transparent;
            btnNext.Image = Properties.Resources._122;
            btnNext.Location = new Point(1167, 664);
            btnNext.Name = "btnNext";
            btnNext.Size = new Size(94, 92);
            btnNext.TabIndex = 28;
            btnNext.UseVisualStyleBackColor = false;
            btnNext.Click += btnNext_Click_1;
            // 
            // btnPrevious
            // 
            btnPrevious.Image = Properties.Resources._102;
            btnPrevious.Location = new Point(179, 664);
            btnPrevious.Name = "btnPrevious";
            btnPrevious.Size = new Size(94, 92);
            btnPrevious.TabIndex = 27;
            btnPrevious.UseVisualStyleBackColor = true;
            btnPrevious.Click += btnPrevious_Click_1;
            // 
            // tnPurchaseTicket
            // 
            tnPurchaseTicket.BackColor = Color.White;
            tnPurchaseTicket.Image = Properties.Resources.الدخول_الئ_العبه;
            tnPurchaseTicket.Location = new Point(565, 598);
            tnPurchaseTicket.Name = "tnPurchaseTicket";
            tnPurchaseTicket.Size = new Size(450, 60);
            tnPurchaseTicket.TabIndex = 26;
            tnPurchaseTicket.UseVisualStyleBackColor = false;
            tnPurchaseTicket.Click += tnPurchaseTicket_Click;
            // 
            // pictureBoxRide
            // 
            pictureBoxRide.Image = Properties.Resources._14;
            pictureBoxRide.Location = new Point(109, 122);
            pictureBoxRide.Name = "pictureBoxRide";
            pictureBoxRide.Size = new Size(450, 450);
            pictureBoxRide.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBoxRide.TabIndex = 25;
            pictureBoxRide.TabStop = false;
            // 
            // resultPictureBox
            // 
            resultPictureBox.Image = Properties.Resources._8;
            resultPictureBox.Location = new Point(565, 122);
            resultPictureBox.Name = "resultPictureBox";
            resultPictureBox.Size = new Size(450, 450);
            resultPictureBox.SizeMode = PictureBoxSizeMode.StretchImage;
            resultPictureBox.TabIndex = 41;
            resultPictureBox.TabStop = false;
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
            // PLay
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.Your_paragraph_text__1_2;
            ClientSize = new Size(1481, 820);
            Controls.Add(button9);
            Controls.Add(resultPictureBox);
            Controls.Add(button6);
            Controls.Add(button5);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(btnShowBalance);
            Controls.Add(txtCardID);
            Controls.Add(txtRideName);
            Controls.Add(txtRideType);
            Controls.Add(txtCost);
            Controls.Add(txtMaxCapacity);
            Controls.Add(txtStatus);
            Controls.Add(btnNext);
            Controls.Add(btnPrevious);
            Controls.Add(tnPurchaseTicket);
            Controls.Add(pictureBoxRide);
            Name = "PLay";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "play";
            Load += play_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBoxRide).EndInit();
            ((System.ComponentModel.ISupportInitialize)resultPictureBox).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button6;
        private Button button5;
        private Button button3;
        private Button button2;
        private Button button1;
        private Button btnShowBalance;
        private TextBox txtCardID;
        private TextBox txtRideName;
        protected TextBox txtRideType;
        private TextBox txtCost;
        private TextBox txtMaxCapacity;
        private TextBox txtStatus;
        private Button btnNext;
        private Button btnPrevious;
        private Button tnPurchaseTicket;
        private PictureBox pictureBoxRide;
        private PictureBox resultPictureBox;
        private Button button9;
    }
}