namespace Q_A_X
{
    partial class frmMainScreen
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMainScreen));
            pictureBox1 = new PictureBox();
            btnReady = new Button();
            lblVersion = new Label();
            lblCR = new Label();
            label1 = new Label();
            tbUserName = new TextBox();
            lblUserName = new Label();
            label2 = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.Questions_Icon;
            pictureBox1.Location = new Point(196, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(408, 192);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // btnReady
            // 
            btnReady.BackColor = SystemColors.ActiveCaption;
            btnReady.FlatStyle = FlatStyle.System;
            btnReady.Font = new Font("Yu Gothic", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnReady.Location = new Point(330, 321);
            btnReady.Name = "btnReady";
            btnReady.Size = new Size(143, 54);
            btnReady.TabIndex = 1;
            btnReady.Text = "Ready ?";
            btnReady.UseVisualStyleBackColor = false;
            btnReady.Click += btnReady_Click;
            // 
            // lblVersion
            // 
            lblVersion.AutoSize = true;
            lblVersion.Location = new Point(766, 426);
            lblVersion.Name = "lblVersion";
            lblVersion.Size = new Size(32, 15);
            lblVersion.TabIndex = 2;
            lblVersion.Text = "V 0.3";
            // 
            // lblCR
            // 
            lblCR.AutoSize = true;
            lblCR.Location = new Point(368, 426);
            lblCR.Name = "lblCR";
            lblCR.Size = new Size(65, 15);
            lblCR.TabIndex = 3;
            lblCR.Text = "By LQNS-X";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Urdu Typesetting", 27.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(213, 193);
            label1.Name = "label1";
            label1.Size = new Size(375, 65);
            label1.TabIndex = 4;
            label1.Text = "Question And Answer";
            // 
            // tbUserName
            // 
            tbUserName.Location = new Point(294, 292);
            tbUserName.Name = "tbUserName";
            tbUserName.PlaceholderText = "User Name";
            tbUserName.Size = new Size(208, 23);
            tbUserName.TabIndex = 5;
            tbUserName.TextChanged += tbUserName_TextChanged;
            tbUserName.Leave += tbUserName_Leave;
            tbUserName.MouseDown += tbUserName_MouseDown;
            // 
            // lblUserName
            // 
            lblUserName.AutoSize = true;
            lblUserName.Font = new Font("Urdu Typesetting", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblUserName.Location = new Point(357, 261);
            lblUserName.Name = "lblUserName";
            lblUserName.Size = new Size(90, 28);
            lblUserName.TabIndex = 6;
            lblUserName.Text = "User Name:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Urdu Typesetting", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.DarkRed;
            label2.Location = new Point(336, 378);
            label2.Name = "label2";
            label2.Size = new Size(145, 46);
            label2.TabIndex = 7;
            label2.Text = "5 Question In 2 Min\r\nThe Default Ans Is None";
            // 
            // frmMainScreen
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label2);
            Controls.Add(lblUserName);
            Controls.Add(tbUserName);
            Controls.Add(label1);
            Controls.Add(lblCR);
            Controls.Add(lblVersion);
            Controls.Add(btnReady);
            Controls.Add(pictureBox1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            MaximumSize = new Size(816, 489);
            Name = "frmMainScreen";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Q&A-X";
            Load += frmMainScreen_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private Button btnReady;
        private Label lblVersion;
        private Label lblCR;
        private Label label1;
        private TextBox tbUserName;
        private Label lblUserName;
        private Label label2;
    }
}
