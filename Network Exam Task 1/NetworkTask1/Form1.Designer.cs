namespace NetworkTask1
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            textBoxDownloadUrl = new TextBox();
            labelDownloadUrl = new Label();
            labelDownloadLocation = new Label();
            textBoxDownloadLocation = new TextBox();
            buttonBrowse = new Button();
            buttonDownload = new Button();
            dataGridView = new DataGridView();
            buttonPause = new Button();
            buttonResume = new Button();
            buttonStop = new Button();
            textBoxSearch = new TextBox();
            labelSearch = new Label();
            buttonRemoveAndDelete = new Button();
            buttonOpenFolder = new Button();
            buttonRename = new Button();
            buttonMove = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView).BeginInit();
            SuspendLayout();
            // 
            // textBoxDownloadUrl
            // 
            textBoxDownloadUrl.Location = new Point(12, 27);
            textBoxDownloadUrl.Name = "textBoxDownloadUrl";
            textBoxDownloadUrl.Size = new Size(347, 23);
            textBoxDownloadUrl.TabIndex = 0;
            // 
            // labelDownloadUrl
            // 
            labelDownloadUrl.AutoSize = true;
            labelDownloadUrl.Location = new Point(12, 9);
            labelDownloadUrl.Name = "labelDownloadUrl";
            labelDownloadUrl.Size = new Size(70, 15);
            labelDownloadUrl.TabIndex = 14;
            labelDownloadUrl.Text = "Source URL:";
            // 
            // labelDownloadLocation
            // 
            labelDownloadLocation.AutoSize = true;
            labelDownloadLocation.Location = new Point(12, 53);
            labelDownloadLocation.Name = "labelDownloadLocation";
            labelDownloadLocation.Size = new Size(70, 15);
            labelDownloadLocation.TabIndex = 13;
            labelDownloadLocation.Text = "Save Folder:";
            // 
            // textBoxDownloadLocation
            // 
            textBoxDownloadLocation.Location = new Point(12, 71);
            textBoxDownloadLocation.Name = "textBoxDownloadLocation";
            textBoxDownloadLocation.Size = new Size(347, 23);
            textBoxDownloadLocation.TabIndex = 1;
            // 
            // buttonBrowse
            // 
            buttonBrowse.Location = new Point(365, 71);
            buttonBrowse.Name = "buttonBrowse";
            buttonBrowse.Size = new Size(75, 23);
            buttonBrowse.TabIndex = 2;
            buttonBrowse.Text = "Browse...";
            buttonBrowse.UseVisualStyleBackColor = true;
            buttonBrowse.Click += buttonBrowse_Click;
            // 
            // buttonDownload
            // 
            buttonDownload.Location = new Point(12, 105);
            buttonDownload.Name = "buttonDownload";
            buttonDownload.Size = new Size(140, 30);
            buttonDownload.TabIndex = 3;
            buttonDownload.Text = "Start Download";
            buttonDownload.UseVisualStyleBackColor = true;
            buttonDownload.Click += buttonDownload_Click;
            // 
            // dataGridView
            // 
            dataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView.Location = new Point(12, 232);
            dataGridView.Name = "dataGridView";
            dataGridView.Size = new Size(918, 205);
            dataGridView.TabIndex = 12;
            // 
            // buttonPause
            // 
            buttonPause.Location = new Point(257, 204);
            buttonPause.Name = "buttonPause";
            buttonPause.Size = new Size(75, 23);
            buttonPause.TabIndex = 5;
            buttonPause.Text = "Pause";
            buttonPause.UseVisualStyleBackColor = true;
            buttonPause.Click += buttonPause_Click;
            // 
            // buttonResume
            // 
            buttonResume.Location = new Point(338, 204);
            buttonResume.Name = "buttonResume";
            buttonResume.Size = new Size(75, 23);
            buttonResume.TabIndex = 6;
            buttonResume.Text = "Resume";
            buttonResume.UseVisualStyleBackColor = true;
            buttonResume.Click += buttonResume_Click;
            // 
            // buttonStop
            // 
            buttonStop.Location = new Point(419, 204);
            buttonStop.Name = "buttonStop";
            buttonStop.Size = new Size(75, 23);
            buttonStop.TabIndex = 7;
            buttonStop.Text = "Stop";
            buttonStop.UseVisualStyleBackColor = true;
            buttonStop.Click += buttonStop_Click;
            // 
            // textBoxSearch
            // 
            textBoxSearch.Location = new Point(12, 204);
            textBoxSearch.Name = "textBoxSearch";
            textBoxSearch.Size = new Size(239, 23);
            textBoxSearch.TabIndex = 4;
            textBoxSearch.TextChanged += textBoxSearch_TextChanged;
            // 
            // labelSearch
            // 
            labelSearch.AutoSize = true;
            labelSearch.Location = new Point(12, 186);
            labelSearch.Name = "labelSearch";
            labelSearch.Size = new Size(108, 15);
            labelSearch.TabIndex = 12;
            labelSearch.Text = "Filter by File Name:";
            // 
            // buttonRemoveAndDelete
            // 
            buttonRemoveAndDelete.Location = new Point(748, 203);
            buttonRemoveAndDelete.Name = "buttonRemoveAndDelete";
            buttonRemoveAndDelete.Size = new Size(86, 23);
            buttonRemoveAndDelete.TabIndex = 8;
            buttonRemoveAndDelete.Text = "Delete File";
            buttonRemoveAndDelete.UseVisualStyleBackColor = true;
            buttonRemoveAndDelete.Click += buttonRemoveAndDelete_Click;
            // 
            // buttonOpenFolder
            // 
            buttonOpenFolder.Location = new Point(840, 203);
            buttonOpenFolder.Name = "buttonOpenFolder";
            buttonOpenFolder.Size = new Size(90, 23);
            buttonOpenFolder.TabIndex = 9;
            buttonOpenFolder.Text = "Open Folder";
            buttonOpenFolder.UseVisualStyleBackColor = true;
            buttonOpenFolder.Click += buttonOpenFolder_Click;
            // 
            // buttonRename
            // 
            buttonRename.Location = new Point(586, 203);
            buttonRename.Name = "buttonRename";
            buttonRename.Size = new Size(75, 23);
            buttonRename.TabIndex = 10;
            buttonRename.Text = "Rename";
            buttonRename.UseVisualStyleBackColor = true;
            buttonRename.Click += buttonRename_Click;
            // 
            // buttonMove
            // 
            buttonMove.Location = new Point(667, 203);
            buttonMove.Name = "buttonMove";
            buttonMove.Size = new Size(75, 23);
            buttonMove.TabIndex = 11;
            buttonMove.Text = "Move To...";
            buttonMove.UseVisualStyleBackColor = true;
            buttonMove.Click += buttonMove_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(946, 450);
            Controls.Add(buttonMove);
            Controls.Add(buttonRename);
            Controls.Add(buttonOpenFolder);
            Controls.Add(buttonRemoveAndDelete);
            Controls.Add(labelSearch);
            Controls.Add(textBoxSearch);
            Controls.Add(buttonStop);
            Controls.Add(buttonResume);
            Controls.Add(buttonPause);
            Controls.Add(dataGridView);
            Controls.Add(buttonDownload);
            Controls.Add(buttonBrowse);
            Controls.Add(textBoxDownloadLocation);
            Controls.Add(labelDownloadLocation);
            Controls.Add(labelDownloadUrl);
            Controls.Add(textBoxDownloadUrl);
            Name = "Form1";
            Text = "File Transfer Manager";
            ((System.ComponentModel.ISupportInitialize)dataGridView).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.TextBox textBoxDownloadUrl;
        private System.Windows.Forms.Label labelDownloadUrl;
        private System.Windows.Forms.Label labelDownloadLocation;
        private System.Windows.Forms.TextBox textBoxDownloadLocation;
        private System.Windows.Forms.Button buttonBrowse;
        private System.Windows.Forms.Button buttonDownload;
        private System.Windows.Forms.DataGridView dataGridView;
        private System.Windows.Forms.Button buttonPause;
        private System.Windows.Forms.Button buttonResume;
        private System.Windows.Forms.Button buttonStop;
        private System.Windows.Forms.TextBox textBoxSearch;
        private System.Windows.Forms.Label labelSearch;
        private System.Windows.Forms.Button buttonRemoveAndDelete;
        private System.Windows.Forms.Button buttonOpenFolder;
        private System.Windows.Forms.Button buttonRename;
        private System.Windows.Forms.Button buttonMove;
    }
}