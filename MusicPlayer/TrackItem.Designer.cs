namespace MusicPlayer
{
    partial class TrackItem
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblNumber = new Label();
            lblTrackName = new Label();
            lblArtistTrack = new Label();
            lblTrackDuration = new Label();
            btnRemoveFromList = new Button();
            SuspendLayout();
            // 
            // lblNumber
            // 
            lblNumber.AutoSize = true;
            lblNumber.Font = new Font("Franklin Gothic Medium Cond", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblNumber.ForeColor = Color.FromArgb(160, 160, 170);
            lblNumber.Location = new Point(11, 6);
            lblNumber.Name = "lblNumber";
            lblNumber.Size = new Size(22, 17);
            lblNumber.TabIndex = 0;
            lblNumber.Text = "01";
            lblNumber.Click += lblNumber_Click;
            // 
            // lblTrackName
            // 
            lblTrackName.AutoSize = true;
            lblTrackName.Font = new Font("Franklin Gothic Medium Cond", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTrackName.ForeColor = Color.FromArgb(160, 160, 170);
            lblTrackName.Location = new Point(55, 6);
            lblTrackName.Name = "lblTrackName";
            lblTrackName.Size = new Size(29, 17);
            lblTrackName.TabIndex = 1;
            lblTrackName.Text = "Title";
            lblTrackName.Click += lblTrackName_Click;
            // 
            // lblArtistTrack
            // 
            lblArtistTrack.AutoSize = true;
            lblArtistTrack.Font = new Font("Franklin Gothic Medium Cond", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblArtistTrack.ForeColor = Color.FromArgb(160, 160, 170);
            lblArtistTrack.Location = new Point(293, 6);
            lblArtistTrack.Name = "lblArtistTrack";
            lblArtistTrack.Size = new Size(34, 17);
            lblArtistTrack.TabIndex = 2;
            lblArtistTrack.Text = "Artist";
            // 
            // lblTrackDuration
            // 
            lblTrackDuration.AutoSize = true;
            lblTrackDuration.Font = new Font("Franklin Gothic Medium Cond", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTrackDuration.ForeColor = Color.FromArgb(160, 160, 170);
            lblTrackDuration.Location = new Point(501, 6);
            lblTrackDuration.Name = "lblTrackDuration";
            lblTrackDuration.Size = new Size(49, 17);
            lblTrackDuration.TabIndex = 3;
            lblTrackDuration.Text = "duration";
            // 
            // btnRemoveFromList
            // 
            btnRemoveFromList.Cursor = Cursors.Hand;
            btnRemoveFromList.FlatAppearance.BorderSize = 0;
            btnRemoveFromList.FlatAppearance.MouseDownBackColor = Color.FromArgb(41, 32, 57);
            btnRemoveFromList.FlatAppearance.MouseOverBackColor = Color.FromArgb(47, 32, 57);
            btnRemoveFromList.FlatStyle = FlatStyle.Flat;
            btnRemoveFromList.Font = new Font("Franklin Gothic Medium Cond", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnRemoveFromList.ForeColor = Color.FromArgb(160, 160, 170);
            btnRemoveFromList.Location = new Point(568, 0);
            btnRemoveFromList.Name = "btnRemoveFromList";
            btnRemoveFromList.Size = new Size(29, 29);
            btnRemoveFromList.TabIndex = 4;
            btnRemoveFromList.Text = "—";
            btnRemoveFromList.UseVisualStyleBackColor = true;
            btnRemoveFromList.Click += btnRemoveFromList_Click;
            // 
            // TrackItem
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(25, 25, 29);
            Controls.Add(btnRemoveFromList);
            Controls.Add(lblTrackDuration);
            Controls.Add(lblArtistTrack);
            Controls.Add(lblTrackName);
            Controls.Add(lblNumber);
            Name = "TrackItem";
            Size = new Size(590, 30);
            Load += TrackItem_Load;
            MouseEnter += TrackItem_MouseEnter;
            MouseLeave += TrackItem_MouseLeave;
            MouseMove += TrackItem_MouseMove;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblNumber;
        private Label lblTrackName;
        private Label lblArtistTrack;
        private Label lblTrackDuration;
        private Button btnRemoveFromList;
    }
}
