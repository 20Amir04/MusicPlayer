using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.ComponentModel;

namespace MusicPlayer
{
    public partial class TrackItem : UserControl
    {
        public event EventHandler DeleteRequested;
        public string TrackTitle => lblTrackName.Text;
        private bool isPlaying = false;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string FilePath { get; set; }

        public TrackItem()
        {
            InitializeComponent();

            lblNumber.Click += TrackLine_Click;
            lblTrackName.Click += TrackLine_Click;
            lblArtistTrack.Click += TrackLine_Click;
            lblTrackDuration.Click += TrackLine_Click;

            lblNumber.MouseEnter += TrackItem_MouseEnter;
            lblTrackName.MouseEnter += TrackItem_MouseEnter;
            lblArtistTrack.MouseEnter += TrackItem_MouseEnter;
            lblTrackDuration.MouseEnter += TrackItem_MouseEnter;

            lblNumber.MouseLeave += TrackItem_MouseLeave;
            lblTrackName.MouseLeave += TrackItem_MouseLeave;
            lblArtistTrack.MouseLeave += TrackItem_MouseLeave;
            lblTrackDuration.MouseLeave += TrackItem_MouseLeave;
        }

        public string SongTitle => lblTrackName.Text;
        public string SongArtist => lblArtistTrack.Text;
        public void SetTrackInfo(string title, string artist, string duration)
        {
            lblTrackName.Text = title;
            lblArtistTrack.Text = artist;
            lblTrackDuration.Text = duration;
        }

        private void lblNumber_Click(object sender, EventArgs e)
        {

        }

        private void TrackItem_Load(object sender, EventArgs e)
        {

        }

        private void TrackItem_Click(object sender, EventArgs e)
        {

        }

        private void btnRemoveFromList_Click(object sender, EventArgs e)
        {
            DeleteRequested?.Invoke(this, EventArgs.Empty);
        }

        private void lblTrackName_Click(object sender, EventArgs e)
        {

        }

        private void TrackLine_Click(object sender, EventArgs e)
        {
            OnClick(e);
        }

        public void SetTrackNumber(int number)
        {
            lblNumber.Text = number.ToString("D2");
        }

        private void TrackItem_MouseMove(object sender, MouseEventArgs e)
        {
        }

        private void TrackItem_MouseEnter(object sender, EventArgs e)
        {
            if (!isPlaying)
            {
                BackColor = Color.FromArgb(41, 32, 57);
            }
        }

        private void TrackItem_MouseLeave(object sender, EventArgs e)
        {
            if (!ClientRectangle.Contains(PointToClient(Cursor.Position)))
            {
                if (!isPlaying)
                {
                    BackColor = Color.FromArgb(25, 25, 29);
                }
            }
        }

        public void SetPlaying(bool playing)
        {
            isPlaying = playing;

            if (isPlaying)
            {
                BackColor = Color.FromArgb(42, 35, 61);
            }
            else
            {
                BackColor = Color.FromArgb(25, 25, 29);
            }
        }
    }
}
