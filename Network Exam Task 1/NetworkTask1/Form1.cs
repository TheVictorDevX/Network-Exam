using System;
using System.ComponentModel;
using System.Net.Http;
using System.Windows.Forms;
using System.IO;
using System.Threading.Tasks;
using System.Threading;
using System.Linq;
using System.Diagnostics;
using Microsoft.VisualBasic; // Required for Interaction.InputBox
using System.Net;
using System.Net.Http.Headers; // Required for RangeHeaderValue

namespace NetworkTask1
{
    public partial class Form1 : Form
    {
        private BindingList<DownloadTask> downloadTasks = new BindingList<DownloadTask>();
        private BindingSource downloadTasksBindingSource = new BindingSource();

        public Form1()
        {
            InitializeComponent();
            downloadTasksBindingSource.DataSource = downloadTasks;
            SetupDataGridView();
            // Using new professional control name
            textBoxSearch.TextChanged += textBoxSearch_TextChanged;
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            // Cancel any active downloads before closing
            foreach (var task in downloadTasks)
            {
                if (task.Status == "Downloading" || task.Status == "Paused")
                {
                    task.Cts.Cancel();
                }
                task.Dispose();
            }
            base.OnFormClosing(e);
        }

        private void SetupDataGridView()
        {
            dataGridView.AutoGenerateColumns = false;
            dataGridView.DataSource = downloadTasksBindingSource;

            // Clear any old columns before adding new ones
            dataGridView.Columns.Clear();

            // 1. File Name Column (File)
            DataGridViewTextBoxColumn fileNameColumn = new DataGridViewTextBoxColumn();
            fileNameColumn.DataPropertyName = "FileName";
            fileNameColumn.HeaderText = "File";
            fileNameColumn.Width = 150;
            fileNameColumn.ReadOnly = true;
            dataGridView.Columns.Add(fileNameColumn);

            // 2. Location Column (Save Location)
            DataGridViewTextBoxColumn locationColumn = new DataGridViewTextBoxColumn();
            locationColumn.DataPropertyName = "Location";
            locationColumn.HeaderText = "Save Location";
            locationColumn.Width = 150;
            locationColumn.ReadOnly = true; // <-- FIX: Set ReadOnly to true
            dataGridView.Columns.Add(locationColumn);

            // 3. URL Column (Source URL)
            DataGridViewTextBoxColumn urlColumn = new DataGridViewTextBoxColumn();
            urlColumn.DataPropertyName = "Url";
            urlColumn.HeaderText = "Source URL";
            urlColumn.Width = 200;
            urlColumn.ReadOnly = true; // <-- FIX: Set ReadOnly to true
            dataGridView.Columns.Add(urlColumn);

            // 4. Status Column 
            DataGridViewTextBoxColumn statusColumn = new DataGridViewTextBoxColumn();
            statusColumn.DataPropertyName = "Status";
            statusColumn.HeaderText = "Status";
            statusColumn.Name = "Status";
            statusColumn.Width = 100;
            statusColumn.ReadOnly = true;
            dataGridView.Columns.Add(statusColumn);

            // 5. Progress Column (Custom Progress Bar)
            DataGridViewProgressBarColumn progressColumn = new DataGridViewProgressBarColumn();
            progressColumn.DataPropertyName = "Progress";
            progressColumn.HeaderText = "Progress";
            progressColumn.Name = "Progress";
            progressColumn.Width = 100;
            progressColumn.ReadOnly = true;
            dataGridView.Columns.Add(progressColumn);


            dataGridView.RowHeadersVisible = false;
            dataGridView.AllowUserToAddRows = false;
            dataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }

        private DownloadTask GetSelectedTask()
        {
            if (dataGridView.SelectedRows.Count == 1)
            {
                return dataGridView.SelectedRows[0].DataBoundItem as DownloadTask;
            }
            return null;
        }

        private void textBoxSearch_TextChanged(object sender, EventArgs e)
        {
            string searchText = textBoxSearch.Text.Trim().ToLower();

            if (string.IsNullOrEmpty(searchText))
            {
                // Restore original list
                downloadTasksBindingSource.DataSource = downloadTasks;
            }
            else
            {
                // Filter the list
                var filtered = new BindingList<DownloadTask>(
                    downloadTasks.Where(t => t.FileName != null && t.FileName.ToLower().Contains(searchText)).ToList()
                );

                downloadTasksBindingSource.DataSource = filtered;
            }
        }

        // buttonBrowse (formerly buttonChoose)
        private void buttonBrowse_Click(object sender, EventArgs e)
        {
            FolderBrowserDialog folderDialog = new FolderBrowserDialog();
            folderDialog.Description = "Select a destination folder for file downloads:";

            if (!string.IsNullOrEmpty(textBoxDownloadLocation.Text) && System.IO.Directory.Exists(textBoxDownloadLocation.Text))
            {
                folderDialog.SelectedPath = textBoxDownloadLocation.Text;
            }

            if (folderDialog.ShowDialog() == DialogResult.OK)
            {
                textBoxDownloadLocation.Text = folderDialog.SelectedPath;
            }
        }

        // buttonDownload (formerly buttonStartDownload)
        private async void buttonDownload_Click(object sender, EventArgs e)
        {
            string fileUrl = textBoxDownloadUrl.Text.Trim();
            string downloadFolder = textBoxDownloadLocation.Text.Trim();

            if (string.IsNullOrEmpty(fileUrl) || string.IsNullOrEmpty(downloadFolder))
            {
                MessageBox.Show("Please enter a valid File URL and select a Save Folder.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string fileName;
            string fullSavePath;
            try
            {
                // Basic attempt to get file name from URL
                fileName = Path.GetFileName(new Uri(fileUrl).LocalPath);
                if (string.IsNullOrEmpty(fileName) || fileName.Equals("/"))
                {
                    // Attempt to infer file name from content headers during DownloadFileAsync if possible.
                    // For now, use a fallback name.
                    fileName = "downloaded_file";
                }
                fullSavePath = Path.Combine(downloadFolder, fileName);
            }
            catch (UriFormatException)
            {
                MessageBox.Show($"The URL format is invalid: {fileUrl}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"File path error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Ensure download directory exists
            if (!Directory.Exists(downloadFolder))
            {
                try { Directory.CreateDirectory(downloadFolder); }
                catch (Exception ex)
                {
                    MessageBox.Show($"Could not create directory: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }

            // Create a new download task object
            DownloadTask currentTask = new DownloadTask
            {
                Url = fileUrl,
                Location = downloadFolder,
                FullPath = fullSavePath,
                Progress = 0,
                Status = "Downloading"
            };

            downloadTasks.Add(currentTask);

            // Optionally clear only the URL field, keeping the Location for next download
            textBoxDownloadUrl.Clear();
            // textBoxDownloadLocation.Clear(); // Commented out to keep the path visible

            // Start the download
            await DownloadFileAsync(currentTask);
        }

        private void buttonPause_Click(object sender, EventArgs e)
        {
            DownloadTask selectedTask = GetSelectedTask();

            if (selectedTask != null && selectedTask.Status == "Downloading")
            {
                // Cancel token will trigger the OperationCanceledException in the async method,
                // which will set the status to "Paused".
                selectedTask.Cts.Cancel();
            }
            else
            {
                MessageBox.Show("Please select a currently downloading task to pause.", "Selection Error", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private async void buttonResume_Click(object sender, EventArgs e)
        {
            DownloadTask selectedTask = GetSelectedTask();

            if (selectedTask != null && selectedTask.Status == "Paused")
            {
                // Dispose of the old CancellationTokenSource and create a new one to allow resume
                selectedTask.Cts.Dispose();
                selectedTask.Cts = new CancellationTokenSource();
                await DownloadFileAsync(selectedTask);
            }
            else
            {
                MessageBox.Show("Please select a paused task to resume.", "Selection Error", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // buttonStop (formerly buttonCancel)
        private void buttonStop_Click(object sender, EventArgs e)
        {
            DownloadTask selectedTask = GetSelectedTask();

            if (selectedTask != null && (selectedTask.Status == "Downloading" || selectedTask.Status == "Paused"))
            {
                // 1. Cancel the operation
                selectedTask.Cts.Cancel();
                selectedTask.Status = "Cancelled";

                // 2. Delete the partial file
                try
                {
                    if (File.Exists(selectedTask.FullPath))
                    {
                        File.Delete(selectedTask.FullPath);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Could not delete file: {ex.Message}", "File Deletion Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            else
            {
                MessageBox.Show("Please select a downloading or paused task to stop.", "Selection Error", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // buttonRemoveAndDelete (formerly buttonDelete)
        private void buttonRemoveAndDelete_Click(object sender, EventArgs e)
        {
            DownloadTask selectedTask = GetSelectedTask();

            if (selectedTask == null)
            {
                MessageBox.Show("Please select a task to remove.", "Selection Error", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string confirmationMessage = $"Are you sure you want to stop the task, remove it from the list, and permanently delete the file '{selectedTask.FileName}' from disk?";

            var result = MessageBox.Show(confirmationMessage, "Confirm Permanent Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                // 1. Stop any active download/free resources
                if (selectedTask.Status == "Downloading" || selectedTask.Status == "Paused")
                {
                    selectedTask.Cts.Cancel();
                }

                // 2. Delete the physical file regardless of status
                try
                {
                    if (File.Exists(selectedTask.FullPath))
                    {
                        File.Delete(selectedTask.FullPath);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Could not delete file: {ex.Message}\nTask will still be removed from the list.",
                        "File Deletion Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

                // 3. Remove task from the list and dispose of resources
                if (downloadTasks.Contains(selectedTask))
                {
                    downloadTasks.Remove(selectedTask);
                }
                selectedTask.Dispose();
            }
        }

        // buttonOpenFolder (formerly buttonFind)
        private void buttonOpenFolder_Click(object sender, EventArgs e)
        {
            DownloadTask selectedTask = GetSelectedTask();

            if (selectedTask == null)
            {
                MessageBox.Show("Please select a task to open its save folder.", "Selection Error", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string path = selectedTask.FullPath;
            // Check if the file exists, if not, check the folder
            if (!File.Exists(path))
            {
                path = selectedTask.Location;
            }

            if (!Directory.Exists(selectedTask.Location))
            {
                MessageBox.Show($"Save folder not found at: {selectedTask.Location}.",
                   "Folder Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                // Open File Explorer and highlight the file/folder
                Process.Start("explorer.exe", $"/select,\"{path}\"");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Could not open the file location: {ex.Message}", "System Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonRename_Click(object sender, EventArgs e)
        {
            DownloadTask selectedTask = GetSelectedTask();

            if (selectedTask == null)
            {
                MessageBox.Show("Please select a task to rename.", "Selection Error", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (selectedTask.Status != "Completed")
            {
                MessageBox.Show($"File can only be renamed if its status is 'Completed'. Current status is '{selectedTask.Status}'.",
                                 "Rename Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string newFileName = Interaction.InputBox(
                "Enter the new file name (e.g., my_new_file.pdf):",
                "Rename File",
                selectedTask.FileName
            );

            if (string.IsNullOrWhiteSpace(newFileName) || newFileName == selectedTask.FileName)
            {
                return;
            }

            if (newFileName.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
            {
                MessageBox.Show("The file name contains invalid characters.", "Rename Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string oldFullPath = selectedTask.FullPath;
            string newFullPath = Path.Combine(selectedTask.Location, newFileName);

            if (File.Exists(newFullPath))
            {
                MessageBox.Show($"A file named '{newFileName}' already exists in the save folder.",
                                 "Rename Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                File.Move(oldFullPath, newFullPath);
                selectedTask.FullPath = newFullPath;

                this.Invoke((MethodInvoker)delegate
                {
                    dataGridView.Refresh();
                });

                MessageBox.Show($"File successfully renamed to '{newFileName}'.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to rename file: {ex.Message}", "Rename Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonMove_Click(object sender, EventArgs e)
        {
            DownloadTask selectedTask = GetSelectedTask();

            if (selectedTask == null)
            {
                MessageBox.Show("Please select a completed task to move.", "Selection Error", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (selectedTask.Status != "Completed")
            {
                MessageBox.Show($"File can only be moved if its status is 'Completed'. Current status is '{selectedTask.Status}'.",
                                 "Move Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!File.Exists(selectedTask.FullPath))
            {
                MessageBox.Show($"File not found at original location: {selectedTask.FullPath}. Cannot move file.",
                                 "File Not Found", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            using (FolderBrowserDialog folderDialog = new FolderBrowserDialog())
            {
                folderDialog.Description = $"Select the new destination folder for '{selectedTask.FileName}':";

                if (folderDialog.ShowDialog() == DialogResult.OK)
                {
                    string newFolderPath = folderDialog.SelectedPath;
                    string newFullPath = Path.Combine(newFolderPath, selectedTask.FileName);

                    if (Path.GetDirectoryName(selectedTask.FullPath).Equals(newFolderPath, StringComparison.OrdinalIgnoreCase))
                    {
                        MessageBox.Show("The selected folder is the current location. No move is necessary.",
                                         "Move Aborted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    if (File.Exists(newFullPath))
                    {
                        MessageBox.Show($"A file named '{selectedTask.FileName}' already exists in the destination folder:\n{newFolderPath}",
                                         "Move Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    try
                    {
                        File.Move(selectedTask.FullPath, newFullPath);

                        selectedTask.Location = newFolderPath;
                        selectedTask.FullPath = newFullPath;

                        this.Invoke((MethodInvoker)delegate
                        {
                            // Notify UI that location and filename may have changed
                            selectedTask.OnPropertyChanged(nameof(selectedTask.Location));
                            selectedTask.OnPropertyChanged(nameof(selectedTask.FileName));
                        });

                        MessageBox.Show($"File successfully moved to:\n{newFolderPath}", "Move Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Failed to move file: {ex.Message}", "Move Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        // IMPROVED: Resumable download logic with server range checking
        private async Task DownloadFileAsync(DownloadTask task)
        {
            var client = task.Client;
            long existingFileLength = 0;
            FileMode fileMode;

            if (File.Exists(task.FullPath))
            {
                existingFileLength = new FileInfo(task.FullPath).Length;
            }

            try
            {
                task.Status = "Downloading";

                using var request = new HttpRequestMessage(HttpMethod.Get, task.Url);

                if (existingFileLength > 0)
                {
                    // Request the remaining bytes from the server
                    request.Headers.Range = new RangeHeaderValue(existingFileLength, null);
                }

                // HttpCompletionOption.ResponseHeadersRead allows reading the stream as it arrives
                using (var response = await client.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, task.Cts.Token))
                {
                    response.EnsureSuccessStatusCode();

                    // Check if the server honored the range request
                    bool isResuming = existingFileLength > 0 && response.StatusCode == HttpStatusCode.PartialContent;

                    long totalBytesToRead = response.Content.Headers.ContentLength ?? -1;
                    long totalBytesDownloaded = existingFileLength;
                    long totalFileSize;

                    if (isResuming)
                    {
                        // Server honored the range request. We append to the file.
                        totalFileSize = existingFileLength + totalBytesToRead;
                        fileMode = FileMode.Append;
                    }
                    else
                    {
                        // Server did not honor the range request (or it was a new download). We create/overwrite.
                        if (existingFileLength > 0 && response.StatusCode != HttpStatusCode.OK)
                        {
                            // Handle cases where the server is broken, but this is a complex edge case
                        }

                        totalBytesDownloaded = 0; // Start from scratch
                        totalFileSize = totalBytesToRead;
                        fileMode = FileMode.Create;

                        // If we received the whole file from the start, delete the partial file if it existed
                        if (existingFileLength > 0 && File.Exists(task.FullPath))
                        {
                            File.Delete(task.FullPath);
                        }
                    }

                    // Calculate initial progress if resuming
                    if (totalFileSize > 0)
                    {
                        task.Progress = (int)((double)totalBytesDownloaded / totalFileSize * 100);
                    }

                    // Use FileMode.Create or FileMode.Append
                    using (var contentStream = await response.Content.ReadAsStreamAsync())
                    using (var fileStream = new FileStream(task.FullPath, fileMode, FileAccess.Write, FileShare.ReadWrite | FileShare.Delete, 8192, true))
                    {
                        var buffer = new byte[8192];
                        int bytesInBuffer;

                        while ((bytesInBuffer = await contentStream.ReadAsync(buffer, 0, buffer.Length, task.Cts.Token)) > 0)
                        {
                            // Check for cancellation (Pause/Stop)
                            task.Cts.Token.ThrowIfCancellationRequested();

                            await fileStream.WriteAsync(buffer, 0, bytesInBuffer, task.Cts.Token);
                            totalBytesDownloaded += bytesInBuffer;

                            // Update progress
                            if (totalFileSize > 0)
                            {
                                int percentage = (int)((double)totalBytesDownloaded / totalFileSize * 100);

                                this.Invoke((MethodInvoker)delegate
                                {
                                    task.Progress = percentage;
                                    // Manually refresh the DataGridView cell to update the progress bar graphics
                                    dataGridView.RefreshEdit();
                                });
                            }
                        }

                        // Final completion update
                        this.Invoke((MethodInvoker)delegate
                        {
                            task.Progress = 100;
                            task.Status = "Completed";
                            MessageBox.Show($"Download complete for: {task.FileName}", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        });
                    }
                }
            }
            catch (OperationCanceledException)
            {
                // This block is entered on Pause or Stop
                if (task.Cts.IsCancellationRequested)
                {
                    this.Invoke((MethodInvoker)delegate
                    {
                        // Only set to Paused if it wasn't a Stop button press (which sets status to "Cancelled" beforehand)
                        if (task.Status != "Cancelled")
                        {
                            task.Status = "Paused";
                        }
                    });
                }
            }
            catch (HttpRequestException httpEx)
            {
                this.Invoke((MethodInvoker)delegate
                {
                    string errorMessage = $"Network/Server Error: {httpEx.Message}";
                    if (httpEx.StatusCode.HasValue)
                    {
                        errorMessage = $"The remote server returned an error: ({(int)httpEx.StatusCode.Value}) {httpEx.StatusCode.Value}.";
                    }
                    else if (httpEx.InnerException != null)
                    {
                        errorMessage = $"Connection Error: {httpEx.InnerException.Message}";
                    }

                    MessageBox.Show($"Download failed for {task.Url}:\n{errorMessage}", "Transfer Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    task.Status = "Failed";
                });
            }
            catch (Exception ex)
            {
                this.Invoke((MethodInvoker)delegate
                {
                    MessageBox.Show($"Download failed for {task.Url}: {ex.Message}", "System Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    task.Status = "Failed";
                });
            }
        }
    }
}