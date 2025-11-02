namespace NetworkTask2Client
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
            labelUsername = new Label();
            textUsername = new TextBox();
            labelPassword = new Label();
            textPassword = new TextBox();
            btnConnect = new Button();
            btnRegister = new Button();
            btnDisconnect = new Button();
            labelFriendUsername = new Label();
            textFriendUsername = new TextBox();
            btnSendInvite = new Button();
            btnEndChat = new Button();
            listMessages = new ListBox();
            textMessage = new TextBox();
            btnSend = new Button();
            btnSendFile = new Button();
            btnSendImage = new Button();
            SuspendLayout();
            // 
            // labelUsername
            // 
            labelUsername.AutoSize = true;
            labelUsername.Location = new Point(12, 15);
            labelUsername.Name = "labelUsername";
            labelUsername.Size = new Size(90, 15);
            labelUsername.TabIndex = 0;
            labelUsername.Text = "Your Username:";
            // 
            // textUsername
            // 
            textUsername.Location = new Point(120, 12);
            textUsername.Name = "textUsername";
            textUsername.Size = new Size(100, 23);
            textUsername.TabIndex = 1;
            // 
            // labelPassword
            // 
            labelPassword.Location = new Point(12, 45);
            labelPassword.Name = "labelPassword";
            labelPassword.Size = new Size(100, 23);
            labelPassword.TabIndex = 2;
            labelPassword.Text = "Password:";
            // 
            // textPassword
            // 
            textPassword.Location = new Point(120, 42);
            textPassword.Name = "textPassword";
            textPassword.PasswordChar = '*';
            textPassword.Size = new Size(100, 23);
            textPassword.TabIndex = 3;
            // 
            // btnConnect
            // 
            btnConnect.Location = new Point(280, 12);
            btnConnect.Name = "btnConnect";
            btnConnect.Size = new Size(75, 23);
            btnConnect.TabIndex = 4;
            btnConnect.Text = "Login";
            btnConnect.Click += btnConnect_Click;
            // 
            // btnRegister
            // 
            btnRegister.Location = new Point(365, 12);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(75, 23);
            btnRegister.TabIndex = 5;
            btnRegister.Text = "Register";
            btnRegister.Click += btnRegister_Click;
            // 
            // btnDisconnect
            // 
            btnDisconnect.Location = new Point(450, 12);
            btnDisconnect.Name = "btnDisconnect";
            btnDisconnect.Size = new Size(75, 23);
            btnDisconnect.TabIndex = 6;
            btnDisconnect.Text = "Logout";
            btnDisconnect.Click += btnDisconnect_Click;
            // 
            // labelFriendUsername
            // 
            labelFriendUsername.Location = new Point(12, 85);
            labelFriendUsername.Name = "labelFriendUsername";
            labelFriendUsername.Size = new Size(100, 23);
            labelFriendUsername.TabIndex = 7;
            labelFriendUsername.Text = "Friend's Username:";
            // 
            // textFriendUsername
            // 
            textFriendUsername.Location = new Point(120, 82);
            textFriendUsername.Name = "textFriendUsername";
            textFriendUsername.Size = new Size(100, 23);
            textFriendUsername.TabIndex = 8;
            // 
            // btnSendInvite
            // 
            btnSendInvite.Location = new Point(280, 82);
            btnSendInvite.Name = "btnSendInvite";
            btnSendInvite.Size = new Size(75, 23);
            btnSendInvite.TabIndex = 9;
            btnSendInvite.Text = "Send Chat Invite";
            btnSendInvite.Click += btnSendInvite_Click;
            // 
            // btnEndChat
            // 
            btnEndChat.Location = new Point(400, 82);
            btnEndChat.Name = "btnEndChat";
            btnEndChat.Size = new Size(120, 23);
            btnEndChat.TabIndex = 10;
            btnEndChat.Text = "End Chat";
            btnEndChat.UseVisualStyleBackColor = true;
            btnEndChat.Click += btnEndChat_Click;
            // 
            // listMessages
            // 
            listMessages.ItemHeight = 15;
            listMessages.Location = new Point(12, 120);
            listMessages.Name = "listMessages";
            listMessages.Size = new Size(586, 244);
            listMessages.TabIndex = 11;
            // 
            // textMessage
            // 
            textMessage.Location = new Point(12, 385);
            textMessage.Name = "textMessage";
            textMessage.Size = new Size(400, 23);
            textMessage.TabIndex = 12;
            // 
            // btnSend
            // 
            btnSend.Location = new Point(420, 385);
            btnSend.Name = "btnSend";
            btnSend.Size = new Size(75, 23);
            btnSend.TabIndex = 13;
            btnSend.Text = "Send Text";
            btnSend.Click += btnSend_Click;
            // 
            // btnSendFile
            // 
            btnSendFile.Location = new Point(420, 415);
            btnSendFile.Name = "btnSendFile";
            btnSendFile.Size = new Size(75, 23);
            btnSendFile.TabIndex = 14;
            btnSendFile.Text = "Send File";
            btnSendFile.Click += btnSendFile_Click;
            // 
            // btnSendImage
            // 
            btnSendImage.Location = new Point(497, 415);
            btnSendImage.Name = "btnSendImage";
            btnSendImage.Size = new Size(85, 23);
            btnSendImage.TabIndex = 15;
            btnSendImage.Text = "Send Image";
            btnSendImage.Click += btnSendImage_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(605, 451);
            Controls.Add(labelUsername);
            Controls.Add(textUsername);
            Controls.Add(labelPassword);
            Controls.Add(textPassword);
            Controls.Add(btnConnect);
            Controls.Add(btnRegister);
            Controls.Add(btnDisconnect);
            Controls.Add(labelFriendUsername);
            Controls.Add(textFriendUsername);
            Controls.Add(btnSendInvite);
            Controls.Add(btnEndChat);
            Controls.Add(listMessages);
            Controls.Add(textMessage);
            Controls.Add(btnSend);
            Controls.Add(btnSendFile);
            Controls.Add(btnSendImage);
            Name = "Form1";
            Text = "UDP P2P Chat Client";
            FormClosing += Form1_FormClosing;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        // Declaration of all controls
        private System.Windows.Forms.Label labelUsername;
        private System.Windows.Forms.TextBox textUsername;
        private System.Windows.Forms.Label labelPassword;
        private System.Windows.Forms.TextBox textPassword;
        private System.Windows.Forms.Button btnConnect;
        private System.Windows.Forms.Button btnRegister;
        private System.Windows.Forms.Button btnDisconnect;

        private System.Windows.Forms.Label labelFriendUsername;
        private System.Windows.Forms.TextBox textFriendUsername;
        private System.Windows.Forms.Button btnSendInvite;
        private System.Windows.Forms.Button btnEndChat; // NEW BUTTON DECLARATION

        private System.Windows.Forms.ListBox listMessages;
        private System.Windows.Forms.TextBox textMessage;
        private System.Windows.Forms.Button btnSend;
        private System.Windows.Forms.Button btnSendFile;
        private System.Windows.Forms.Button btnSendImage;
    }
}