namespace NetworkTask2Server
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
            btnStart = new System.Windows.Forms.Button();
            btnStop = new System.Windows.Forms.Button();
            listServerLog = new System.Windows.Forms.ListBox();
            listActiveUsers = new System.Windows.Forms.ListBox();
            labelLog = new System.Windows.Forms.Label();
            labelActiveUsers = new System.Windows.Forms.Label();
            labelUserCount = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnStart
            // 
            btnStart.Location = new System.Drawing.Point(12, 12);
            btnStart.Name = "btnStart";
            btnStart.Size = new System.Drawing.Size(100, 35);
            btnStart.TabIndex = 0;
            btnStart.Text = "Start Server";
            btnStart.UseVisualStyleBackColor = true;
            btnStart.Click += new System.EventHandler(this.btnStart_Click);
            // 
            // btnStop
            // 
            btnStop.Enabled = false;
            btnStop.Location = new System.Drawing.Point(128, 12);
            btnStop.Name = "btnStop";
            btnStop.Size = new System.Drawing.Size(100, 35);
            btnStop.TabIndex = 1;
            btnStop.Text = "Stop Server";
            btnStop.UseVisualStyleBackColor = true;
            btnStop.Click += new System.EventHandler(this.btnStop_Click);
            // 
            // listServerLog
            // 
            listServerLog.FormattingEnabled = true;
            listServerLog.HorizontalScrollbar = true;
            listServerLog.ItemHeight = 15;
            listServerLog.Location = new System.Drawing.Point(12, 85);
            listServerLog.Name = "listServerLog";
            listServerLog.Size = new System.Drawing.Size(350, 334);
            listServerLog.TabIndex = 2;
            // 
            // listActiveUsers
            // 
            listActiveUsers.FormattingEnabled = true;
            listActiveUsers.ItemHeight = 15;
            listActiveUsers.Location = new System.Drawing.Point(380, 85);
            listActiveUsers.Name = "listActiveUsers";
            listActiveUsers.Size = new System.Drawing.Size(200, 304);
            listActiveUsers.TabIndex = 3;
            // 
            // labelLog
            // 
            labelLog.AutoSize = true;
            labelLog.Location = new System.Drawing.Point(12, 67);
            labelLog.Name = "labelLog";
            labelLog.Size = new System.Drawing.Size(65, 15);
            labelLog.TabIndex = 4;
            labelLog.Text = "Server Log:";
            // 
            // labelActiveUsers
            // 
            labelActiveUsers.AutoSize = true;
            labelActiveUsers.Location = new System.Drawing.Point(380, 67);
            labelActiveUsers.Name = "labelActiveUsers";
            labelActiveUsers.Size = new System.Drawing.Size(74, 15);
            labelActiveUsers.TabIndex = 5;
            labelActiveUsers.Text = "Active Users:";
            // 
            // labelUserCount
            // 
            labelUserCount.AutoSize = true;
            labelUserCount.Location = new System.Drawing.Point(380, 404);
            labelUserCount.Name = "labelUserCount";
            labelUserCount.Size = new System.Drawing.Size(83, 15);
            labelUserCount.TabIndex = 6;
            labelUserCount.Text = "Active Users: 0";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(594, 441);
            this.Controls.Add(this.labelUserCount);
            this.Controls.Add(this.labelActiveUsers);
            this.Controls.Add(this.labelLog);
            this.Controls.Add(this.listActiveUsers);
            this.Controls.Add(this.listServerLog);
            this.Controls.Add(this.btnStop);
            this.Controls.Add(this.btnStart);
            this.Name = "Form1";
            this.Text = "UDP Name Server";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.ServerForm_FormClosing);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Button btnStop;
        private System.Windows.Forms.ListBox listServerLog;
        private System.Windows.Forms.ListBox listActiveUsers;
        private System.Windows.Forms.Label labelLog;
        private System.Windows.Forms.Label labelActiveUsers;
        private System.Windows.Forms.Label labelUserCount;
    }
}