using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace MusicPlayer
{
    public partial class TrackItem : UserControl
    {
        public TrackItem()
        {
            InitializeComponent();
        }

        public event EventHandler DeleteRequested;
        public string TrackTitle => lblTrackName.Text;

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

        private void btnRemoveFromList_Click(object sender, EventArgs e)
        {
            DeleteRequested?.Invoke(this, EventArgs.Empty);
        }
    }
}
