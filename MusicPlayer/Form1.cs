using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.ComponentModel;
using System.Threading.Tasks;
using System.IO;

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
            RoundControl(btnAddSong, 14);
        }

        string[] paths, files;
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

        private void lblVolume_Click(object sender, EventArgs e)
        {

        }

        private void lblTracks_Click(object sender, EventArgs e)
        {

        }

        private void trackItem1_Load(object sender, EventArgs e)
        {

        }

        private void flowLayoutPlaylist_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnAddSong_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
           
            ofd.Multiselect = true;
            ofd.Filter = "Audio files|*.mp3;*.wav;*.flac*.m4a";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                files = ofd.SafeFileNames;
                paths = ofd.FileNames;
                
                for (int i = 0; i < files.Length; i++)
                {

                    string title = Path.GetFileNameWithoutExtension(files[i]);

                    if (Track_Exists(title))
                    {
                        MessageBox.Show(
                            "Track already exists in the Playlist.",
                            "Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error
                        );

                        continue;
                    }

                   TrackItem track = new TrackItem();

                    track.SetTrackInfo(
                        Path.GetFileNameWithoutExtension(files[i]),
                        "Unknown Artist",
                        "--:--"
                        );

                

                    flowLayoutPlaylist.Controls.Add(track);

                    track.DeleteRequested += Track_DeleteRequested;
                }
            }
        }

        private bool Track_Exists(string title)
        {
            foreach (Control control in flowLayoutPlaylist.Controls)
            {
                if (control is TrackItem track)
                {
                    if (string.Equals(track.TrackTitle, title, StringComparison.OrdinalIgnoreCase))
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        private void Track_DeleteRequested(object sender, EventArgs e)
        {
            if (sender is TrackItem track)
            {
                flowLayoutPlaylist.Controls.Remove(track);
                track.Dispose();
            }
        }
    }
}
