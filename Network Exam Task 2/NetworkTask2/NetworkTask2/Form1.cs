using System;
using System.Collections.Generic;
using System.Drawing;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Windows.Forms;
using System.IO;

namespace NetworkTask2Client
{
    // Define the delegate for safe UI updates
    public delegate void DelegateMessage(string message);

    public partial class Form1 : Form
    {
        // --- HARDCODED NETWORK DEFAULTS ---
        private const int DefaultServerPort = 5000;
        private IPEndPoint serverEP = new IPEndPoint(IPAddress.Parse("127.0.0.1"), DefaultServerPort);
        private UdpClient? udpClient;
        private IPEndPoint? localEP;

        // --- P2P STATE MANAGEMENT ---
        private IPEndPoint? remoteEP = null;
        private string _loggedInUsername = string.Empty;

        // --- COMMAND CONSTANTS ---
        private const string AuthPrefix = "AUTH:";
        private const string RegisterAction = "REGISTER";
        private const string LookupCommand = "LOOKUP";
        private const string LogoutCommand = "LOGOUT";
        private const string FoundPrefix = "FOUND:";
        private const string NotFoundPrefix = "NOTFOUND";
        private const string InvitePrefix = "INVITE:";
        private const string AcceptInvitePrefix = "ACCEPT_INVITE:";
        private const string TextPrefix = "TEXT:";
        private const string DisconnectPrefix = "DISCONNECT:"; // NEW P2P DISCONNECT COMMAND

        // --- CHAT INVITATION STATE ---
        private string _invitingUser = string.Empty;

        // --- CONSTRUCTOR & UI State ---
        public Form1()
        {
            InitializeComponent();
            this.Text = "UDP P2P Chat Client";
            SetControlState(false);
            btnConnect.Enabled = true;
            btnRegister.Enabled = true;
            textUsername.Text = "Alice";
            textPassword.Text = "pass123";
            textFriendUsername.Text = "Bob";
        }

        private void SetControlState(bool connected)
        {
            textUsername.ReadOnly = connected;
            textPassword.ReadOnly = connected;
            btnConnect.Enabled = !connected;
            btnRegister.Enabled = !connected;
            btnDisconnect.Enabled = connected;
            textFriendUsername.Enabled = connected;

            // P2P Chat State
            textMessage.Enabled = remoteEP != null;
            btnSendInvite.Enabled = connected && remoteEP == null;
            btnSend.Enabled = remoteEP != null;
            btnSendFile.Enabled = remoteEP != null;
            btnSendImage.Enabled = remoteEP != null;
            btnEndChat.Enabled = remoteEP != null; // NEW button state
        }

        private void AdjustHorizontalScroll()
        {
            listMessages.TopIndex = listMessages.Items.Count - 1;
        }

        // --- BUTTON HANDLERS ---

        private void btnConnect_Click(object sender, EventArgs e)
        {
            try
            {
                string username = textUsername.Text.Trim();
                string password = textPassword.Text;

                if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                    throw new ArgumentException("Username and Password are required for login.");

                if (udpClient != null) btnDisconnect_Click(sender, e);

                remoteEP = null;

                // Explicitly bind to IPAddress.Any on port 0 for OS to pick the port.
                localEP = new IPEndPoint(IPAddress.Any, 0);
                udpClient = new UdpClient(localEP);
                localEP = udpClient.Client.LocalEndPoint as IPEndPoint;

                if (localEP == null)
                {
                    throw new Exception("Could not determine local endpoint after binding.");
                }

                // Start listening for messages asynchronously
                udpClient.BeginReceive(new AsyncCallback(ReceiveCallback), null);

                // Send Authentication Request to the server
                string authMessage = $"{AuthPrefix}{username}:{password}";
                byte[] authBytes = Encoding.ASCII.GetBytes(authMessage);
                udpClient.Send(authBytes, authBytes.Length, serverEP);

                listMessages.Items.Add($"--- Attempting LOGIN for {username} on {localEP.Address}:{localEP.Port} with Server at {serverEP.Address}. ---");
                AdjustHorizontalScroll();
            }
            catch (Exception ex)
            {
                if (udpClient != null)
                {
                    udpClient.Close();
                    udpClient.Dispose();
                }
                MessageBox.Show("Connection Error: " + ex.Message);
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            try
            {
                string username = textUsername.Text.Trim();
                string password = textPassword.Text;

                if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                    throw new ArgumentException("Username and Password are required for registration.");

                if (udpClient == null)
                {
                    localEP = new IPEndPoint(IPAddress.Any, 0);
                    udpClient = new UdpClient(localEP);
                    localEP = udpClient.Client.LocalEndPoint as IPEndPoint;
                }

                string registerMessage = $"{AuthPrefix}{RegisterAction}:{username}:{password}";
                byte[] regBytes = Encoding.ASCII.GetBytes(registerMessage);
                udpClient.Send(regBytes, regBytes.Length, serverEP);

                listMessages.Items.Add($"--- Sent REGISTRATION request for {username} to Server. ---");
                AdjustHorizontalScroll();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Registration Error: " + ex.Message);
            }
        }

        private void btnDisconnect_Click(object? sender, EventArgs? e)
        {
            // First, end any active chat session
            btnEndChat_Click(null, null);

            if (udpClient != null)
            {
                try
                {
                    if (!string.IsNullOrEmpty(_loggedInUsername))
                    {
                        string logoutMessage = $"{LogoutCommand}:{_loggedInUsername}";
                        byte[] logoutBytes = Encoding.ASCII.GetBytes(logoutMessage);
                        udpClient.Send(logoutBytes, logoutBytes.Length, serverEP);
                        listMessages.Items.Add($"Sent LOGOUT request for {_loggedInUsername}.");
                    }

                    udpClient.Close();
                    udpClient.Dispose();
                    udpClient = null;

                    _loggedInUsername = string.Empty;

                    listMessages.Items.Add("--- Disconnected from the Network. ---");
                    SetControlState(false);
                }
                catch (Exception ex)
                {
                    listMessages.Items.Add("Disconnect Error: " + ex.Message);
                }
            }
        }

        private void btnSendInvite_Click(object sender, EventArgs e)
        {
            if (udpClient == null || serverEP == null || string.IsNullOrEmpty(_loggedInUsername))
            {
                MessageBox.Show("You must be logged in to send invites.", "Invite Error");
                return;
            }

            string friendUsername = textFriendUsername.Text.Trim();

            if (string.IsNullOrWhiteSpace(friendUsername))
            {
                MessageBox.Show("Please enter a Friend's Username to invite.", "Input Error");
                return;
            }

            string inviteMessage = $"{InvitePrefix}{friendUsername}:{_loggedInUsername}";

            try
            {
                byte[] inviteBytes = Encoding.ASCII.GetBytes(inviteMessage);
                udpClient.Send(inviteBytes, inviteBytes.Length, serverEP);
                listMessages.Items.Add($"[{DateTime.Now.ToShortTimeString()}] Sent chat INVITE to server for '{friendUsername}'. Waiting for acceptance...");
                btnSendInvite.Enabled = false;
            }
            catch (Exception ex)
            {
                listMessages.Items.Add("Error sending invite request: " + ex.Message);
                btnSendInvite.Enabled = true;
            }
            finally
            {
                AdjustHorizontalScroll();
            }
        }

        private void btnEndChat_Click(object? sender, EventArgs? e)
        {
            if (remoteEP == null)
            {
                // Already disconnected, just ensure state is correct
                SetControlState(true);
                return;
            }

            string friendUsername = textFriendUsername.Text.Trim();
            string disconnectMsg = $"{DisconnectPrefix}{_loggedInUsername}";

            // 1. Send the DISCONNECT command directly to the peer
            SendP2PMessage(disconnectMsg);

            // 2. Perform local cleanup
            HandleP2PDisconnection(friendUsername);
        }

        private void btnSend_Click(object sender, EventArgs e)
        {
            string message = textMessage.Text.Trim();
            if (string.IsNullOrEmpty(message)) return;

            // FIX: Send only the message text, the prefix already identifies the type
            SendP2PMessage($"{TextPrefix}{message}");
            textMessage.Clear();
            listMessages.Items.Add($"[Me]: {message}");
            AdjustHorizontalScroll();
        }

        private void btnSendFile_Click(object sender, EventArgs e)
        {
            MessageBox.Show("File sending functionality is not fully implemented in this example.");
        }

        private void btnSendImage_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Image sending functionality is not fully implemented in this example.");
        }

        private void SendP2PMessage(string fullMessage)
        {
            if (udpClient == null || remoteEP == null)
            {
                MessageBox.Show("P2P connection not established. Send an invite first.", "Chat Error");
                return;
            }

            try
            {
                byte[] sendBytes = Encoding.ASCII.GetBytes(fullMessage);
                udpClient.Send(sendBytes, sendBytes.Length, remoteEP);
            }
            catch (Exception ex)
            {
                listMessages.Items.Add("❌ Error sending P2P message: " + ex.Message);
            }
        }

        private void HandleP2PDisconnection(string friendUsername)
        {
            remoteEP = null;
            SetControlState(true); // Transition to the 'logged in, no chat' state
            listMessages.Items.Add($"[{DateTime.Now.ToShortTimeString()}] 🟡 Disconnected from {friendUsername}. Chat session ended.");
            AdjustHorizontalScroll();
        }

        private void ReceiveCallback(IAsyncResult ar)
        {
            IPEndPoint? senderEP = null;
            if (udpClient == null) return;

            try
            {
                byte[] receivedBytes = udpClient.EndReceive(ar, ref senderEP);
                string receivedMessage = Encoding.ASCII.GetString(receivedBytes);

                this.Invoke((MethodInvoker)delegate
                {
                    HandleReceivedMessage(receivedMessage, senderEP);
                });
            }
            catch (ObjectDisposedException) { /* Client shutting down */ }
            catch (Exception ex)
            {
                this.Invoke((MethodInvoker)delegate
                {
                    listMessages.Items.Add($"❌ Receive Error: {ex.Message}");
                });
            }
            finally
            {
                if (udpClient != null)
                {
                    udpClient.BeginReceive(new AsyncCallback(ReceiveCallback), null);
                }
            }
        }

        private void HandleReceivedMessage(string receivedMessage, IPEndPoint? senderEP)
        {
            if (senderEP == null) return;

            // --- 1. HANDLE SERVER REPLY ---
            if (senderEP.Equals(serverEP))
            {
                // ... (Existing server response handling) ...
                if (receivedMessage.StartsWith("OK:LOGIN_SUCCESS:"))
                {
                    _loggedInUsername = receivedMessage.Substring("OK:LOGIN_SUCCESS:".Length);
                    listMessages.Items.Add($"✅ Login Successful. Welcome, {_loggedInUsername}.");
                    SetControlState(true);
                }
                else if (receivedMessage.StartsWith("OK:REGISTERED_ACCOUNT"))
                {
                    listMessages.Items.Add("✅ Registration Successful. You can now log in.");
                }
                else if (receivedMessage.StartsWith("ERROR:"))
                {
                    listMessages.Items.Add("❌ Server Error: " + receivedMessage.Substring("ERROR:".Length));
                    btnDisconnect_Click(null, null);
                }
                else if (receivedMessage.StartsWith(InvitePrefix) && receivedMessage.Length > InvitePrefix.Length)
                {
                    _invitingUser = receivedMessage.Substring(InvitePrefix.Length);
                    DialogResult result = MessageBox.Show($"User '{_invitingUser}' wants to chat with you. Accept?", "Chat Invitation Received", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (result == DialogResult.Yes)
                    {
                        string acceptMsg = $"{AcceptInvitePrefix}{_invitingUser}:{_loggedInUsername}";
                        byte[] acceptBytes = Encoding.ASCII.GetBytes(acceptMsg);
                        udpClient!.Send(acceptBytes, acceptBytes.Length, serverEP);
                        listMessages.Items.Add($"[{DateTime.Now.ToShortTimeString()}] Accepted invite from '{_invitingUser}'. Waiting for address lookup...");
                        textFriendUsername.Text = _invitingUser;
                    }
                    else
                    {
                        listMessages.Items.Add($"[{DateTime.Now.ToShortTimeString()}] Rejected invite from '{_invitingUser}'.");
                    }
                }
                else if (receivedMessage.StartsWith(FoundPrefix))
                {
                    string[] parts = receivedMessage.Substring(FoundPrefix.Length).Split(':');
                    if (parts.Length == 2 && IPAddress.TryParse(parts[0], out IPAddress? friendIp) && int.TryParse(parts[1], out int friendPort))
                    {
                        remoteEP = new IPEndPoint(friendIp, friendPort);
                        SetControlState(true);
                        listMessages.Items.Add($"[{DateTime.Now.ToShortTimeString()}] 🟢 P2P connection established with {textFriendUsername.Text.Trim()} at {remoteEP}!");
                    }
                }
                else if (receivedMessage.StartsWith(NotFoundPrefix))
                {
                    listMessages.Items.Add($"[{DateTime.Now.ToShortTimeString()}] 🔴 Friend not found or chat invitation failed.");
                    btnSendInvite.Enabled = true;
                }
            }
            // --- 2. HANDLE P2P CHAT MESSAGE ---
            else if (remoteEP != null && senderEP.Equals(remoteEP))
            {
                if (receivedMessage.StartsWith(TextPrefix))
                {
                    // FIX: Extract only the message content after the TextPrefix
                    string messageContent = receivedMessage.Substring(TextPrefix.Length);
                    listMessages.Items.Add($"[{textFriendUsername.Text.Trim()}]: {messageContent}"); // Display with friend's name
                }
                else if (receivedMessage.StartsWith(DisconnectPrefix))
                {
                    // Peer sent DISCONNECT. Perform local cleanup.
                    string disconnectorUsername = receivedMessage.Substring(DisconnectPrefix.Length);
                    HandleP2PDisconnection(disconnectorUsername);
                    listMessages.Items.Add($"[{DateTime.Now.ToShortTimeString()}] 🟡 {disconnectorUsername} has ended the chat session.");
                }
            }

            AdjustHorizontalScroll();
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            btnDisconnect_Click(null, null);
        }
    }
}