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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MusicPlayer));
            panel1 = new Panel();
            closeButton = new PictureBox();
            LogoLab = new Label();
            Icon = new PictureBox();
            pnlPlayer = new Panel();
            btnRepeat = new Button();
            btnNext = new Button();
            btnPlayPause = new Button();
            btnPrevious = new Button();
            lblArtist = new Label();
            lblTitle = new Label();
            lblNowPlaying = new Label();
            pictureBoxAlbmCover = new PictureBox();
            pnlPlaylist = new Panel();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)closeButton).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Icon).BeginInit();
            pnlPlayer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxAlbmCover).BeginInit();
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
            // btnRepeat
            // 
            btnRepeat.Cursor = Cursors.Hand;
            btnRepeat.FlatAppearance.BorderSize = 0;
            btnRepeat.FlatAppearance.MouseDownBackColor = Color.FromArgb(41, 32, 57);
            btnRepeat.FlatAppearance.MouseOverBackColor = Color.FromArgb(34, 34, 40);
            resources.ApplyResources(btnRepeat, "btnRepeat");
            btnRepeat.Name = "btnRepeat";
            btnRepeat.UseVisualStyleBackColor = true;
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
            // 
            // btnPlayPause
            // 
            btnPlayPause.BackColor = Color.FromArgb(167, 139, 250);
            btnPlayPause.Cursor = Cursors.Hand;
            btnPlayPause.FlatAppearance.BorderSize = 0;
            btnPlayPause.FlatAppearance.MouseDownBackColor = Color.FromArgb(41, 32, 57);
            btnPlayPause.FlatAppearance.MouseOverBackColor = Color.FromArgb(47, 32, 57);
            resources.ApplyResources(btnPlayPause, "btnPlayPause");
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
            resources.ApplyResources(pnlPlaylist, "pnlPlaylist");
            pnlPlaylist.Name = "pnlPlaylist";
            pnlPlaylist.Paint += pnlPlaylist_Paint;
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
            ((System.ComponentModel.ISupportInitialize)pictureBoxAlbmCover).EndInit();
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
    }
}
