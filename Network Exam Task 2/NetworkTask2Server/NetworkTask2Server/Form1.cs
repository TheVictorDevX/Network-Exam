using System;
using System.Collections.Generic;
using System.Net;
using System.Windows.Forms;

namespace NetworkTask2Server
{
    public partial class Form1 : Form
    {
        private UdpNameServer nameServer = new UdpNameServer();

        public Form1()
        {
            InitializeComponent();
            this.Text = "UDP Name Server Control Panel";

            // Subscribe to server events
            nameServer.OnLogMessage += LogServerMessage;
            nameServer.OnUserListUpdated += UpdateActiveUserList;

            // Initial state
            btnStart.Enabled = true;
            btnStop.Enabled = false;
        }

        private void LogServerMessage(string message)
        {
            // Use Invoke to update the UI thread safely
            if (listServerLog.InvokeRequired)
            {
                listServerLog.Invoke(new ServerLogHandler(LogServerMessage), message);
            }
            else
            {
                listServerLog.Items.Add($"[{DateTime.Now.ToShortTimeString()}] {message}");
                listServerLog.TopIndex = listServerLog.Items.Count - 1; // Auto-scroll
            }
        }

        private void UpdateActiveUserList(Dictionary<string, IPEndPoint> users)
        {
            // Use Invoke to update the UI thread safely
            if (listActiveUsers.InvokeRequired)
            {
                listActiveUsers.Invoke(new UserListUpdateHandler(UpdateActiveUserList), users);
            }
            else
            {
                listActiveUsers.Items.Clear();
                foreach (var kvp in users)
                {
                    listActiveUsers.Items.Add($"{kvp.Key} -> {kvp.Value}");
                }
                labelUserCount.Text = $"Active Users: {users.Count}";
            }
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            nameServer.Start();
            btnStart.Enabled = false;
            btnStop.Enabled = true;
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            nameServer.Stop();
            btnStart.Enabled = true;
            btnStop.Enabled = false;
            listActiveUsers.Items.Clear();
            labelUserCount.Text = "Active Users: 0";
        }

        private void ServerForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            // Ensure the server stops when the form is closed
            nameServer.Stop();
        }
    }
}