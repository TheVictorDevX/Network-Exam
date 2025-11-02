using System.ComponentModel;
using System.Net.Http;
using System.Threading;
using System.Net;
using System;
using System.IO;

namespace NetworkTask1
{
    // The model that holds the state of a single download task.
    internal class DownloadTask : INotifyPropertyChanged, IDisposable
    {
        public event PropertyChangedEventHandler PropertyChanged;

        // HttpClient is created per task to manage specific headers/timeouts per download.
        public HttpClient Client { get; }

        // Cancellation Token Source. Replaced on Resume operation.
        public CancellationTokenSource Cts { get; set; } = new CancellationTokenSource();

        public string Url { get; set; }

        private string _location;
        public string Location
        {
            get => _location;
            set
            {
                if (_location != value)
                {
                    _location = value;
                    OnPropertyChanged(nameof(Location));
                }
            }
        }

        private string _fullPath;
        public string FullPath
        {
            get => _fullPath;
            set
            {
                if (_fullPath != value)
                {
                    _fullPath = value;
                    OnPropertyChanged(nameof(FullPath));
                    // Update FileName whenever FullPath changes
                    OnPropertyChanged(nameof(FileName));
                }
            }
        }

        // Read-only property for UI binding to the file name
        public string FileName
        {
            get
            {
                if (!string.IsNullOrEmpty(FullPath))
                {
                    return System.IO.Path.GetFileName(FullPath);
                }
                return string.Empty;
            }
        }

        private int _progress;
        public int Progress
        {
            get => _progress;
            set
            {
                if (_progress != value)
                {
                    _progress = value;
                    OnPropertyChanged(nameof(Progress));
                }
            }
        }

        private string _status = "Pending";
        public string Status
        {
            get => _status;
            set
            {
                if (_status != value)
                {
                    _status = value;
                    OnPropertyChanged(nameof(Status));
                    // Update CanPause when Status changes
                    OnPropertyChanged(nameof(CanPause));
                }
            }
        }

        public bool CanPause => Status == "Downloading";

        public DownloadTask()
        {
            // Configure security protocol for older server compatibility (optional)
            ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12 | System.Net.SecurityProtocolType.Tls11 | System.Net.SecurityProtocolType.Tls;

            // HttpClient instance
            Client = new HttpClient(new HttpClientHandler());

            // Set professional headers
            Client.DefaultRequestHeaders.Add("User-Agent", "CustomTransferManager/1.0");
            Client.DefaultRequestHeaders.Add("Accept", "*/*");
        }

        // Exposed as 'internal' for updates from Form1 (Move/Rename)
        internal virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public void Dispose()
        {
            Client?.Dispose();
            Cts?.Dispose();
        }
    }
}