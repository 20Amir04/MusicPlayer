using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.ComponentModel;
using System.Threading.Tasks;

namespace MusicPlayer
{
    public partial class MusicPlayer : Form
    {
        public MusicPlayer()
        {
            InitializeComponent();
            closeButton.MouseEnter += OnMouseEnterCloseButton;
            closeButton.MouseLeave += OnMouseLeaveCloseButton;

            RoundControl(pnlPlayer, 14);
            RoundControl(pnlPlaylist, 14);
            RoundControl(pictureBoxAlbmCover, 14);
            RoundControl(btnPlayPause, 30);
        }

        private void OnMouseEnterCloseButton(object sender, EventArgs e)
        {
            closeButton.BackColor = Color.Red;
        }

        private void OnMouseLeaveCloseButton(object sender, EventArgs e)
        {
            closeButton.BackColor = Color.Black;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void closeButton_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void panelPlayer_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pnlPlaylist_Paint(object sender, PaintEventArgs e)
        {

        }

        private void RoundControl(Control control, int radius)
        {
            using GraphicsPath path = new GraphicsPath();

            int d = radius * 2;

            path.AddArc(0, 0, d, d, 180, 90);

            path.AddArc(control.Width - d, 0, d, d, 270, 90);

            path.AddArc(control.Width - d, control.Height - d, d, d, 0, 90);

            path.AddArc(0, control.Height - d, d, d, 90, 90);

            path.CloseFigure();

            control.Region = new Region(path);
        }

        private void btnPlayPause_Click(object sender, EventArgs e)
        {

        }
    }
}
