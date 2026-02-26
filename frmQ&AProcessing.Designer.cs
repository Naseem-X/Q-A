namespace Q_A_X
{
    partial class Q_AProcessing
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Q_AProcessing));
            panel1 = new Panel();
            lblUserName = new Label();
            lblNumberOfTrueAnswers = new Label();
            lblQuestionText = new Label();
            pbQuesionPicture = new PictureBox();
            panel2 = new Panel();
            lblCounter = new Label();
            lblCR = new Label();
            pbTrack = new ProgressBar();
            lblPercentage = new Label();
            lblProgressTrack = new Label();
            lblValueOfPercentage = new Label();
            pnlLablApp = new Panel();
            lbl10Questions = new Label();
            pnlQeustionNumber = new Panel();
            lblQuestionNumber = new Label();
            label1 = new Label();
            btnNext = new Button();
            TmCounter = new System.Windows.Forms.Timer(components);
            btnReset = new Button();
            lblVersion = new Label();
            rbAnswer2 = new RadioButton();
            rbAnswer3 = new RadioButton();
            rbAnswer4 = new RadioButton();
            rbNoneAnswer = new RadioButton();
            gbAnswers = new GroupBox();
            rbAnswer1 = new RadioButton();
            pbResult = new PictureBox();
            gbProgressTrack = new GroupBox();
            lblTotalSoutionTime = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pbQuesionPicture).BeginInit();
            panel2.SuspendLayout();
            pnlLablApp.SuspendLayout();
            pnlQeustionNumber.SuspendLayout();
            gbAnswers.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pbResult).BeginInit();
            gbProgressTrack.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(lblUserName);
            panel1.Controls.Add(lblNumberOfTrueAnswers);
            panel1.Controls.Add(lblQuestionText);
            panel1.Controls.Add(pbQuesionPicture);
            panel1.Location = new Point(121, 55);
            panel1.Name = "panel1";
            panel1.Size = new Size(559, 251);
            panel1.TabIndex = 0;
            // 
            // lblUserName
            // 
            lblUserName.AutoSize = true;
            lblUserName.Font = new Font("Yu Gothic Medium", 18F, FontStyle.Bold);
            lblUserName.Location = new Point(0, 151);
            lblUserName.Name = "lblUserName";
            lblUserName.Size = new Size(163, 31);
            lblUserName.TabIndex = 10;
            lblUserName.Text = "User Name: ";
            lblUserName.Visible = false;
            // 
            // lblNumberOfTrueAnswers
            // 
            lblNumberOfTrueAnswers.AutoSize = true;
            lblNumberOfTrueAnswers.BackColor = Color.Transparent;
            lblNumberOfTrueAnswers.Font = new Font("Yu Gothic Medium", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNumberOfTrueAnswers.Location = new Point(3, 213);
            lblNumberOfTrueAnswers.Name = "lblNumberOfTrueAnswers";
            lblNumberOfTrueAnswers.Size = new Size(331, 31);
            lblNumberOfTrueAnswers.TabIndex = 4;
            lblNumberOfTrueAnswers.Text = "Number Of True Answers: ";
            lblNumberOfTrueAnswers.Visible = false;
            // 
            // lblQuestionText
            // 
            lblQuestionText.AutoSize = true;
            lblQuestionText.BackColor = Color.Transparent;
            lblQuestionText.Font = new Font("Yu Gothic Medium", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblQuestionText.Location = new Point(3, 182);
            lblQuestionText.Name = "lblQuestionText";
            lblQuestionText.Size = new Size(177, 31);
            lblQuestionText.TabIndex = 1;
            lblQuestionText.Text = "Question Text";
            // 
            // pbQuesionPicture
            // 
            pbQuesionPicture.Image = Properties.Resources.image_;
            pbQuesionPicture.Location = new Point(157, 0);
            pbQuesionPicture.Name = "pbQuesionPicture";
            pbQuesionPicture.Size = new Size(242, 148);
            pbQuesionPicture.SizeMode = PictureBoxSizeMode.Zoom;
            pbQuesionPicture.TabIndex = 0;
            pbQuesionPicture.TabStop = false;
            pbQuesionPicture.Visible = false;
            // 
            // panel2
            // 
            panel2.Controls.Add(lblCounter);
            panel2.Location = new Point(686, 3);
            panel2.Name = "panel2";
            panel2.Size = new Size(110, 53);
            panel2.TabIndex = 1;
            // 
            // lblCounter
            // 
            lblCounter.AutoSize = true;
            lblCounter.BackColor = Color.Transparent;
            lblCounter.Font = new Font("Yu Gothic UI", 21.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCounter.Location = new Point(11, 6);
            lblCounter.Name = "lblCounter";
            lblCounter.Size = new Size(88, 40);
            lblCounter.TabIndex = 3;
            lblCounter.Text = "02:00";
            lblCounter.Visible = false;
            lblCounter.Click += lblCounter_Click;
            // 
            // lblCR
            // 
            lblCR.AutoSize = true;
            lblCR.Location = new Point(2, 646);
            lblCR.Name = "lblCR";
            lblCR.Size = new Size(139, 15);
            lblCR.TabIndex = 8;
            lblCR.Text = "By Naseem Abu Alshaikh";
            // 
            // pbTrack
            // 
            pbTrack.Location = new Point(5, 47);
            pbTrack.Name = "pbTrack";
            pbTrack.Size = new Size(554, 23);
            pbTrack.Step = 20;
            pbTrack.TabIndex = 0;
            // 
            // lblPercentage
            // 
            lblPercentage.AutoSize = true;
            lblPercentage.BackColor = Color.Transparent;
            lblPercentage.Font = new Font("Yu Gothic Medium", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPercentage.ForeColor = SystemColors.ControlText;
            lblPercentage.Location = new Point(234, 73);
            lblPercentage.Name = "lblPercentage";
            lblPercentage.Size = new Size(34, 31);
            lblPercentage.TabIndex = 4;
            lblPercentage.Text = "%";
            // 
            // lblProgressTrack
            // 
            lblProgressTrack.AutoSize = true;
            lblProgressTrack.Font = new Font("Yu Gothic Medium", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblProgressTrack.Location = new Point(0, 10);
            lblProgressTrack.Name = "lblProgressTrack";
            lblProgressTrack.Size = new Size(199, 31);
            lblProgressTrack.TabIndex = 4;
            lblProgressTrack.Text = "Progress Track:";
            // 
            // lblValueOfPercentage
            // 
            lblValueOfPercentage.AutoSize = true;
            lblValueOfPercentage.BackColor = Color.Transparent;
            lblValueOfPercentage.Font = new Font("Yu Gothic Medium", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblValueOfPercentage.Location = new Point(265, 73);
            lblValueOfPercentage.Name = "lblValueOfPercentage";
            lblValueOfPercentage.Size = new Size(28, 31);
            lblValueOfPercentage.TabIndex = 5;
            lblValueOfPercentage.Text = "0";
            // 
            // pnlLablApp
            // 
            pnlLablApp.Controls.Add(lbl10Questions);
            pnlLablApp.Location = new Point(121, 3);
            pnlLablApp.Name = "pnlLablApp";
            pnlLablApp.Size = new Size(559, 53);
            pnlLablApp.TabIndex = 4;
            // 
            // lbl10Questions
            // 
            lbl10Questions.AutoSize = true;
            lbl10Questions.BackColor = Color.Transparent;
            lbl10Questions.Font = new Font("Yu Gothic UI", 27.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbl10Questions.Location = new Point(184, -7);
            lbl10Questions.Name = "lbl10Questions";
            lbl10Questions.Size = new Size(191, 50);
            lbl10Questions.TabIndex = 0;
            lbl10Questions.Text = "Questions";
            // 
            // pnlQeustionNumber
            // 
            pnlQeustionNumber.Controls.Add(lblQuestionNumber);
            pnlQeustionNumber.Controls.Add(label1);
            pnlQeustionNumber.Location = new Point(2, 3);
            pnlQeustionNumber.Name = "pnlQeustionNumber";
            pnlQeustionNumber.Size = new Size(113, 53);
            pnlQeustionNumber.TabIndex = 2;
            // 
            // lblQuestionNumber
            // 
            lblQuestionNumber.AutoSize = true;
            lblQuestionNumber.BackColor = Color.Transparent;
            lblQuestionNumber.Font = new Font("Yu Gothic UI", 21.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblQuestionNumber.Location = new Point(51, 13);
            lblQuestionNumber.Name = "lblQuestionNumber";
            lblQuestionNumber.Size = new Size(29, 40);
            lblQuestionNumber.TabIndex = 1;
            lblQuestionNumber.Text = "1";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Yu Gothic UI", 21.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(20, 1);
            label1.Name = "label1";
            label1.Size = new Size(39, 40);
            label1.TabIndex = 2;
            label1.Text = "Q";
            // 
            // btnNext
            // 
            btnNext.FlatStyle = FlatStyle.System;
            btnNext.Font = new Font("Yu Gothic", 21.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnNext.Location = new Point(350, 536);
            btnNext.Name = "btnNext";
            btnNext.Size = new Size(110, 35);
            btnNext.TabIndex = 5;
            btnNext.Text = "Next";
            btnNext.UseVisualStyleBackColor = true;
            btnNext.Click += btnNext_Click;
            // 
            // TmCounter
            // 
            TmCounter.Enabled = true;
            TmCounter.Interval = 1000;
            TmCounter.Tick += TmCounter_Tick;
            // 
            // btnReset
            // 
            btnReset.FlatStyle = FlatStyle.System;
            btnReset.Font = new Font("Yu Gothic", 21.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnReset.Location = new Point(350, 536);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(110, 35);
            btnReset.TabIndex = 6;
            btnReset.Text = "Reset";
            btnReset.UseVisualStyleBackColor = true;
            btnReset.Visible = false;
            btnReset.Click += btnReset_Click;
            // 
            // lblVersion
            // 
            lblVersion.AutoSize = true;
            lblVersion.Location = new Point(764, 646);
            lblVersion.Name = "lblVersion";
            lblVersion.Size = new Size(32, 15);
            lblVersion.TabIndex = 7;
            lblVersion.Text = "V 0.2";
            // 
            // rbAnswer2
            // 
            rbAnswer2.AutoSize = true;
            rbAnswer2.Location = new Point(13, 75);
            rbAnswer2.Name = "rbAnswer2";
            rbAnswer2.Size = new Size(70, 19);
            rbAnswer2.TabIndex = 3;
            rbAnswer2.Text = "Answer2";
            rbAnswer2.UseVisualStyleBackColor = true;
            // 
            // rbAnswer3
            // 
            rbAnswer3.AutoSize = true;
            rbAnswer3.Location = new Point(13, 115);
            rbAnswer3.Name = "rbAnswer3";
            rbAnswer3.Size = new Size(70, 19);
            rbAnswer3.TabIndex = 4;
            rbAnswer3.Text = "Answer3";
            rbAnswer3.UseVisualStyleBackColor = true;
            // 
            // rbAnswer4
            // 
            rbAnswer4.AutoSize = true;
            rbAnswer4.Location = new Point(13, 158);
            rbAnswer4.Name = "rbAnswer4";
            rbAnswer4.Size = new Size(70, 19);
            rbAnswer4.TabIndex = 6;
            rbAnswer4.Text = "Answer4";
            rbAnswer4.UseVisualStyleBackColor = true;
            // 
            // rbNoneAnswer
            // 
            rbNoneAnswer.AutoSize = true;
            rbNoneAnswer.Location = new Point(13, 196);
            rbNoneAnswer.Name = "rbNoneAnswer";
            rbNoneAnswer.Size = new Size(54, 19);
            rbNoneAnswer.TabIndex = 5;
            rbNoneAnswer.Text = "None";
            rbNoneAnswer.UseVisualStyleBackColor = true;
            // 
            // gbAnswers
            // 
            gbAnswers.BackColor = Color.Transparent;
            gbAnswers.Controls.Add(rbAnswer1);
            gbAnswers.Controls.Add(rbAnswer4);
            gbAnswers.Controls.Add(rbAnswer2);
            gbAnswers.Controls.Add(rbNoneAnswer);
            gbAnswers.Controls.Add(rbAnswer3);
            gbAnswers.Location = new Point(121, 309);
            gbAnswers.Name = "gbAnswers";
            gbAnswers.Size = new Size(559, 228);
            gbAnswers.TabIndex = 8;
            gbAnswers.TabStop = false;
            gbAnswers.Text = "Answers:";
            // 
            // rbAnswer1
            // 
            rbAnswer1.AutoSize = true;
            rbAnswer1.Checked = true;
            rbAnswer1.Location = new Point(13, 33);
            rbAnswer1.Name = "rbAnswer1";
            rbAnswer1.Size = new Size(70, 19);
            rbAnswer1.TabIndex = 2;
            rbAnswer1.TabStop = true;
            rbAnswer1.Text = "Answer1";
            rbAnswer1.UseVisualStyleBackColor = true;
            // 
            // pbResult
            // 
            pbResult.Image = Properties.Resources.image_;
            pbResult.Location = new Point(277, 351);
            pbResult.Name = "pbResult";
            pbResult.Size = new Size(242, 135);
            pbResult.SizeMode = PictureBoxSizeMode.Zoom;
            pbResult.TabIndex = 7;
            pbResult.TabStop = false;
            pbResult.Visible = false;
            // 
            // gbProgressTrack
            // 
            gbProgressTrack.BackColor = Color.Transparent;
            gbProgressTrack.Controls.Add(lblProgressTrack);
            gbProgressTrack.Controls.Add(lblValueOfPercentage);
            gbProgressTrack.Controls.Add(lblPercentage);
            gbProgressTrack.Controls.Add(pbTrack);
            gbProgressTrack.Location = new Point(107, 561);
            gbProgressTrack.Name = "gbProgressTrack";
            gbProgressTrack.Size = new Size(559, 100);
            gbProgressTrack.TabIndex = 9;
            gbProgressTrack.TabStop = false;
            // 
            // lblTotalSoutionTime
            // 
            lblTotalSoutionTime.AutoSize = true;
            lblTotalSoutionTime.BackColor = Color.Transparent;
            lblTotalSoutionTime.Font = new Font("Yu Gothic Medium", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalSoutionTime.Location = new Point(126, 309);
            lblTotalSoutionTime.Name = "lblTotalSoutionTime";
            lblTotalSoutionTime.Size = new Size(252, 31);
            lblTotalSoutionTime.TabIndex = 11;
            lblTotalSoutionTime.Text = "Total Soution Time: ";
            lblTotalSoutionTime.Visible = false;
            // 
            // Q_AProcessing
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 661);
            Controls.Add(lblCR);
            Controls.Add(gbAnswers);
            Controls.Add(lblVersion);
            Controls.Add(btnNext);
            Controls.Add(pnlQeustionNumber);
            Controls.Add(pnlLablApp);
            Controls.Add(pbResult);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(btnReset);
            Controls.Add(gbProgressTrack);
            Controls.Add(lblTotalSoutionTime);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "Q_AProcessing";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Q&A";
            Load += Q_AProcessing_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pbQuesionPicture).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            pnlLablApp.ResumeLayout(false);
            pnlLablApp.PerformLayout();
            pnlQeustionNumber.ResumeLayout(false);
            pnlQeustionNumber.PerformLayout();
            gbAnswers.ResumeLayout(false);
            gbAnswers.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pbResult).EndInit();
            gbProgressTrack.ResumeLayout(false);
            gbProgressTrack.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Panel panel2;
        private Panel pnlProgressTrack;
        private Panel pnlLablApp;
        private Label lbl10Questions;
        private Panel pnlQeustionNumber;
        private Label lblQuestionNumber;
        private Label label1;
        private Label lblQuestionText;
        private PictureBox pbQuesionPicture;
        private Label lblProgressTrack;
        private ProgressBar pbTrack;
        private Label lblPercentage;
        private Label lblValueOfPercentage;
        private Button btnNext;
        private Label lblCounter;
        private System.Windows.Forms.Timer TmCounter;
        private Button btnReset;
        private Label lblNumberOfTrueAnswers;
        private Label lblCR;
        private Label lblVersion;
        private RadioButton rbAnswer2;
        private RadioButton rbAnswer3;
        private RadioButton rbAnswer4;
        private RadioButton rbNoneAnswer;
        private GroupBox gbAnswers;
        private RadioButton rbAnswer1;
        private PictureBox pbResult;
        private GroupBox gbProgressTrack;
        private Label lblUserName;
        private Label lblTotalSoutionTime;
    }
}