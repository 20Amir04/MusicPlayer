namespace MusicPlayer
{
    partial class MusicPlayer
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MusicPlayer));
            panel1 = new Panel();
            closeButton = new PictureBox();
            LogoLab = new Label();
            Icon = new PictureBox();
            pnlPlayer = new Panel();
            player = new AxWMPLib.AxWindowsMediaPlayer();
            lblVolume = new Label();
            trackBar1 = new TrackBar();
            lblCurrentTime = new Label();
            lblSongDuration = new Label();
            prgsBarFull = new ProgressBar();
            btnRepeat = new Button();
            btnNext = new Button();
            btnPlayPause = new Button();
            btnPrevious = new Button();
            lblArtist = new Label();
            lblTitle = new Label();
            lblNowPlaying = new Label();
            pictureBoxAlbmCover = new PictureBox();
            pnlPlaylist = new Panel();
            flowLayoutPlaylist = new FlowLayoutPanel();
            panel2 = new Panel();
            flowLayoutPanel1 = new FlowLayoutPanel();
            lblTimeSong = new Label();
            lblArtistName = new Label();
            lblSongTitle = new Label();
            lblNumberOfSong = new Label();
            btnAddSong = new Button();
            lblTracksCount = new Label();
            lblPlaylist = new Label();
            timer1 = new System.Windows.Forms.Timer(components);
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)closeButton).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Icon).BeginInit();
            pnlPlayer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)player).BeginInit();
            ((System.ComponentModel.ISupportInitialize)trackBar1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxAlbmCover).BeginInit();
            pnlPlaylist.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(closeButton);
            panel1.Controls.Add(LogoLab);
            panel1.Controls.Add(Icon);
            resources.ApplyResources(panel1, "panel1");
            panel1.Name = "panel1";
            // 
            // closeButton
            // 
            resources.ApplyResources(closeButton, "closeButton");
            closeButton.Name = "closeButton";
            closeButton.TabStop = false;
            closeButton.Click += closeButton_Click;
            // 
            // LogoLab
            // 
            resources.ApplyResources(LogoLab, "LogoLab");
            LogoLab.Name = "LogoLab";
            LogoLab.Click += label1_Click;
            // 
            // Icon
            // 
            resources.ApplyResources(Icon, "Icon");
            Icon.Name = "Icon";
            Icon.TabStop = false;
            Icon.Click += pictureBox1_Click;
            // 
            // pnlPlayer
            // 
            pnlPlayer.BackColor = Color.FromArgb(25, 25, 29);
            pnlPlayer.Controls.Add(player);
            pnlPlayer.Controls.Add(lblVolume);
            pnlPlayer.Controls.Add(trackBar1);
            pnlPlayer.Controls.Add(lblCurrentTime);
            pnlPlayer.Controls.Add(lblSongDuration);
            pnlPlayer.Controls.Add(prgsBarFull);
            pnlPlayer.Controls.Add(btnRepeat);
            pnlPlayer.Controls.Add(btnNext);
            pnlPlayer.Controls.Add(btnPlayPause);
            pnlPlayer.Controls.Add(btnPrevious);
            pnlPlayer.Controls.Add(lblArtist);
            pnlPlayer.Controls.Add(lblTitle);
            pnlPlayer.Controls.Add(lblNowPlaying);
            pnlPlayer.Controls.Add(pictureBoxAlbmCover);
            resources.ApplyResources(pnlPlayer, "pnlPlayer");
            pnlPlayer.Name = "pnlPlayer";
            pnlPlayer.Paint += panelPlayer_Paint;
            // 
            // player
            // 
            resources.ApplyResources(player, "player");
            player.Name = "player";
            player.OcxState = (AxHost.State)resources.GetObject("player.OcxState");
            player.PlayStateChange += player_PlayStateChange;
            player.Enter += player_Enter;
            // 
            // lblVolume
            // 
            resources.ApplyResources(lblVolume, "lblVolume");
            lblVolume.ForeColor = Color.FromArgb(160, 160, 170);
            lblVolume.Name = "lblVolume";
            lblVolume.Click += lblVolume_Click;
            // 
            // trackBar1
            // 
            resources.ApplyResources(trackBar1, "trackBar1");
            trackBar1.Maximum = 100;
            trackBar1.Name = "trackBar1";
            trackBar1.Scroll += trackBar1_Scroll;
            // 
            // lblCurrentTime
            // 
            resources.ApplyResources(lblCurrentTime, "lblCurrentTime");
            lblCurrentTime.ForeColor = Color.FromArgb(160, 160, 170);
            lblCurrentTime.Name = "lblCurrentTime";
            // 
            // lblSongDuration
            // 
            resources.ApplyResources(lblSongDuration, "lblSongDuration");
            lblSongDuration.ForeColor = Color.FromArgb(160, 160, 170);
            lblSongDuration.Name = "lblSongDuration";
            // 
            // prgsBarFull
            // 
            prgsBarFull.BackColor = Color.FromArgb(43, 43, 50);
            prgsBarFull.ForeColor = SystemColors.ControlDarkDark;
            resources.ApplyResources(prgsBarFull, "prgsBarFull");
            prgsBarFull.Name = "prgsBarFull";
            prgsBarFull.MouseDown += prgsBarFull_MouseDown;
            // 
            // btnRepeat
            // 
            btnRepeat.Cursor = Cursors.Hand;
            btnRepeat.FlatAppearance.BorderSize = 0;
            btnRepeat.FlatAppearance.MouseDownBackColor = Color.FromArgb(41, 32, 57);
            btnRepeat.FlatAppearance.MouseOverBackColor = Color.FromArgb(34, 34, 40);
            resources.ApplyResources(btnRepeat, "btnRepeat");
            btnRepeat.Name = "btnRepeat";
            btnRepeat.UseVisualStyleBackColor = true;
            btnRepeat.Click += btnRepeat_Click;
            // 
            // btnNext
            // 
            btnNext.Cursor = Cursors.Hand;
            btnNext.FlatAppearance.BorderSize = 0;
            btnNext.FlatAppearance.MouseDownBackColor = Color.FromArgb(41, 32, 57);
            btnNext.FlatAppearance.MouseOverBackColor = Color.FromArgb(34, 34, 40);
            resources.ApplyResources(btnNext, "btnNext");
            btnNext.Name = "btnNext";
            btnNext.UseVisualStyleBackColor = true;
            btnNext.Click += btnNext_Click;
            // 
            // btnPlayPause
            // 
            btnPlayPause.BackColor = Color.FromArgb(167, 139, 250);
            resources.ApplyResources(btnPlayPause, "btnPlayPause");
            btnPlayPause.Cursor = Cursors.Hand;
            btnPlayPause.FlatAppearance.BorderSize = 0;
            btnPlayPause.FlatAppearance.MouseDownBackColor = Color.FromArgb(41, 32, 57);
            btnPlayPause.FlatAppearance.MouseOverBackColor = Color.FromArgb(47, 32, 57);
            btnPlayPause.Name = "btnPlayPause";
            btnPlayPause.UseVisualStyleBackColor = false;
            btnPlayPause.Click += btnPlayPause_Click;
            // 
            // btnPrevious
            // 
            btnPrevious.Cursor = Cursors.Hand;
            btnPrevious.FlatAppearance.BorderSize = 0;
            btnPrevious.FlatAppearance.MouseDownBackColor = Color.FromArgb(41, 32, 57);
            btnPrevious.FlatAppearance.MouseOverBackColor = Color.FromArgb(34, 34, 40);
            resources.ApplyResources(btnPrevious, "btnPrevious");
            btnPrevious.Name = "btnPrevious";
            btnPrevious.UseVisualStyleBackColor = true;
            btnPrevious.Click += btnPrevious_Click;
            // 
            // lblArtist
            // 
            resources.ApplyResources(lblArtist, "lblArtist");
            lblArtist.Name = "lblArtist";
            // 
            // lblTitle
            // 
            resources.ApplyResources(lblTitle, "lblTitle");
            lblTitle.Name = "lblTitle";
            lblTitle.Click += lblTitle_Click;
            // 
            // lblNowPlaying
            // 
            resources.ApplyResources(lblNowPlaying, "lblNowPlaying");
            lblNowPlaying.ForeColor = Color.FromArgb(167, 139, 250);
            lblNowPlaying.Name = "lblNowPlaying";
            // 
            // pictureBoxAlbmCover
            // 
            pictureBoxAlbmCover.BackColor = Color.FromArgb(47, 32, 57);
            resources.ApplyResources(pictureBoxAlbmCover, "pictureBoxAlbmCover");
            pictureBoxAlbmCover.Name = "pictureBoxAlbmCover";
            pictureBoxAlbmCover.TabStop = false;
            // 
            // pnlPlaylist
            // 
            pnlPlaylist.BackColor = Color.FromArgb(25, 25, 29);
            pnlPlaylist.Controls.Add(flowLayoutPlaylist);
            pnlPlaylist.Controls.Add(panel2);
            pnlPlaylist.Controls.Add(btnAddSong);
            pnlPlaylist.Controls.Add(lblTracksCount);
            pnlPlaylist.Controls.Add(lblPlaylist);
            resources.ApplyResources(pnlPlaylist, "pnlPlaylist");
            pnlPlaylist.Name = "pnlPlaylist";
            pnlPlaylist.Paint += pnlPlaylist_Paint;
            // 
            // flowLayoutPlaylist
            // 
            resources.ApplyResources(flowLayoutPlaylist, "flowLayoutPlaylist");
            flowLayoutPlaylist.Name = "flowLayoutPlaylist";
            flowLayoutPlaylist.Paint += flowLayoutPlaylist_Paint;
            // 
            // panel2
            // 
            panel2.Controls.Add(flowLayoutPanel1);
            panel2.Controls.Add(lblTimeSong);
            panel2.Controls.Add(lblArtistName);
            panel2.Controls.Add(lblSongTitle);
            panel2.Controls.Add(lblNumberOfSong);
            resources.ApplyResources(panel2, "panel2");
            panel2.Name = "panel2";
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.BackColor = Color.FromArgb(160, 160, 170);
            resources.ApplyResources(flowLayoutPanel1, "flowLayoutPanel1");
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            // 
            // lblTimeSong
            // 
            resources.ApplyResources(lblTimeSong, "lblTimeSong");
            lblTimeSong.ForeColor = Color.FromArgb(160, 160, 170);
            lblTimeSong.Name = "lblTimeSong";
            // 
            // lblArtistName
            // 
            resources.ApplyResources(lblArtistName, "lblArtistName");
            lblArtistName.ForeColor = Color.FromArgb(160, 160, 170);
            lblArtistName.Name = "lblArtistName";
            // 
            // lblSongTitle
            // 
            resources.ApplyResources(lblSongTitle, "lblSongTitle");
            lblSongTitle.ForeColor = Color.FromArgb(160, 160, 170);
            lblSongTitle.Name = "lblSongTitle";
            // 
            // lblNumberOfSong
            // 
            lblNumberOfSong.FlatStyle = FlatStyle.Flat;
            resources.ApplyResources(lblNumberOfSong, "lblNumberOfSong");
            lblNumberOfSong.ForeColor = Color.FromArgb(160, 160, 170);
            lblNumberOfSong.Name = "lblNumberOfSong";
            // 
            // btnAddSong
            // 
            btnAddSong.BackColor = Color.FromArgb(167, 139, 250);
            btnAddSong.Cursor = Cursors.Hand;
            btnAddSong.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(btnAddSong, "btnAddSong");
            btnAddSong.ForeColor = SystemColors.ActiveCaptionText;
            btnAddSong.Name = "btnAddSong";
            btnAddSong.UseVisualStyleBackColor = false;
            btnAddSong.Click += btnAddSong_Click;
            // 
            // lblTracksCount
            // 
            resources.ApplyResources(lblTracksCount, "lblTracksCount");
            lblTracksCount.ForeColor = Color.FromArgb(160, 160, 170);
            lblTracksCount.Name = "lblTracksCount";
            lblTracksCount.Click += lblTracks_Click;
            // 
            // lblPlaylist
            // 
            resources.ApplyResources(lblPlaylist, "lblPlaylist");
            lblPlaylist.Name = "lblPlaylist";
            // 
            // timer1
            // 
            timer1.Enabled = true;
            timer1.Tick += timer1_Tick;
            // 
            // MusicPlayer
            // 
            resources.ApplyResources(this, "$this");
            AccessibleRole = AccessibleRole.None;
            AutoScaleMode = AutoScaleMode.Font;
            AutoValidate = AutoValidate.EnablePreventFocusChange;
            BackColor = SystemColors.ActiveCaptionText;
            Controls.Add(pnlPlaylist);
            Controls.Add(pnlPlayer);
            Controls.Add(panel1);
            ForeColor = SystemColors.ButtonHighlight;
            FormBorderStyle = FormBorderStyle.None;
            Name = "MusicPlayer";
            Load += Form1_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)closeButton).EndInit();
            ((System.ComponentModel.ISupportInitialize)Icon).EndInit();
            pnlPlayer.ResumeLayout(false);
            pnlPlayer.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)player).EndInit();
            ((System.ComponentModel.ISupportInitialize)trackBar1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxAlbmCover).EndInit();
            pnlPlaylist.ResumeLayout(false);
            pnlPlaylist.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private PictureBox Icon;
        private Label LogoLab;
        private PictureBox closeButton;
        private Panel pnlPlayer;
        private Panel pnlPlaylist;
        private PictureBox pictureBoxAlbmCover;
        private Label lblNowPlaying;
        private Label lblTitle;
        private Button btnPlayPause;
        private Button btnPrevious;
        private Label lblArtist;
        private Button btnRepeat;
        private Button btnNext;
        private ProgressBar prgsBarFull;
        private Label lblCurrentTime;
        private Label lblSongDuration;
        private TrackBar trackBar1;
        private Label lblVolume;
        private Label lblTracksCount;
        private Label lblPlaylist;
        private Button btnAddSong;
        private Panel panel2;
        private Label lblNumberOfSong;
        private Label lblTimeSong;
        private Label lblArtistName;
        private Label lblSongTitle;
        private FlowLayoutPanel flowLayoutPlaylist;
        private FlowLayoutPanel flowLayoutPanel1;
        private AxWMPLib.AxWindowsMediaPlayer player;
        private System.Windows.Forms.Timer timer1;
    }
}
