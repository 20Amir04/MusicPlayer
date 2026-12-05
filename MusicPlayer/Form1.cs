using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.ComponentModel;
using System.Threading.Tasks;
using System.IO;
using WMPLib;
using TagLib;

namespace MusicPlayer
{
    public partial class MusicPlayer : Form
    {
        string[] paths, files;
        private TrackItem? currentTrack;
        private bool isRepeat = false;
        private Image? defaultCover;
        private Image? currentCover;

        public MusicPlayer()
        {
            InitializeComponent();
            closeButton.MouseEnter += OnMouseEnterCloseButton;
            closeButton.MouseLeave += OnMouseLeaveCloseButton;
            defaultCover = pictureBoxAlbmCover.Image;

            trackBar1.Value = 100;

            RoundControl(pnlPlayer, 14);
            RoundControl(pnlPlaylist, 14);
            RoundControl(pictureBoxAlbmCover, 14);
            RoundControl(btnPlayPause, 30);
            RoundControl(btnAddSong, 14);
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

        Bitmap imgPlay = Properties.Resources.PlayIcon;
        Bitmap imgPause = Properties.Resources.PauseIcon;

        private void btnPlayPause_Click(object sender, EventArgs e)
        {
            if (flowLayoutPlaylist.Controls.Count == 0)
            {
                return;
            }

            if (currentTrack == null)
            {
                if (flowLayoutPlaylist.Controls[0] is TrackItem track)
                {
                    PlayTrack(track);
                }
            }

            if (player.playState == WMPPlayState.wmppsPlaying)
            {
                btnPlayPause.Image = imgPlay;
                player.Ctlcontrols.pause();
            }
            else
            {
                btnPlayPause.Image = new Bitmap(imgPause, new Size(36, 36));
                player.Ctlcontrols.play();
            }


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
                    using var audio = TagLib.File.Create(paths[i]);

                    string title = audio.Tag.Title
                        ?? Path.GetFileNameWithoutExtension(files[i]);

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
                    track.FilePath = paths[i];

                    track.AutoSize = false;
                    track.Margin = new Padding(0, 0, 0, 4);

                    track.Width = flowLayoutPlaylist.Width - SystemInformation.VerticalScrollBarWidth;

                    string artist = audio.Tag.FirstPerformer
                        ?? "Unknown Artist";

                    string duration = audio.Properties.Duration.ToString(@"mm\:ss");

                    track.SetTrackInfo(title, artist, duration);

                    track.DeleteRequested += Track_DeleteRequested;
                    track.Click += Track_Click;
  
                    flowLayoutPlaylist.Controls.Add(track);

                    UpdateTrackNumbers();
                }
            }
        }

        private void PlayTrack(TrackItem track)
        {
            currentTrack?.SetPlaying(false);
            
            currentTrack = track;

            lblTitle.Text = track.SongTitle;
            lblArtist.Text = track.SongArtist;

            btnPlayPause.Image = new Bitmap(imgPause, new Size(36, 36));
            player.URL = track.FilePath;
            player.Ctlcontrols.play();

            UpdateAlbumCover(track.FilePath);
        }

        private void Track_Click(object sender, EventArgs e)
        {
            if (sender is TrackItem track)
            {
                PlayTrack(track);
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

            pictureBoxAlbmCover.Image = defaultCover;

            if (sender is TrackItem track)
            {
                if (track == currentTrack)
                {
                    currentTrack = null;
                    
                    player.Ctlcontrols.stop();

                    lblTitle.Text = "Song";
                    lblArtist.Text = "Artist";

                    lblCurrentTime.Text = "00:00";
                    lblSongDuration.Text = "00:00";

                    btnPlayPause.Image = imgPlay;
                }
                flowLayoutPlaylist.Controls.Remove(track);
                track.Dispose();
                currentCover?.Dispose();
                currentCover = null;
            }

            UpdateTrackNumbers();
        }

        private void lblTitle_Click(object sender, EventArgs e)
        {

        }

        private void player_Enter(object sender, EventArgs e)
        {

        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (currentTrack == null)
            {
                return;
            }

            int currentIndex = flowLayoutPlaylist.Controls.IndexOf(currentTrack);

            int nextIndex = currentIndex + 1;

            if (nextIndex >= flowLayoutPlaylist.Controls.Count)
            {
                nextIndex = 0;
            }

            if (flowLayoutPlaylist.Controls.Count > 0 && flowLayoutPlaylist.Controls[nextIndex] is TrackItem nextTrack)
            {
                PlayTrack(nextTrack);
            }
        }

        private void btnPrevious_Click(object sender, EventArgs e)
        {
            if (currentTrack == null)
            {
                return;
            }

            int currentIndex = flowLayoutPlaylist.Controls.IndexOf(currentTrack);

            int previousIndex = currentIndex - 1;

            if (currentIndex > 0)
            {
                if (flowLayoutPlaylist.Controls[previousIndex] is TrackItem previousTrack)
                {
                    PlayTrack(previousTrack);
                }
            }

        }

        private void btnRepeat_Click(object sender, EventArgs e)
        {
            isRepeat = !isRepeat;

            player.settings.setMode("loop", isRepeat);

            if (isRepeat)
            {
                btnRepeat.BackColor = Color.FromArgb(41, 32, 57);
            }
            else
            {
                btnRepeat.BackColor = Color.FromArgb(25, 25, 29);
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (currentTrack == null)
            {
                return;
            }

            if (player.playState == WMPPlayState.wmppsPlaying)
            {
                prgsBarFull.Maximum = (int)player.Ctlcontrols.currentItem.duration;
                prgsBarFull.Value = (int)player.Ctlcontrols.currentPosition;
            }

            if (player.currentMedia != null)
            {
                lblCurrentTime.Text = player.Ctlcontrols.currentPositionString;
                lblSongDuration.Text = player.currentMedia.durationString;
            }

        }

        private void trackBar1_Scroll(object sender, EventArgs e)
        {
            player.settings.volume = trackBar1.Value;

            lblVolume.Text = trackBar1.Value + "%";
        }

        private void prgsBarFull_MouseDown(object sender, MouseEventArgs e)
        {
            player.Ctlcontrols.currentPosition = player.currentMedia.duration * e.X / prgsBarFull.Width;
        }

        private void player_PlayStateChange(object sender, AxWMPLib._WMPOCXEvents_PlayStateChangeEvent e)
        {
            currentTrack?.SetPlaying(e.newState == (int)WMPPlayState.wmppsPlaying);

            if (e.newState == (int)WMPPlayState.wmppsMediaEnded)
            {
                if (!isRepeat)
                {
                    BeginInvoke(new Action(() => btnNext.PerformClick()));
                }
            }
        }

        private void UpdateTrackNumbers()
        {
            int number = 1;

            foreach(Control control in flowLayoutPlaylist.Controls)
            {
                if (control is TrackItem track)
                {
                    track.SetTrackNumber(number);
                    number++;
                }
            }

            lblTracksCount.Text = $"{number - 1} tracks";
        }

        private void UpdateAlbumCover(string filePath)
        {
            pictureBoxAlbmCover.Image = defaultCover;

            currentCover?.Dispose();
            currentCover = null;

            using var audio = TagLib.File.Create(filePath);

            if (audio.Tag.Pictures.Length > 0)
            {
                byte[] imageData = audio.Tag.Pictures[0].Data.Data;

                using MemoryStream ms = new MemoryStream(imageData);
                using Image image = Image.FromStream(ms);

                currentCover = new Bitmap(image);

                pictureBoxAlbmCover.Image = currentCover;
            }
        }
    }
}
