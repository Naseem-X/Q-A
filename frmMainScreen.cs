using System.Media;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace Q_A_X
{
    public partial class frmMainScreen : Form
    {
        private string _Username;
        public frmMainScreen()
        {
            InitializeComponent();
            tbUserName.Text = "Guest";
        }

        private void btnReady_Click(object sender, EventArgs e)
        {
            Form frm = new Q_AProcessing(_Username);
            frm.ShowDialog();

           

        }
   
        private void frmMainScreen_Load(object sender, EventArgs e)
        {

        }

        private void tbUserName_TextChanged(object sender, EventArgs e)
        {
            _Username = tbUserName.Text;
        }

        private void tbUserName_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbUserName.Text))
                tbUserName.Text = "Guest";
        }

        private void tbUserName_MouseDown(object sender, MouseEventArgs e)
        {
            tbUserName.Clear();
        }
    }
}
