using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace NetworkTask2Server
{
    // Delegates to communicate events back to the main UI form (Form1)
    public delegate void ServerLogHandler(string message);
    public delegate void UserListUpdateHandler(Dictionary<string, IPEndPoint> users);

    public class UdpNameServer
    {
        // Events to notify the UI (Form1)
        public event ServerLogHandler? OnLogMessage;
        public event UserListUpdateHandler? OnUserListUpdated;

        private const int ServerPort = 5000;
        private UdpClient? udpListener;

        // --- COMMAND CONSTANTS ---
        private const string AuthPrefix = "AUTH";
        private const string RegisterAction = "REGISTER";
        private const string LookupCommand = "LOOKUP";
        private const string LogoutCommand = "LOGOUT";

        // NEW INVITATION HANDSHAKE COMMANDS
        private const string InviteCommand = "INVITE";
        private const string AcceptInviteCommand = "ACCEPT_INVITE";

        // RESPONSES
        private const string FoundResponse = "FOUND";
        private const string NotFoundResponse = "NOTFOUND";


        // NEW: Dictionary to store Username -> Password for authentication (RAM memory)
        private readonly Dictionary<string, string> authenticatedUsers = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        // Dictionary to store *currently active/logged-in* Username -> Client's IPEndPoint (IP and Port)
        private readonly Dictionary<string, IPEndPoint> userRegistry = new Dictionary<string, IPEndPoint>(StringComparer.OrdinalIgnoreCase);

        // --- LIFECYCLE ---

        public void Start()
        {
            try
            {
                // NOTE: For demonstration, populate some initial test users in RAM
                if (authenticatedUsers.Count == 0)
                {
                    authenticatedUsers["Alice"] = "pass123";
                    authenticatedUsers["Bob"] = "secure";
                    OnLogMessage?.Invoke($"Loaded {authenticatedUsers.Count} test accounts (Alice, Bob).");
                }

                udpListener = new UdpClient(ServerPort);
                OnLogMessage?.Invoke($"✅ UDP Name Server started on Port {ServerPort}.");

                // Start asynchronous listening
                udpListener.BeginReceive(new AsyncCallback(ReceiveCallback), null);
            }
            catch (Exception ex)
            {
                OnLogMessage?.Invoke($"❌ Error starting server: {ex.Message}");
            }
        }

        public void Stop()
        {
            if (udpListener != null)
            {
                udpListener.Close();
                udpListener.Dispose();
                udpListener = null;
                userRegistry.Clear();
                OnUserListUpdated?.Invoke(new Dictionary<string, IPEndPoint>(userRegistry));
                OnLogMessage?.Invoke("Server stopped.");
            }
        }

        // --- RECEIVE and COMMAND PROCESSING ---

        private void ReceiveCallback(IAsyncResult ar)
        {
            IPEndPoint? clientEP = null;
            if (udpListener == null) return;

            try
            {
                byte[] receivedBytes = udpListener.EndReceive(ar, ref clientEP);
                string receivedMessage = Encoding.ASCII.GetString(receivedBytes);

                if (clientEP != null)
                {
                    ProcessCommand(receivedMessage, clientEP);
                }
            }
            catch (ObjectDisposedException) { /* Server shutting down */ }
            catch (Exception ex)
            {
                OnLogMessage?.Invoke($"❌ Error during receive: {ex.Message}");
            }
            finally
            {
                // Continue listening
                if (udpListener != null && udpListener.Client != null)
                {
                    udpListener.BeginReceive(new AsyncCallback(ReceiveCallback), null);
                }
            }
        }

        private void ProcessCommand(string message, IPEndPoint clientEP)
        {
            string response = string.Empty;
            string[] parts = message.Split(new char[] { ':' }, StringSplitOptions.RemoveEmptyEntries);
            string command = parts.Length > 0 ? parts[0].ToUpper() : string.Empty;

            OnLogMessage?.Invoke($"Rcv from {clientEP}: {message}");

            lock (userRegistry)
            {
                switch (command)
                {
                    case AuthPrefix:
                        HandleAuth(parts, clientEP, ref response);
                        break;

                    case LogoutCommand:
                        HandleLogout(parts, ref response);
                        break;

                    case LookupCommand:
                        HandleLookup(parts, clientEP, ref response);
                        break;

                    case InviteCommand:
                        // Format: INVITE:RecipientUsername:SenderUsername
                        HandleInviteRequest(parts);
                        break;

                    case AcceptInviteCommand:
                        // Format: ACCEPT_INVITE:SenderUsername:RecipientUsername
                        HandleAcceptInvite(parts);
                        break;

                    default:
                        response = "ERROR:INVALID_COMMAND";
                        break;
                }
            }

            if (!string.IsNullOrEmpty(response))
            {
                SendResponse(response, clientEP);
            }
        }

        // --- HANDLER IMPLEMENTATIONS ---

        private void HandleAuth(string[] parts, IPEndPoint clientEP, ref string response)
        {
            // AUTH:REGISTER:Username:Password (Requires 4 parts)
            if (parts.Length > 1 && parts[1].ToUpper() == RegisterAction && parts.Length >= 4)
            {
                string regUsername = parts[2];
                string regPassword = parts[3];

                if (authenticatedUsers.ContainsKey(regUsername))
                {
                    response = "ERROR:USER_EXISTS";
                    OnLogMessage?.Invoke($"[REG] Attempt to register existing user '{regUsername}' from {clientEP}.");
                }
                else
                {
                    authenticatedUsers[regUsername] = regPassword;
                    response = "OK:REGISTERED_ACCOUNT";
                    OnLogMessage?.Invoke($"[REG] New user '{regUsername}' registered.");
                }
            }
            // AUTH:Username:Password (LOGIN: Requires 3 parts)
            else if (parts.Length >= 3)
            {
                string loginUsername = parts[1];
                string loginPassword = parts[2];

                if (authenticatedUsers.TryGetValue(loginUsername, out string? storedPassword) && storedPassword == loginPassword)
                {
                    if (userRegistry.ContainsKey(loginUsername))
                    {
                        response = "ERROR:ALREADY_ONLINE";
                        OnLogMessage?.Invoke($"[AUTH] User '{loginUsername}' already logged in.");
                    }
                    else
                    {
                        // Store the client's dynamically assigned IP and Port
                        userRegistry[loginUsername] = clientEP;
                        response = $"OK:LOGIN_SUCCESS:{loginUsername}";
                        OnLogMessage?.Invoke($"[AUTH] User '{loginUsername}' logged in at {clientEP}. Active: {userRegistry.Count}");
                        OnUserListUpdated?.Invoke(new Dictionary<string, IPEndPoint>(userRegistry));
                    }
                }
                else
                {
                    response = "ERROR:INVALID_CREDENTIALS";
                    OnLogMessage?.Invoke($"[AUTH] Failed login for user '{loginUsername}'.");
                }
            }
            else
            {
                response = "ERROR:AUTH_FORMAT";
            }
        }

        private void HandleLogout(string[] parts, ref string response)
        {
            // LOGOUT:Username
            string logoutUsername = parts.Length > 1 ? parts[1] : string.Empty;
            if (userRegistry.Remove(logoutUsername))
            {
                response = "OK:LOGGED_OUT";
                OnLogMessage?.Invoke($"[LOGOUT] User '{logoutUsername}' logged out. Active: {userRegistry.Count}");
                OnUserListUpdated?.Invoke(new Dictionary<string, IPEndPoint>(userRegistry));
            }
            else
            {
                response = "OK:LOGGED_OUT_N/A";
            }
        }

        private void HandleLookup(string[] parts, IPEndPoint clientEP, ref string response)
        {
            // LOOKUP:FriendUsername
            string lookupUsername = parts.Length > 1 ? parts[1] : string.Empty;
            if (!string.IsNullOrEmpty(lookupUsername) && userRegistry.TryGetValue(lookupUsername, out IPEndPoint? friendEP))
            {
                response = $"{FoundResponse}:{friendEP.Address}:{friendEP.Port}";
                OnLogMessage?.Invoke($"[LKP] User '{lookupUsername}' found. Sending EP to {clientEP}.");
            }
            else
            {
                response = NotFoundResponse;
                OnLogMessage?.Invoke($"[LKP] User '{lookupUsername}' not found in active registry. Replying to {clientEP}.");
            }
        }

        // --- INVITATION HANDSHAKE LOGIC ---

        private void HandleInviteRequest(string[] parts)
        {
            // Format: INVITE:RecipientUsername:SenderUsername 
            if (parts.Length < 3) return;

            string recipientUsername = parts[1];
            string senderUsername = parts[2];

            // 1. Check if recipient is online
            if (userRegistry.TryGetValue(recipientUsername, out IPEndPoint? recipientEP))
            {
                // 2. Relay the invitation message to the recipient (C2). 
                string relayMessage = $"{InviteCommand}:{senderUsername}";
                SendResponse(relayMessage, recipientEP);
                OnLogMessage?.Invoke($"[INVITE] Relayed INVITE from {senderUsername} to {recipientUsername} at {recipientEP}.");
            }
            else
            {
                // 3. Inform the sender (C1) that the recipient is offline
                if (userRegistry.TryGetValue(senderUsername, out IPEndPoint? senderEP))
                {
                    SendResponse(NotFoundResponse, senderEP);
                }
                OnLogMessage?.Invoke($"[INVITE] Failed to invite {recipientUsername}, user offline/not found.");
            }
        }

        private void HandleAcceptInvite(string[] parts)
        {
            // Format: ACCEPT_INVITE:SenderUsername:RecipientUsername
            if (parts.Length < 3) return;

            string senderUsername = parts[1]; // The one who invited (C1)
            string recipientUsername = parts[2]; // The one who accepted (C2)

            // 1. Check if both users are still online and retrieve their endpoints
            if (userRegistry.TryGetValue(senderUsername, out IPEndPoint? senderEP) &&
                userRegistry.TryGetValue(recipientUsername, out IPEndPoint? recipientEP))
            {
                // 2. Mutual Lookup: Send C2's address to C1
                string responseToSender = $"{FoundResponse}:{recipientEP.Address}:{recipientEP.Port}";
                SendResponse(responseToSender, senderEP);
                OnLogMessage?.Invoke($"[ACCEPT] Sent {recipientUsername}'s EP to {senderUsername} ({senderEP}).");

                // 3. Mutual Lookup: Send C1's address to C2
                string responseToRecipient = $"{FoundResponse}:{senderEP.Address}:{senderEP.Port}";
                SendResponse(responseToRecipient, recipientEP);
                OnLogMessage?.Invoke($"[ACCEPT] Sent {senderUsername}'s EP to {recipientUsername} ({recipientEP}).");
            }
            else
            {
                OnLogMessage?.Invoke($"[ACCEPT] Mutual Lookup Failed - One or both users ({senderUsername}/{recipientUsername}) went offline.");
            }
        }


        // --- UTILITY ---

        private void SendResponse(string response, IPEndPoint destinationEP)
        {
            if (udpListener == null) return;
            try
            {
                byte[] sendBytes = Encoding.ASCII.GetBytes(response);
                udpListener.Send(sendBytes, sendBytes.Length, destinationEP);
            }
            catch (Exception)
            {
                // Non-critical: Client likely disconnected right after sending a command
            }
        }
    }
}