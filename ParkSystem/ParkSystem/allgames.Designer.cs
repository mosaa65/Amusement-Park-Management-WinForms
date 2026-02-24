namespace ParkSystem
{
    partial class Allgames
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Allgames));
            pictureBoxRide = new PictureBox();
            tnPurchaseTicket = new Button();
            btnPrevious = new Button();
            btnNext = new Button();
            txtStatus = new TextBox();
            txtMaxCapacity = new TextBox();
            txtCost = new TextBox();
            txtRideType = new TextBox();
            txtRideName = new TextBox();
            txtCardID = new TextBox();
            btnShowBalance = new Button();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            button5 = new Button();
            button6 = new Button();
            button9 = new Button();
            button7 = new Button();
            resultPictureBox = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBoxRide).BeginInit();
            ((System.ComponentModel.ISupportInitialize)resultPictureBox).BeginInit();
            SuspendLayout();
            // 
            // pictureBoxRide
            // 
            pictureBoxRide.Image = Properties.Resources._14;
            pictureBoxRide.Location = new Point(21, 129);
            pictureBoxRide.Name = "pictureBoxRide";
            pictureBoxRide.Size = new Size(450, 450);
            pictureBoxRide.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBoxRide.TabIndex = 5;
            pictureBoxRide.TabStop = false;
            // 
            // tnPurchaseTicket
            // 
            tnPurchaseTicket.BackColor = Color.White;
            tnPurchaseTicket.BackgroundImage = (Image)resources.GetObject("tnPurchaseTicket.BackgroundImage");
            tnPurchaseTicket.Image = (Image)resources.GetObject("tnPurchaseTicket.Image");
            tnPurchaseTicket.Location = new Point(477, 456);
            tnPurchaseTicket.Name = "tnPurchaseTicket";
            tnPurchaseTicket.Size = new Size(541, 60);
            tnPurchaseTicket.TabIndex = 6;
            tnPurchaseTicket.UseVisualStyleBackColor = false;
            tnPurchaseTicket.Click += btnPurchaseTicket_Click;
            // 
            // btnPrevious
            // 
            btnPrevious.Image = Properties.Resources._102;
            btnPrevious.Location = new Point(141, 659);
            btnPrevious.Name = "btnPrevious";
            btnPrevious.Size = new Size(94, 92);
            btnPrevious.TabIndex = 7;
            btnPrevious.UseVisualStyleBackColor = true;
            btnPrevious.Click += btnPrevious_Click;
            // 
            // btnNext
            // 
            btnNext.BackColor = Color.Transparent;
            btnNext.Image = Properties.Resources._122;
            btnNext.Location = new Point(1325, 659);
            btnNext.Name = "btnNext";
            btnNext.Size = new Size(94, 92);
            btnNext.TabIndex = 8;
            btnNext.UseVisualStyleBackColor = false;
            btnNext.Click += btnNext_Click;
            // 
            // txtStatus
            // 
            txtStatus.Font = new Font("Algerian", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtStatus.Location = new Point(477, 392);
            txtStatus.Multiline = true;
            txtStatus.Name = "txtStatus";
            txtStatus.PlaceholderText = "متاحة";
            txtStatus.Size = new Size(161, 59);
            txtStatus.TabIndex = 9;
            txtStatus.TextAlign = HorizontalAlignment.Center;
            // 
            // txtMaxCapacity
            // 
            txtMaxCapacity.Font = new Font("Algerian", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtMaxCapacity.Location = new Point(477, 328);
            txtMaxCapacity.Multiline = true;
            txtMaxCapacity.Name = "txtMaxCapacity";
            txtMaxCapacity.PlaceholderText = "10+";
            txtMaxCapacity.Size = new Size(69, 58);
            txtMaxCapacity.TabIndex = 10;
            txtMaxCapacity.TextAlign = HorizontalAlignment.Center;
            // 
            // txtCost
            // 
            txtCost.Font = new Font("Algerian", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtCost.Location = new Point(477, 257);
            txtCost.Multiline = true;
            txtCost.Name = "txtCost";
            txtCost.PlaceholderText = "20.00";
            txtCost.Size = new Size(107, 58);
            txtCost.TabIndex = 11;
            txtCost.TextAlign = HorizontalAlignment.Center;
            // 
            // txtRideType
            // 
            txtRideType.Font = new Font("Algerian", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtRideType.Location = new Point(477, 193);
            txtRideType.Multiline = true;
            txtRideType.Name = "txtRideType";
            txtRideType.PlaceholderText = "مغامرات";
            txtRideType.Size = new Size(226, 58);
            txtRideType.TabIndex = 12;
            txtRideType.TextAlign = HorizontalAlignment.Center;
            // 
            // txtRideName
            // 
            txtRideName.Font = new Font("Algerian", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtRideName.ForeColor = SystemColors.InactiveCaptionText;
            txtRideName.Location = new Point(477, 128);
            txtRideName.Multiline = true;
            txtRideName.Name = "txtRideName";
            txtRideName.PlaceholderText = "الافعوانية";
            txtRideName.Size = new Size(226, 58);
            txtRideName.TabIndex = 13;
            txtRideName.TextAlign = HorizontalAlignment.Center;
            // 
            // txtCardID
            // 
            txtCardID.Font = new Font("Algerian", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtCardID.Location = new Point(674, 523);
            txtCardID.Multiline = true;
            txtCardID.Name = "txtCardID";
            txtCardID.PlaceholderText = "75.00";
            txtCardID.Size = new Size(154, 56);
            txtCardID.TabIndex = 14;
            txtCardID.TextAlign = HorizontalAlignment.Center;
            // 
            // btnShowBalance
            // 
            btnShowBalance.Image = (Image)resources.GetObject("btnShowBalance.Image");
            btnShowBalance.Location = new Point(477, 523);
            btnShowBalance.Name = "btnShowBalance";
            btnShowBalance.Size = new Size(191, 56);
            btnShowBalance.TabIndex = 15;
            btnShowBalance.UseVisualStyleBackColor = true;
            btnShowBalance.Click += btnShowBalance_Click;
            // 
            // button1
            // 
            button1.Image = Properties.Resources._62;
            button1.Location = new Point(590, 257);
            button1.Name = "button1";
            button1.Size = new Size(428, 58);
            button1.TabIndex = 20;
            button1.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            button2.Image = Properties.Resources._42;
            button2.Location = new Point(709, 128);
            button2.Name = "button2";
            button2.Size = new Size(309, 58);
            button2.TabIndex = 21;
            button2.UseVisualStyleBackColor = true;
            // 
            // button3
            // 
            button3.Image = Properties.Resources._51;
            button3.Location = new Point(709, 193);
            button3.Name = "button3";
            button3.Size = new Size(309, 58);
            button3.TabIndex = 22;
            button3.UseVisualStyleBackColor = true;
            // 
            // button5
            // 
            button5.Image = Properties.Resources._71;
            button5.Location = new Point(552, 323);
            button5.Name = "button5";
            button5.Size = new Size(466, 58);
            button5.TabIndex = 23;
            button5.UseVisualStyleBackColor = true;
            // 
            // button6
            // 
            button6.Image = Properties.Resources._31;
            button6.Location = new Point(644, 392);
            button6.Name = "button6";
            button6.Size = new Size(374, 58);
            button6.TabIndex = 24;
            button6.UseVisualStyleBackColor = true;
            // 
            // button9
            // 
            button9.Image = Properties.Resources.Untitled_design__2_;
            button9.Location = new Point(12, 12);
            button9.Name = "button9";
            button9.Size = new Size(40, 40);
            button9.TabIndex = 48;
            button9.UseVisualStyleBackColor = true;
            button9.Click += button9_Click;
            // 
            // button7
            // 
            button7.Image = Properties.Resources.اسم_المستخدم__3_;
            button7.Location = new Point(834, 523);
            button7.Name = "button7";
            button7.Size = new Size(184, 56);
            button7.TabIndex = 49;
            button7.UseVisualStyleBackColor = true;
            button7.Click += button7_Click;
            // 
            // resultPictureBox
            // 
            resultPictureBox.Image = Properties.Resources._6;
            resultPictureBox.Location = new Point(1024, 128);
            resultPictureBox.Name = "resultPictureBox";
            resultPictureBox.Size = new Size(444, 450);
            resultPictureBox.SizeMode = PictureBoxSizeMode.StretchImage;
            resultPictureBox.TabIndex = 50;
            resultPictureBox.TabStop = false;
            // 
            // Allgames
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            BackgroundImage = Properties.Resources.Your_paragraph_text__1_2;
            BackgroundImageLayout = ImageLayout.Center;
            ClientSize = new Size(1481, 820);
            Controls.Add(resultPictureBox);
            Controls.Add(button7);
            Controls.Add(button9);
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
            DoubleBuffered = true;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "Allgames";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "allgames";
            Load += Allgames_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBoxRide).EndInit();
            ((System.ComponentModel.ISupportInitialize)resultPictureBox).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private PictureBox pictureBoxRide;
        private Button tnPurchaseTicket;
        private Button btnPrevious;
        private Button btnNext;
        private TextBox txtStatus;
        private TextBox txtMaxCapacity;
        private TextBox txtCost;
        private TextBox txtRideName;
        private TextBox txtCardID;
        private Button btnShowBalance;
        private Button button1;
        private Button button2;
        private Button button3;
        private Button button5;
        private Button button6;
        protected TextBox txtRideType;
        private Button button9;
        private Button button7;
        private PictureBox resultPictureBox;
    }
}