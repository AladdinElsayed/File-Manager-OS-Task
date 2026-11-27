using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;

namespace File_explorer_project
{
    public partial class Form1 : Form
    {
        // كائن Mutex لتأمين التزامن بين الـ Threads عند تحديث السجلات والعدادات
        private static readonly Mutex syncMutex = new Mutex();

        private int operationsCount = 0;
        private int createdCount = 0;
        private int deletedCount = 0;
        private int openedCount = 0;
        private int threadSequence = 1;

        private string currentDirectory = "";
        private string selectedExtensionBadge = "DIR";
        private bool selectedIsFolder = true;
        private int diskUsedPercent = 68;

        private volatile bool cancelRequested = false;
        private Thread activeWorkerThread = null;

        [DllImport("user32.dll")]
        public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);
        [DllImport("user32.dll")]
        public static extern bool ReleaseCapture();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cmbOperations.SelectedIndex = 0;

            string docsPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            cmbPath.Items.AddRange(new object[]
            {
                Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
                docsPath,
                Environment.GetFolderPath(Environment.SpecialFolder.MyPictures),
                Environment.GetFolderPath(Environment.SpecialFolder.MyMusic),
                Environment.GetFolderPath(Environment.SpecialFolder.MyVideos),
                "C:\\"
            });

            LoadDirectory(docsPath);
            UpdateDiskSpaceInfo(docsPath);
        }

        // =========================================================================
        // 1. Thread Synchronization (Mutex) للعدادات وسجل العمليات
        // =========================================================================
        private void RecordOperationAndLog(string message, string category = "GENERAL")
        {
            string threadName = Thread.CurrentThread.Name ?? $"Thread-{Thread.CurrentThread.ManagedThreadId}";
            string time = DateTime.Now.ToString("hh:mm:ss tt");

            syncMutex.WaitOne();
            try
            {
                operationsCount++;
                if (category == "CREATED") createdCount++;
                else if (category == "DELETED") deletedCount++;
                else if (category == "OPENED") openedCount++;

                int opSnap = operationsCount;
                int crSnap = createdCount;
                int delSnap = deletedCount;
                int opnSnap = openedCount;

                SafeUIInvoke(() =>
                {
                    lblStatsSummary.Text = $"📊 Operations: {opSnap}  |  Created: {crSnap}  |  Deleted: {delSnap}  |  Opened: {opnSnap}";
                    ListViewItem item = new ListViewItem(new string[] { $"[{time}] [{threadName}]", message });
                    if (category == "DELETED") item.ForeColor = Color.FromArgb(220, 38, 38);
                    else if (category == "CREATED") item.ForeColor = Color.FromArgb(22, 163, 74);
                    else item.ForeColor = Color.FromArgb(30, 41, 59);

                    lvOperationsLog.Items.Insert(0, item);
                });
            }
            finally
            {
                syncMutex.ReleaseMutex();
            }
        }

        private void SafeUIInvoke(Action action)
        {
            if (IsDisposed || !IsHandleCreated) return;
            if (InvokeRequired)
                BeginInvoke(action);
            else
                action();
        }

        private string NextThreadName()
        {
            int id = Interlocked.Increment(ref threadSequence);
            return $"Thread-{id}";
        }

        private void UpdateCurrentOpUI(string title, int percent, string threadName, bool isRunning)
        {
            SafeUIInvoke(() =>
            {
                lblOpTitle.Text = title;
                prgOperation.Value = Math.Max(0, Math.Min(100, percent));
                lblOpPercent.Text = $"{prgOperation.Value}%";
                lblOpTimer.Text = $"🔄  Running in: {threadName}";
                btnCancelOp.Enabled = isRunning;
                lblStatusText.Text = isRunning ? title : "Ready...";
            });
        }

        // =========================================================================
        // 2. تحميل المجلدات والأقراص الحقيقية
        // =========================================================================
        private void LoadThisPCDrives()
        {
            currentDirectory = "This PC";
            cmbPath.Text = "This PC";
            lblFolderHeader.Text = "🏠  This PC (Drives)";
            lvFiles.Items.Clear();

            foreach (DriveInfo drive in DriveInfo.GetDrives())
            {
                if (!drive.IsReady) continue;
                double totalGB = drive.TotalSize / (1024.0 * 1024 * 1024);
                double freeGB = drive.TotalFreeSpace / (1024.0 * 1024 * 1024);

                ListViewItem lvi = new ListViewItem(new string[]
                {
                    $"💾  {drive.Name} ({drive.VolumeLabel})",
                    $"Local Disk ({drive.DriveFormat})",
                    $"{freeGB:F1} GB free / {totalGB:F0} GB",
                    "System Drive"
                });
                lvi.Tag = drive.RootDirectory.FullName;
                lvFiles.Items.Add(lvi);
            }
        }

        private void LoadDirectory(string path)
        {
            if (path == "This PC")
            {
                LoadThisPCDrives();
                return;
            }

            if (!Directory.Exists(path))
            {
                MessageBox.Show($"Directory not found:\n{path}", "Path Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                currentDirectory = path;
                cmbPath.Text = path;
                string folderTitle = Path.GetFileName(path.TrimEnd('\\'));
                if (string.IsNullOrEmpty(folderTitle)) folderTitle = path;
                lblFolderHeader.Text = $"📁  {folderTitle}";

                lvFiles.BeginUpdate();
                lvFiles.Items.Clear();

                foreach (string dir in Directory.GetDirectories(path))
                {
                    try
                    {
                        DirectoryInfo di = new DirectoryInfo(dir);
                        if ((di.Attributes & FileAttributes.Hidden) != 0) continue;

                        ListViewItem item = new ListViewItem(new string[]
                        {
                            $"📁  {di.Name}",
                            "File Folder",
                            "-",
                            di.LastWriteTime.ToString("MM/dd/yyyy hh:mm tt")
                        });
                        item.Tag = di.FullName;
                        lvFiles.Items.Add(item);
                    }
                    catch { }
                }

                foreach (string file in Directory.GetFiles(path))
                {
                    try
                    {
                        FileInfo fi = new FileInfo(file);
                        if ((fi.Attributes & FileAttributes.Hidden) != 0) continue;

                        string ext = fi.Extension.TrimStart('.').ToUpper();
                        string typeLabel = string.IsNullOrEmpty(ext) ? "File" : $"{ext} File";
                        string sizeStr = FormatSize(fi.Length);

                        ListViewItem item = new ListViewItem(new string[]
                        {
                            $"{GetFileEmoji(ext)}  {fi.Name}",
                            typeLabel,
                            sizeStr,
                            fi.LastWriteTime.ToString("MM/dd/yyyy hh:mm tt")
                        });
                        item.Tag = fi.FullName;
                        lvFiles.Items.Add(item);
                    }
                    catch { }
                }

                lvFiles.EndUpdate();
                UpdateDiskSpaceInfo(path);
            }
            catch (UnauthorizedAccessException)
            {
                lvFiles.EndUpdate();
                MessageBox.Show("Access denied to this folder.", "Permission Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void UpdateDiskSpaceInfo(string path)
        {
            try
            {
                string root = Path.GetPathRoot(path);
                if (string.IsNullOrEmpty(root)) return;
                DriveInfo drive = new DriveInfo(root);
                if (!drive.IsReady) return;

                double totalGB = drive.TotalSize / (1024.0 * 1024 * 1024);
                double usedGB = (drive.TotalSize - drive.TotalFreeSpace) / (1024.0 * 1024 * 1024);
                diskUsedPercent = (int)Math.Round((usedGB / totalGB) * 100);

                lblDiskText.Text = $"{diskUsedPercent}% ({usedGB:F0} GB / {totalGB:F0} GB)";
                picDiskGraphic.Invalidate();
            }
            catch { }
        }

        // =========================================================================
        // 3. تنفيذ كافة العمليات المطلوبة في الـ Task (ComboBox)
        // =========================================================================
        private void cmbOperations_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbOperations.SelectedIndex <= 0) return;

            string op = cmbOperations.SelectedItem.ToString();
            cmbOperations.SelectedIndex = 0;

            switch (op)
            {
                case "Create File":
                    ExecuteCreateFile();
                    break;
                case "Create Folder":
                    ExecuteCreateFolder();
                    break;
                case "Delete":
                    ExecuteDelete();
                    break;
                case "Read File":
                    ExecuteReadFileThreaded();
                    break;
                case "Write File":
                    ExecuteWriteFileThreaded();
                    break;
                case "Copy/Move":
                    ExecuteCopyOrMoveThreaded();
                    break;
                case "Open":
                    ExecuteOpenSelected();
                    break;
                case "Search Files":
                    ExecuteSearchThreaded();
                    break;
                case "Get Drive Info":
                    ShowDriveInfoDialog();
                    break;
            }
        }

        // 1) Create File
        private void ExecuteCreateFile()
        {
            if (!Directory.Exists(currentDirectory))
            {
                MessageBox.Show("Please open a valid folder first.", "Create File", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string fileName = ShowInputDialog("Enter new file name (e.g. Report.txt):", "Create File", "NewFile.txt");
            if (string.IsNullOrWhiteSpace(fileName)) return;

            string fullPath = Path.Combine(currentDirectory, fileName.Trim());
            try
            {
                if (File.Exists(fullPath))
                {
                    MessageBox.Show("A file with this name already exists.", "Create File", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                File.WriteAllText(fullPath, "");
                LoadDirectory(currentDirectory);
                RecordOperationAndLog($"Created file: {fileName}", "CREATED");
                lblStatusText.Text = $"Created {fileName}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error creating file: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 2) Create Folder
        private void ExecuteCreateFolder()
        {
            if (!Directory.Exists(currentDirectory))
            {
                MessageBox.Show("Please open a valid folder first.", "Create Folder", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string folderName = ShowInputDialog("Enter new folder name:", "Create Folder", "NewFolder");
            if (string.IsNullOrWhiteSpace(folderName)) return;

            string fullPath = Path.Combine(currentDirectory, folderName.Trim());
            try
            {
                if (Directory.Exists(fullPath))
                {
                    MessageBox.Show("A folder with this name already exists.", "Create Folder", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Directory.CreateDirectory(fullPath);
                LoadDirectory(currentDirectory);
                RecordOperationAndLog($"Created folder: {folderName}", "CREATED");
                lblStatusText.Text = $"Created {folderName}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error creating folder: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 3) Delete File / Folder
        private void ExecuteDelete()
        {
            string targetPath = GetSelectedFullPath();
            if (string.IsNullOrEmpty(targetPath))
            {
                MessageBox.Show("Please select a file or folder to delete.", "Delete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string name = Path.GetFileName(targetPath);
            DialogResult confirm = MessageBox.Show($"Are you sure you want to permanently delete:\n{name}?",
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes) return;

            try
            {
                if (File.Exists(targetPath))
                    File.Delete(targetPath);
                else if (Directory.Exists(targetPath))
                    Directory.Delete(targetPath, true);

                LoadDirectory(currentDirectory);
                RecordOperationAndLog($"Deleted: {name}", "DELETED");
                lblStatusText.Text = $"Deleted {name}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error deleting item: {ex.Message}", "Delete Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 4) Read File (باستخدام Thread منفصل)
        private void ExecuteReadFileThreaded()
        {
            string targetPath = GetSelectedFullPath();
            if (string.IsNullOrEmpty(targetPath) || !File.Exists(targetPath))
            {
                MessageBox.Show("Please select a valid file to read.", "Read File", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string fileName = Path.GetFileName(targetPath);
            string tName = NextThreadName();
            cancelRequested = false;

            Thread readThread = new Thread(() =>
            {
                try
                {
                    RecordOperationAndLog($"Reading file: {fileName} ...");
                    UpdateCurrentOpUI($"Reading {fileName} ...", 25, tName, true);
                    Thread.Sleep(250);

                    string content = File.ReadAllText(targetPath);
                    UpdateCurrentOpUI($"Reading {fileName} ...", 100, tName, false);
                    RecordOperationAndLog($"Read completed: {fileName}");

                    SafeUIInvoke(() =>
                    {
                        ShowTextEditorDialog($"Read File — {fileName}", content, readOnly: true);
                    });
                }
                catch (Exception ex)
                {
                    UpdateCurrentOpUI("Read failed", 0, tName, false);
                    SafeUIInvoke(() => MessageBox.Show($"Read error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error));
                }
            })
            {
                IsBackground = true,
                Name = tName
            };

            activeWorkerThread = readThread;
            readThread.Start();
        }

        // 5) Write File (باستخدام Thread منفصل)
        private void ExecuteWriteFileThreaded()
        {
            string targetPath = GetSelectedFullPath();
            if (string.IsNullOrEmpty(targetPath) || !File.Exists(targetPath))
            {
                MessageBox.Show("Please select a file to write to.", "Write File", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string fileName = Path.GetFileName(targetPath);
            string existingContent = "";
            try { existingContent = File.ReadAllText(targetPath); } catch { }

            string newContent = ShowTextEditorDialog($"Write File — {fileName}", existingContent, readOnly: false);
            if (newContent == null) return;

            string tName = NextThreadName();
            cancelRequested = false;

            Thread writeThread = new Thread(() =>
            {
                try
                {
                    RecordOperationAndLog($"Writing to file: {fileName} ...");
                    UpdateCurrentOpUI($"Writing {fileName} ...", 40, tName, true);
                    Thread.Sleep(300);

                    File.WriteAllText(targetPath, newContent);

                    UpdateCurrentOpUI($"Writing {fileName} ...", 100, tName, false);
                    RecordOperationAndLog($"Write completed: {fileName}");

                    SafeUIInvoke(() => LoadDirectory(currentDirectory));
                }
                catch (Exception ex)
                {
                    UpdateCurrentOpUI("Write failed", 0, tName, false);
                    SafeUIInvoke(() => MessageBox.Show($"Write error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error));
                }
            })
            {
                IsBackground = true,
                Name = tName
            };

            activeWorkerThread = writeThread;
            writeThread.Start();
        }

        // 6) Copy / Move File (باستخدام Thread مع شريط تقدم وإمكانية إلغاء)
        private void ExecuteCopyOrMoveThreaded()
        {
            string sourcePath = GetSelectedFullPath();
            if (string.IsNullOrEmpty(sourcePath) || !File.Exists(sourcePath))
            {
                MessageBox.Show("Please select a file to Copy or Move.", "Copy / Move", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult modeResult = MessageBox.Show(
                "Click [Yes] to COPY the file.\nClick [No] to MOVE the file.\nClick [Cancel] to abort.",
                "Copy / Move Operation",
                MessageBoxButtons.YesNoCancel,
                MessageBoxIcon.Question);

            if (modeResult == DialogResult.Cancel) return;
            bool isMove = (modeResult == DialogResult.No);

            using (FolderBrowserDialog fbd = new FolderBrowserDialog())
            {
                fbd.Description = isMove ? "Select destination folder to MOVE file:" : "Select destination folder to COPY file:";
                if (fbd.ShowDialog() != DialogResult.OK) return;

                string fileName = Path.GetFileName(sourcePath);
                string destPath = Path.Combine(fbd.SelectedPath, fileName);

                if (string.Equals(sourcePath, destPath, StringComparison.OrdinalIgnoreCase))
                {
                    destPath = Path.Combine(fbd.SelectedPath, $"{Path.GetFileNameWithoutExtension(fileName)}_Copy{Path.GetExtension(fileName)}");
                }

                string tName = NextThreadName();
                cancelRequested = false;
                string actionWord = isMove ? "Moving" : "Copying";

                Thread transferThread = new Thread(() =>
                {
                    try
                    {
                        RecordOperationAndLog($"{actionWord}: {fileName} ...");
                        UpdateCurrentOpUI($"{actionWord} {fileName} ...", 0, tName, true);

                        const int bufferSize = 65536;
                        byte[] buffer = new byte[bufferSize];
                        long totalBytes = new FileInfo(sourcePath).Length;
                        long copiedBytes = 0;

                        using (FileStream sourceStream = new FileStream(sourcePath, FileMode.Open, FileAccess.Read))
                        using (FileStream destStream = new FileStream(destPath, FileMode.Create, FileAccess.Write))
                        {
                            int bytesRead;
                            while ((bytesRead = sourceStream.Read(buffer, 0, buffer.Length)) > 0)
                            {
                                if (cancelRequested)
                                {
                                    destStream.Close();
                                    if (File.Exists(destPath)) File.Delete(destPath);
                                    UpdateCurrentOpUI($"{actionWord} cancelled", 0, tName, false);
                                    RecordOperationAndLog($"{actionWord} cancelled: {fileName}", "DELETED");
                                    return;
                                }

                                destStream.Write(buffer, 0, bytesRead);
                                copiedBytes += bytesRead;

                                int percent = totalBytes > 0 ? (int)((copiedBytes * 100) / totalBytes) : 100;
                                UpdateCurrentOpUI($"{actionWord} {fileName} ...", percent, tName, true);
                                Thread.Sleep(40); // إظهار التقدم بوضوح أثناء النقل
                            }
                        }

                        if (isMove)
                        {
                            File.Delete(sourcePath);
                        }

                        UpdateCurrentOpUI($"{(isMove ? "Move" : "Copy")} completed", 100, tName, false);
                        RecordOperationAndLog($"{(isMove ? "Move" : "Copy")} completed: {fileName}");

                        SafeUIInvoke(() => LoadDirectory(currentDirectory));
                    }
                    catch (Exception ex)
                    {
                        UpdateCurrentOpUI("Transfer failed", 0, tName, false);
                        SafeUIInvoke(() => MessageBox.Show($"Transfer error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error));
                    }
                })
                {
                    IsBackground = true,
                    Name = tName
                };

                activeWorkerThread = transferThread;
                transferThread.Start();
            }
        }

        // 7) Open File / Folder
        private void ExecuteOpenSelected()
        {
            string targetPath = GetSelectedFullPath();
            if (string.IsNullOrEmpty(targetPath))
            {
                MessageBox.Show("Please select a file or folder to open.", "Open", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string name = Path.GetFileName(targetPath.TrimEnd('\\'));
            if (string.IsNullOrEmpty(name)) name = targetPath;

            if (Directory.Exists(targetPath))
            {
                LoadDirectory(targetPath);
                RecordOperationAndLog($"Opened folder: {name}", "OPENED");
            }
            else if (File.Exists(targetPath))
            {
                try
                {
                    Process.Start(new ProcessStartInfo(targetPath) { UseShellExecute = true });
                    RecordOperationAndLog($"Opened file: {name}", "OPENED");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Cannot open file: {ex.Message}", "Open Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // 8) Search Files (باستخدام Thread منفصل)
        private void ExecuteSearchThreaded(string presetQuery = null)
        {
            string query = presetQuery;
            if (string.IsNullOrWhiteSpace(query))
            {
                query = ShowInputDialog("Enter file or folder name to search:", "Search Files", "");
                if (string.IsNullOrWhiteSpace(query)) return;
            }

            if (!Directory.Exists(currentDirectory))
            {
                MessageBox.Show("Please select a valid directory to search in.", "Search Files", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string searchDir = currentDirectory;
            string term = query.Trim();
            string tName = NextThreadName();
            cancelRequested = false;

            Thread searchThread = new Thread(() =>
            {
                try
                {
                    RecordOperationAndLog($"Searching '{term}' in {Path.GetFileName(searchDir)} ...");
                    UpdateCurrentOpUI($"Searching '{term}' ...", 30, tName, true);

                    List<ListViewItem> results = new List<ListViewItem>();
                    SearchDirectoryRecursive(searchDir, term.ToLower(), results);

                    if (cancelRequested)
                    {
                        UpdateCurrentOpUI("Search cancelled", 0, tName, false);
                        RecordOperationAndLog("Search cancelled", "DELETED");
                        return;
                    }

                    UpdateCurrentOpUI($"Found {results.Count} match(es)", 100, tName, false);
                    RecordOperationAndLog($"Search completed: {results.Count} item(s) found");

                    SafeUIInvoke(() =>
                    {
                        lblFolderHeader.Text = $"🔍  Search Results: \"{term}\" ({results.Count})";
                        lvFiles.BeginUpdate();
                        lvFiles.Items.Clear();
                        lvFiles.Items.AddRange(results.ToArray());
                        lvFiles.EndUpdate();
                    });
                }
                catch (Exception ex)
                {
                    UpdateCurrentOpUI("Search error", 0, tName, false);
                    SafeUIInvoke(() => MessageBox.Show($"Search error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error));
                }
            })
            {
                IsBackground = true,
                Name = tName
            };

            activeWorkerThread = searchThread;
            searchThread.Start();
        }

        private void SearchDirectoryRecursive(string dir, string lowerTerm, List<ListViewItem> results)
        {
            if (cancelRequested || results.Count >= 200) return;

            try
            {
                foreach (string subDir in Directory.GetDirectories(dir))
                {
                    if (cancelRequested) return;
                    DirectoryInfo di = new DirectoryInfo(subDir);
                    if ((di.Attributes & FileAttributes.Hidden) != 0) continue;

                    if (di.Name.ToLower().Contains(lowerTerm))
                    {
                        ListViewItem item = new ListViewItem(new string[]
                        {
                            $"📁  {di.Name}", "File Folder", "-", di.LastWriteTime.ToString("MM/dd/yyyy hh:mm tt")
                        });
                        item.Tag = di.FullName;
                        results.Add(item);
                    }
                    SearchDirectoryRecursive(subDir, lowerTerm, results);
                }

                foreach (string file in Directory.GetFiles(dir))
                {
                    if (cancelRequested) return;
                    FileInfo fi = new FileInfo(file);
                    if ((fi.Attributes & FileAttributes.Hidden) != 0) continue;

                    if (fi.Name.ToLower().Contains(lowerTerm))
                    {
                        string ext = fi.Extension.TrimStart('.').ToUpper();
                        ListViewItem item = new ListViewItem(new string[]
                        {
                            $"{GetFileEmoji(ext)}  {fi.Name}",
                            string.IsNullOrEmpty(ext) ? "File" : $"{ext} File",
                            FormatSize(fi.Length),
                            fi.LastWriteTime.ToString("MM/dd/yyyy hh:mm tt")
                        });
                        item.Tag = fi.FullName;
                        results.Add(item);
                    }
                }
            }
            catch { }
        }

        // 9) Display Drive Information (مع رسم بياني GDI+ Graphics)
        private void ShowDriveInfoDialog()
        {
            RecordOperationAndLog("Displayed System Drive Information");

            using (Form dlg = new Form())
            {
                dlg.Text = "System Drives Information";
                dlg.Size = new Size(540, 400);
                dlg.StartPosition = FormStartPosition.CenterParent;
                dlg.FormBorderStyle = FormBorderStyle.FixedDialog;
                dlg.MaximizeBox = false;
                dlg.MinimizeBox = false;
                dlg.BackColor = Color.FromArgb(238, 242, 247);

                List<DriveInfo> readyDrives = new List<DriveInfo>();
                foreach (DriveInfo d in DriveInfo.GetDrives())
                {
                    if (d.IsReady) readyDrives.Add(d);
                }

                PictureBox chartBox = new PictureBox
                {
                    Location = new Point(16, 16),
                    Size = new Size(492, 160),
                    BackColor = Color.White,
                    BorderStyle = BorderStyle.FixedSingle
                };

                chartBox.Paint += (s, pe) =>
                {
                    Graphics g = pe.Graphics;
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    using (Font titleFont = new Font("Segoe UI", 10F, FontStyle.Bold))
                    using (Font labelFont = new Font("Segoe UI", 8.5F, FontStyle.Bold))
                    {
                        g.DrawString("Storage Usage Overview (GDI+ Graphics)", titleFont, Brushes.MidnightBlue, 12, 10);
                        int y = 40;
                        foreach (DriveInfo d in readyDrives)
                        {
                            if (y > 130) break;
                            double total = d.TotalSize / (1024.0 * 1024 * 1024);
                            double used = (d.TotalSize - d.TotalFreeSpace) / (1024.0 * 1024 * 1024);
                            int pct = (int)Math.Round((used / total) * 100);

                            g.DrawString($"{d.Name} ({pct}%)", labelFont, Brushes.Black, 12, y);
                            g.FillRectangle(Brushes.LightGray, 110, y + 2, 260, 14);
                            Color barColor = pct > 85 ? Color.Crimson : Color.FromArgb(34, 197, 94);
                            using (SolidBrush b = new SolidBrush(barColor))
                            {
                                g.FillRectangle(b, 110, y + 2, (int)(260 * (pct / 100.0)), 14);
                            }
                            g.DrawString($"{used:F1} / {total:F0} GB", labelFont, Brushes.DimGray, 380, y);
                            y += 28;
                        }
                    }
                };

                ListView lvDrives = new ListView
                {
                    Location = new Point(16, 188),
                    Size = new Size(492, 125),
                    View = View.Details,
                    FullRowSelect = true,
                    GridLines = true
                };
                lvDrives.Columns.Add("Drive", 90);
                lvDrives.Columns.Add("Label", 110);
                lvDrives.Columns.Add("Format", 70);
                lvDrives.Columns.Add("Total Size", 105);
                lvDrives.Columns.Add("Free Space", 105);

                foreach (DriveInfo d in readyDrives)
                {
                    double total = d.TotalSize / (1024.0 * 1024 * 1024);
                    double free = d.TotalFreeSpace / (1024.0 * 1024 * 1024);
                    lvDrives.Items.Add(new ListViewItem(new string[]
                    {
                        d.Name,
                        string.IsNullOrEmpty(d.VolumeLabel) ? "Local Disk" : d.VolumeLabel,
                        d.DriveFormat,
                        $"{total:F1} GB",
                        $"{free:F1} GB"
                    }));
                }

                Button btnCloseDlg = new Button
                {
                    Text = "Close",
                    Location = new Point(418, 322),
                    Size = new Size(90, 30),
                    DialogResult = DialogResult.OK
                };

                dlg.Controls.Add(chartBox);
                dlg.Controls.Add(lvDrives);
                dlg.Controls.Add(btnCloseDlg);
                dlg.ShowDialog(this);
            }
        }

        // =========================================================================
        // 4. رسم العناصر باستخدام GDI+ Graphics
        // =========================================================================
        private void picBrandLogo_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            using (LinearGradientBrush bgBrush = new LinearGradientBrush(
                new Rectangle(0, 0, picBrandLogo.Width, picBrandLogo.Height),
                Color.FromArgb(251, 191, 36),
                Color.FromArgb(217, 119, 6),
                45F))
            {
                g.FillEllipse(bgBrush, 1, 1, 39, 39);
            }

            using (Pen iconPen = new Pen(Color.FromArgb(30, 39, 56), 2.5f))
            {
                g.DrawRectangle(iconPen, 11, 14, 20, 14);
                g.DrawLine(iconPen, 11, 14, 16, 10);
                g.DrawLine(iconPen, 16, 10, 22, 10);
                g.DrawLine(iconPen, 22, 10, 24, 14);
            }
        }

        private void picDetailIcon_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Color primaryColor = selectedIsFolder
                ? Color.FromArgb(245, 158, 11)
                : Color.FromArgb(37, 99, 235);

            if (selectedIsFolder)
            {
                using (SolidBrush folderBack = new SolidBrush(Color.FromArgb(217, 119, 6)))
                using (SolidBrush folderFront = new SolidBrush(primaryColor))
                {
                    g.FillRectangle(folderBack, 6, 14, 22, 10);
                    g.FillRectangle(folderFront, 6, 20, 46, 36);
                }
            }
            else
            {
                Point[] pagePoints =
                {
                    new Point(8, 6),
                    new Point(38, 6),
                    new Point(50, 18),
                    new Point(50, 62),
                    new Point(8, 62)
                };
                using (SolidBrush pageBrush = new SolidBrush(Color.FromArgb(241, 245, 249)))
                using (Pen borderPen = new Pen(Color.FromArgb(148, 163, 184), 1.5f))
                using (SolidBrush bannerBrush = new SolidBrush(primaryColor))
                using (Font badgeFont = new Font("Segoe UI", 8.5F, FontStyle.Bold))
                {
                    g.FillPolygon(pageBrush, pagePoints);
                    g.DrawPolygon(borderPen, pagePoints);
                    g.FillRectangle(bannerBrush, 8, 38, 42, 18);

                    StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                    string label = selectedExtensionBadge.Length > 4 ? selectedExtensionBadge.Substring(0, 4) : selectedExtensionBadge;
                    g.DrawString(label, badgeFont, Brushes.White, new RectangleF(8, 38, 42, 18), sf);
                }
            }
        }

        private void picDiskGraphic_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle fullRect = new Rectangle(0, 1, picDiskGraphic.Width - 1, picDiskGraphic.Height - 3);
            using (SolidBrush trackBrush = new SolidBrush(Color.FromArgb(203, 213, 225)))
            {
                g.FillRectangle(trackBrush, fullRect);
            }

            int fillWidth = (int)(fullRect.Width * (diskUsedPercent / 100.0));
            if (fillWidth > 0)
            {
                Color c1 = diskUsedPercent > 85 ? Color.FromArgb(239, 68, 68) : Color.FromArgb(34, 197, 94);
                Color c2 = diskUsedPercent > 85 ? Color.FromArgb(185, 28, 28) : Color.FromArgb(22, 163, 74);
                using (LinearGradientBrush fillBrush = new LinearGradientBrush(fullRect, c1, c2, 0F))
                {
                    g.FillRectangle(fillBrush, 0, 1, fillWidth, fullRect.Height);
                }
            }
        }

        private void picDiskGraphic_Click(object sender, EventArgs e) => ShowDriveInfoDialog();

        // =========================================================================
        // 5. أحداث الواجهة والتنقل وعرض التفاصيل
        // =========================================================================
        private void lvFiles_SelectedIndexChanged(object sender, EventArgs e)
        {
            string fullPath = GetSelectedFullPath();
            if (string.IsNullOrEmpty(fullPath)) return;

            try
            {
                if (Directory.Exists(fullPath))
                {
                    DirectoryInfo di = new DirectoryInfo(fullPath);
                    selectedIsFolder = true;
                    selectedExtensionBadge = "DIR";

                    lblDetailName.Text = di.Name;
                    lblDetailType.Text = "File Folder";
                    lblSizeValue.Text = "-";
                    lblLocValue.Text = di.FullName;
                    lblModValue.Text = di.LastWriteTime.ToString("MM/dd/yyyy hh:mm tt");
                    lblCreatedValue.Text = di.CreationTime.ToString("MM/dd/yyyy hh:mm tt");
                    lblAttrValue.Text = di.Attributes.ToString();
                }
                else if (File.Exists(fullPath))
                {
                    FileInfo fi = new FileInfo(fullPath);
                    selectedIsFolder = false;
                    string ext = fi.Extension.TrimStart('.').ToUpper();
                    selectedExtensionBadge = string.IsNullOrEmpty(ext) ? "FILE" : ext;

                    lblDetailName.Text = fi.Name;
                    lblDetailType.Text = string.IsNullOrEmpty(ext) ? "File" : $"{ext} Document";
                    lblSizeValue.Text = $"{FormatSize(fi.Length)} ({fi.Length:N0} bytes)";
                    lblLocValue.Text = fi.FullName;
                    lblModValue.Text = fi.LastWriteTime.ToString("MM/dd/yyyy hh:mm tt");
                    lblCreatedValue.Text = fi.CreationTime.ToString("MM/dd/yyyy hh:mm tt");
                    lblAttrValue.Text = fi.Attributes.ToString();
                }

                picDetailIcon.Invalidate();
            }
            catch { }
        }

        private void lvFiles_DoubleClick(object sender, EventArgs e) => ExecuteOpenSelected();

        private void SidebarButton_Click(object sender, EventArgs e)
        {
            Button clicked = sender as Button;
            if (clicked == null) return;

            Button[] navButtons = {
                btnThisPC, btnDesktop, btnDocuments, btnPictures,
                btnMusic, btnVideos, btnLocalDisk, btnRecycleBin
            };

            foreach (Button btn in navButtons)
            {
                btn.BackColor = Color.FromArgb(35, 48, 68);
                btn.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            }

            clicked.BackColor = Color.FromArgb(43, 84, 142);
            clicked.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            pnlActiveNav.Top = clicked.Top;

            string target = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            if (clicked == btnThisPC) target = "This PC";
            else if (clicked == btnDesktop) target = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            else if (clicked == btnDocuments) target = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            else if (clicked == btnPictures) target = Environment.GetFolderPath(Environment.SpecialFolder.MyPictures);
            else if (clicked == btnMusic) target = Environment.GetFolderPath(Environment.SpecialFolder.MyMusic);
            else if (clicked == btnVideos) target = Environment.GetFolderPath(Environment.SpecialFolder.MyVideos);
            else if (clicked == btnLocalDisk) target = "C:\\";
            else if (clicked == btnRecycleBin) target = Path.GetTempPath();

            LoadDirectory(target);
            RecordOperationAndLog($"Navigated to: {clicked.Text.Substring(clicked.Text.IndexOf(' ') + 1).Trim()}", "OPENED");
        }

        private void btnBackUp_Click(object sender, EventArgs e)
        {
            if (currentDirectory == "This PC") return;
            DirectoryInfo parent = Directory.GetParent(currentDirectory);
            if (parent != null)
                LoadDirectory(parent.FullName);
            else
                LoadThisPCDrives();
        }

        private void cmbPath_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                LoadDirectory(cmbPath.Text.Trim());
            }
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog fbd = new FolderBrowserDialog())
            {
                if (fbd.ShowDialog() == DialogResult.OK)
                {
                    LoadDirectory(fbd.SelectedPath);
                    RecordOperationAndLog($"Browsed folder: {fbd.SelectedPath}", "OPENED");
                }
            }
        }

        private void txtSearch_Enter(object sender, EventArgs e)
        {
            if (txtSearch.Text == "Search files...")
            {
                txtSearch.Text = "";
                txtSearch.ForeColor = Color.FromArgb(15, 23, 42);
            }
        }

        private void txtSearch_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                txtSearch.Text = "Search files...";
                txtSearch.ForeColor = Color.FromArgb(100, 116, 139);
            }
        }

        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                btnSearch_Click(sender, e);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (txtSearch.Text == "Search files..." || string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                LoadDirectory(currentDirectory);
                return;
            }
            ExecuteSearchThreaded(txtSearch.Text);
        }

        private void btnGridView_Click(object sender, EventArgs e)
        {
            lvFiles.View = View.Tile;
            btnGridView.BackColor = Color.FromArgb(37, 99, 235);
            btnGridView.ForeColor = Color.White;
            btnListView.BackColor = Color.White;
            btnListView.ForeColor = Color.FromArgb(51, 65, 85);
        }

        private void btnListView_Click(object sender, EventArgs e)
        {
            lvFiles.View = View.Details;
            btnListView.BackColor = Color.FromArgb(37, 99, 235);
            btnListView.ForeColor = Color.White;
            btnGridView.BackColor = Color.White;
            btnGridView.ForeColor = Color.FromArgb(51, 65, 85);
        }

        private void btnClearLog_Click(object sender, EventArgs e)
        {
            syncMutex.WaitOne();
            try
            {
                lvOperationsLog.Items.Clear();
                lblStatusText.Text = "Operations log cleared";
            }
            finally
            {
                syncMutex.ReleaseMutex();
            }
        }

        private void btnCancelOp_Click(object sender, EventArgs e)
        {
            cancelRequested = true;
            btnCancelOp.Enabled = false;
        }

        private void pnlTitleBar_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ReleaseCapture();
                SendMessage(Handle, 0xA1, 0x2, 0);
            }
        }

        private void btnMinimize_Click(object sender, EventArgs e) => WindowState = FormWindowState.Minimized;

        private void btnMaximize_Click(object sender, EventArgs e)
        {
            WindowState = (WindowState == FormWindowState.Maximized)
                ? FormWindowState.Normal
                : FormWindowState.Maximized;
        }

        private void btnClose_Click(object sender, EventArgs e) => Application.Exit();

        // =========================================================================
        // 6. دوال مساعدة (Helpers & Dialogs)
        // =========================================================================
        private string GetSelectedFullPath()
        {
            if (lvFiles.SelectedItems.Count == 0) return null;
            return lvFiles.SelectedItems[0].Tag as string;
        }

        private string FormatSize(long bytes)
        {
            if (bytes < 1024) return $"{bytes} B";
            if (bytes < 1024 * 1024) return $"{Math.Max(1, bytes / 1024)} KB";
            if (bytes < 1024L * 1024 * 1024) return $"{bytes / (1024.0 * 1024):F1} MB";
            return $"{bytes / (1024.0 * 1024 * 1024):F2} GB";
        }

        private string GetFileEmoji(string ext)
        {
            switch (ext)
            {
                case "TXT": case "LOG": case "MD": return "📄";
                case "PNG": case "JPG": case "JPEG": case "GIF": return "🖼️";
                case "DOC": case "DOCX": case "PDF": return "📘";
                case "ZIP": case "RAR": case "7Z": return "🗜️";
                case "MP3": case "WAV": return "🎵";
                case "MP4": case "MKV": return "🎬";
                default: return "📄";
            }
        }

        private string ShowInputDialog(string prompt, string title, string defaultValue)
        {
            using (Form dlg = new Form())
            {
                dlg.Width = 390;
                dlg.Height = 165;
                dlg.FormBorderStyle = FormBorderStyle.FixedDialog;
                dlg.Text = title;
                dlg.StartPosition = FormStartPosition.CenterParent;
                dlg.MaximizeBox = false;
                dlg.MinimizeBox = false;

                Label lbl = new Label { Left = 16, Top = 16, Width = 340, Text = prompt };
                TextBox txt = new TextBox { Left = 16, Top = 42, Width = 340, Text = defaultValue };
                Button btnOk = new Button { Text = "OK", Left = 196, Top = 80, Width = 75, DialogResult = DialogResult.OK };
                Button btnCancel = new Button { Text = "Cancel", Left = 281, Top = 80, Width = 75, DialogResult = DialogResult.Cancel };

                dlg.Controls.AddRange(new Control[] { lbl, txt, btnOk, btnCancel });
                dlg.AcceptButton = btnOk;
                dlg.CancelButton = btnCancel;

                return dlg.ShowDialog(this) == DialogResult.OK ? txt.Text : null;
            }
        }

        private string ShowTextEditorDialog(string title, string initialContent, bool readOnly)
        {
            using (Form dlg = new Form())
            {
                dlg.Width = 520;
                dlg.Height = 360;
                dlg.FormBorderStyle = FormBorderStyle.FixedDialog;
                dlg.Text = title;
                dlg.StartPosition = FormStartPosition.CenterParent;
                dlg.MaximizeBox = false;
                dlg.MinimizeBox = false;

                TextBox txtEditor = new TextBox
                {
                    Left = 16,
                    Top = 16,
                    Width = 472,
                    Height = 250,
                    Multiline = true,
                    ScrollBars = ScrollBars.Both,
                    Font = new Font("Consolas", 10F),
                    ReadOnly = readOnly,
                    Text = initialContent
                };

                Button btnPrimary = new Button
                {
                    Text = readOnly ? "Close" : "Save & Write",
                    Left = readOnly ? 398 : 300,
                    Top = 278,
                    Width = 90,
                    Height = 30,
                    DialogResult = DialogResult.OK
                };

                dlg.Controls.Add(txtEditor);
                dlg.Controls.Add(btnPrimary);

                if (!readOnly)
                {
                    Button btnCancel = new Button
                    {
                        Text = "Cancel",
                        Left = 398,
                        Top = 278,
                        Width = 90,
                        Height = 30,
                        DialogResult = DialogResult.Cancel
                    };
                    dlg.Controls.Add(btnCancel);
                    dlg.CancelButton = btnCancel;
                }

                return dlg.ShowDialog(this) == DialogResult.OK ? txtEditor.Text : null;
            }
        }
    }
}