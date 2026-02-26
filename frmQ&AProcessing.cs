using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Metrics;
using System.Drawing;
using System.Media;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TrackBar;
//8hrs TOTAL WORK
namespace Q_A_X
{
    public partial class Q_AProcessing : Form
    {
    
        public Q_AProcessing(string Username)
        {
            InitializeComponent();
            TmCounter.Start();
            lblCounter.Visible = true;
            lblUserName.Text += Username;
            Counter = TotalTimeForExam;

           // ReadySoundEffect();

        }
        private void ReadySoundEffect() 
        { 
        string path = Path.Combine(Application.StartupPath, "Sounds", "path.wav");
        SoundPlayer player = new SoundPlayer(path);
        player.Play();
        }

        private short CurrentQuestionNumber = 0;
        private short NumberOfTrueAnswers = 0;
        private short NumberOfQuestions = 0;
        private bool AnswerAlreadyChecked = false;

        private string CurrentAnswerChecked = "";

        private int TotalTimeForExam = 120;
        int Counter = 0;
          
        private enum enUserResult { Passed, Failed };

        private List<QuestionList> AllQuestions;
        public class QuestionList
        {
            public int QuestionNumber { get; set; }
            public string Question { get; set; }
            public string ImageOfQuesion { get; set; }
            public bool isVisiblePictureBox { get; set; }
            public string FirstAnswer { get; set; }
            public string SecondAnswer { get; set; }
            public string ThirdAnswer { get; set; }
            public string ForthAnswer { get; set; }
            public string TrueAnswer { get; set; }


        }
        internal static class clsQuestionList
        {

            public static List<QuestionList> Questions()// Mix Between Vector And Class c++
            {
                return new List<QuestionList> 
            {
                new QuestionList
                {
                 QuestionNumber=1,
                 Question="How Many Of Cars In Picture ?[Medium]",
                 FirstAnswer  ="1",
                 SecondAnswer ="2",
                 ThirdAnswer  ="5",
                 ForthAnswer  ="7",
                 TrueAnswer   ="5",//c
                 ImageOfQuesion="5Cars.jpg",
                 isVisiblePictureBox=true
                 },
                new QuestionList
                {
                 QuestionNumber=2,
                 Question="3+8/2-3+1 ?[Easy]",
                 FirstAnswer  ="5",
                 SecondAnswer ="3.5",
                 ThirdAnswer  ="-5",
                 ForthAnswer  ="-3.5",
                 TrueAnswer   ="5",//a
                 ImageOfQuesion="Math.jpg",
                 isVisiblePictureBox=true

                   },
                new QuestionList
                {
                 QuestionNumber=3,
                 Question="From right side ?[Medium]",
                 FirstAnswer  ="3",
                 SecondAnswer ="4",
                 ThirdAnswer  ="Both",
                 ForthAnswer  ="None",
                 TrueAnswer   ="4",//b
                 ImageOfQuesion="3or4.png",
                 isVisiblePictureBox=true

                   },
                new QuestionList
                {
                 QuestionNumber=4,
                 Question="Which man is carrying the most weight?[Medium]",
                 FirstAnswer  ="A",
                 SecondAnswer ="B",
                 ThirdAnswer  ="C",
                 ForthAnswer  ="All Answers is Correct",
                 TrueAnswer   ="B",//b
                 ImageOfQuesion="Weight.png",
                 isVisiblePictureBox=true

                   },
               
                new QuestionList
                {
                 QuestionNumber=5,
                 Question="How many dots do you see?[Easy]",
                 FirstAnswer  ="10",
                 SecondAnswer ="11",
                 ThirdAnswer  ="12",
                 ForthAnswer  ="8",
                 TrueAnswer   ="10",//a
                 ImageOfQuesion="10dots.jpg",
                    isVisiblePictureBox=true

                   },
             

            };

            }

        }
        private void Q_AProcessing_Load(object sender, EventArgs e)
        {
            AllQuestions = clsQuestionList.Questions();
            LoadNewQuestion();

        }
        private void LoadNewQuestion()
        {
            AnswerAlreadyChecked = false;

            if (IsEndOfProgram())
            {
                return;
            }
            else
            { 
                ClearAnswers();
                QuestionList Question = AllQuestions[CurrentQuestionNumber];
               
                lblQuestionText.Text = Question.Question;
                lblQuestionNumber.Text = Question.QuestionNumber.ToString();
                rbAnswer1.Text = Question.FirstAnswer;
                rbAnswer2.Text = Question.SecondAnswer;
                rbAnswer3.Text = Question.ThirdAnswer;
                rbAnswer4.Text = Question.ForthAnswer;
                 pbQuesionPicture.Image = Image.FromFile(Path.Combine(Application.StartupPath, "Icons", Question.ImageOfQuesion));
                pbQuesionPicture.Visible = Question.isVisiblePictureBox;
               

            }
        }
        private void LoadCurrentAnswer(QuestionList Question)
        {
            if (rbAnswer1.Checked)
            {
                CurrentAnswerChecked = rbAnswer1.Text;
                return;
            }
            if (rbAnswer2.Checked)
            {
                CurrentAnswerChecked = rbAnswer2.Text;
                return;
            }
            if (rbAnswer3.Checked)
            {
                CurrentAnswerChecked = rbAnswer3.Text;
                return;
            }
            if (rbAnswer4.Checked)
            {
                CurrentAnswerChecked = rbAnswer4.Text;
                return;
            }
            if (rbNoneAnswer.Checked)
            {
                CurrentAnswerChecked = "";
                return;
            }


        }
        private void ClearAnswers()
        {
            rbAnswer1.Checked = false;
            rbAnswer2.Checked = false;
            rbAnswer3.Checked = false;
            rbAnswer4.Checked = false;
            rbNoneAnswer.Checked = false;

            CurrentAnswerChecked = "";



        }
        private void IsTrueAnswer()
        {
            if (AnswerAlreadyChecked)
                return;

            QuestionList Question = AllQuestions[CurrentQuestionNumber];
            LoadCurrentAnswer(Question);

            if (CurrentAnswerChecked == Question.TrueAnswer)
            {
                NumberOfTrueAnswers++;
            }
            AnswerAlreadyChecked = true;
        }
        private void NextQuestionProcess()
        {
            AnswerAlreadyChecked = false;

            CurrentQuestionNumber++;
            LoadNewQuestion();

            pbTrack.Value += 20;
            lblValueOfPercentage.Text = pbTrack.Value.ToString();
       

        }
        private void btnNext_Click(object sender, EventArgs e)
        {

            if (IsEndOfProgram())
                return;

            IsTrueAnswer();
            NextQuestionProcess();

        }
       


        private void TmCounter_Tick(object sender, EventArgs e)
        { 
        
            if (Counter > 0)
            {
                Counter--;

                int Minutes = Counter / 60;
                int Seconds = Counter % 60;

                lblCounter.Text = $"{Minutes:00}:{Seconds:00}";
                if (Minutes == 0 & Seconds <= 10)
                {
                    lblCounter.ForeColor = Color.Red;
                }
            }
            else
            {
                TmCounter.Enabled = false;
                System.Media.SystemSounds.Beep.Play();
                EndAndPrintResult();
            }
        }
        private void lblCounter_Click(object sender, EventArgs e)
        {

        }

        private void PlayWinSoundResult()
        {
            string path = Path.Combine(Application.StartupPath, "Sounds", "Path");
            SoundPlayer player = new SoundPlayer(path);
            player.Play();

        }
        private void PlayLoseSoundResult()
        {
            string path = Path.Combine(Application.StartupPath, "Sounds", "Paht");
            SoundPlayer player = new SoundPlayer(path);
            player.Play();

        }

         private bool IsEndOfProgram()
        {
            if (CurrentQuestionNumber >= AllQuestions.Count)
            {

                EndAndPrintResult();
                TmCounter.Stop();
                return true;
            }
            return false;
        }
        private void PrintResult()
        {
            if (NumberOfTrueAnswers >= AllQuestions.Count / 2.0)
            {
         
                pbResult.Image = Image.FromFile(Path.Combine(Application.StartupPath, "Icons", "passed.png"));
                
                //PlayWinSoundResult();

                lblQuestionText.Text = "Grade: " + enUserResult.Passed;
                lblQuestionText.ForeColor = Color.Green;
            }
            else
            {
              
                pbResult.Image = Image.FromFile(Path.Combine(Application.StartupPath, "Icons", "Lose.png"));

              //  PlayLoseSoundResult();

                lblQuestionText.Text = "Grade: " + enUserResult.Failed;
                lblQuestionText.ForeColor = Color.Red;

            }


        }
        private void EndAndPrintResult()
        {
            MessageBox.Show("End !");
            PrintResult();
            KillQuestionScreen();
            PrintCalculateSpentTime();
        }
        private void KillQuestionScreen()
        {

          

            pnlQeustionNumber.Visible = false;

            lbl10Questions.Text = "Result Screen";

            btnReset.Visible = true;

            gbAnswers.Visible = false;

            lblNumberOfTrueAnswers.Visible = true;

            lblNumberOfTrueAnswers.Text += NumberOfTrueAnswers.ToString();

            btnNext.Visible = false;

             
            pbQuesionPicture.Image = Image.FromFile(Path.Combine(Application.StartupPath, "Icons", "result.jpg"));

            pbResult.Visible = true;

            lblUserName.Visible = true;

            lblTotalSoutionTime.Visible = true;

        }
        private int CalculateSpentTimeInSec()
        {
      
            return TotalTimeForExam-Counter; 
        }
        private void PrintCalculateSpentTime()
        {
            lblTotalSoutionTime.Text += "("+(CalculateSpentTimeInSec() / 60).ToString() + ") min and (" + (CalculateSpentTimeInSec() % 60).ToString()+") sec";
        }
        private void ResetProgram()
        {
            ReviveQuestionScreen();

            AllQuestions = clsQuestionList.Questions();
            LoadNewQuestion();

            TmCounter.Start();
        }
        private void ReviveQuestionScreen()
        {
            CurrentQuestionNumber = 0;
            NumberOfTrueAnswers = 0;
            Counter = TotalTimeForExam;
            lblCounter.ForeColor = Color.Black;
            lblCounter.Text = "02:00";
            lblQuestionText.ForeColor = Color.Black;

            pnlQeustionNumber.Visible = true;
            gbAnswers.Visible = true;
            btnNext.Visible = true;
            btnReset.Visible = false;
            lblNumberOfTrueAnswers.Visible = false;
            lbl10Questions.Text = "10 Questions";
            pbResult.Visible = false;

            lblTotalSoutionTime.Text = "Spending Time:";

            pbTrack.Value = 0;
            lblValueOfPercentage.Text = "0";
            lblNumberOfTrueAnswers.Text = "Number Of True Answers: ";

        }
        private void btnReset_Click(object sender, EventArgs e)
        {
        
            ResetProgram();
         

         }
}

}