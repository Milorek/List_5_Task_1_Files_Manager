namespace List_5_Task_1_Files_Manager;
using System.IO;
using System.Diagnostics;

public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();
        comboBox1.SelectedIndexChanged += new EventHandler(ComboBox_SelectedIndexChanged);
        comboBox2.SelectedIndexChanged += new EventHandler(ComboBox_SelectedIndexChanged);
        LoadDrives(comboBox1);
        LoadDrives(comboBox2);
        
        
        SetUpListView(listView1);
        SetUpListView(listView2);
        
        listView1.DoubleClick += new EventHandler(ListViewItem_DoubleClick);
        listView2.DoubleClick += new EventHandler(ListViewItem_DoubleClick);
        listView1.KeyDown += new KeyEventHandler(ListView_KeyDown);
        listView2.KeyDown += new KeyEventHandler(ListView_KeyDown);
        listView1.AfterLabelEdit += new LabelEditEventHandler(RenameElement);
        listView2.AfterLabelEdit += new LabelEditEventHandler(RenameElement);

    }

    public void SetUpListView(ListView listView)
    {
        if (listView.Columns.Count > 0)
        {
            int availableWidth = listView.ClientRectangle.Width;

            int fixedWith = 0;
            for (int i = 1; i < listView.Columns.Count; i++)
            {
                fixedWith += listView.Columns[i].Width;
            }
            
            int remainingWidth = availableWidth - fixedWith;
            
            listView.Columns[0].Width = Math.Max(0,  remainingWidth);
        }
    }
    
    private void LoadFilesAndFolders(string path, ListView targetList)
    {
        
        targetList.Items.Clear();

        targetList.Tag = path;
        
        
        try
        {
            DirectoryInfo dir = new DirectoryInfo(path);
            if (dir.Parent != null)
            {
                ListViewItem item = new ListViewItem("[..]");
                item.SubItems.Add("");
                item.SubItems.Add("<DIR>");
                item.SubItems.Add(dir.Parent.CreationTime.ToString("dd.MM.yyyy HH:mm"));
                string atributes = "";
                atributes += (dir.Parent.Attributes & FileAttributes.ReadOnly) == 0 ? "-" :"r";
                atributes += (dir.Parent.Attributes & FileAttributes.Archive) == 0 ? "-" : "a";
                atributes += (dir.Parent.Attributes & FileAttributes.Hidden) == 0 ? "-" : "h";
                atributes += (dir.Parent.Attributes & FileAttributes.System) == 0 ? "-" : "s";
                item.SubItems.Add(atributes);
                targetList.Items.Add(item);
            }
            foreach (DirectoryInfo dictionary in dir.GetDirectories())
            {
                ListViewItem item = new ListViewItem(dictionary.Name);
                
                item.SubItems.Add("");
                item.SubItems.Add("<DIR>");
                item.SubItems.Add(dictionary.CreationTime.ToString("dd.MM.yyyy HH:mm"));
                string atributes = "";
                atributes += (dictionary.Attributes & FileAttributes.ReadOnly) == 0 ? "-" :"r";
                atributes += (dictionary.Attributes & FileAttributes.Archive) == 0 ? "-" : "a";
                atributes += (dictionary.Attributes & FileAttributes.Hidden) == 0 ? "-" : "h";
                atributes += (dictionary.Attributes & FileAttributes.System) == 0 ? "-" : "s";
                item.SubItems.Add(atributes);
                
                targetList.Items.Add(item);
            }

            foreach (FileInfo file in dir.GetFiles())
            {
                ListViewItem item = new ListViewItem(file.Name);
                
                item.SubItems.Add(file.Extension);
                long sizeInKB = file.Length /  1024;
                item.SubItems.Add($"{sizeInKB} KB");
                item.SubItems.Add(file.CreationTime.ToString("dd.MM.yyyy HH:mm"));
                string atributes = "";
                atributes += (file.Attributes & FileAttributes.ReadOnly) == 0 ? "-" :"r";
                atributes += (file.Attributes & FileAttributes.Archive) == 0 ? "-" : "a";
                atributes += (file.Attributes & FileAttributes.Hidden) == 0 ? "-" : "h";
                atributes += (file.Attributes & FileAttributes.System) == 0 ? "-" : "s";
                
                item.SubItems.Add(atributes);
                targetList.Items.Add((item));
            }
        }
        catch (UnauthorizedAccessException)
        {
            MessageBox.Show("Odmowa dostępu do tego folderu. Brak uprawnień administratora.", 
                "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Wystąpił nieoczekiwany błąd: {ex.Message}");
        }
    }

    private void listView1_Resize(object sender, EventArgs e)
    {
        ListView listView = sender as ListView;
        int maxSize = listView.ClientRectangle.Width;

        int currentSize = 0;
        for (int i = 0; i < listView.Items.Count; i++)
        {
            currentSize+=listView.Columns[i].Width;
        }
        
        int remainingWidth = maxSize - currentSize;
        
        listView.Columns[0].Width = Math.Max(0,  remainingWidth);
    }

    private void ListView_KeyDown(object sender, KeyEventArgs e)
    {
        ListView activeListView = sender as ListView;
        
        if (e.KeyCode == Keys.Enter)
        {
            e.SuppressKeyPress = true;
            ListViewItem_DoubleClick(sender, EventArgs.Empty);
        }
        else if (e.KeyCode == Keys.F2)
        {
            e.SuppressKeyPress = true;
            if (activeListView.SelectedItems.Count > 0 && activeListView.SelectedItems[0].Text != "[..]")
            {
                activeListView.SelectedItems[0].BeginEdit();
            }
        }
        else if (e.KeyCode == Keys.F3)
        {
            e.SuppressKeyPress = true;
            PreviewTextFile(activeListView);
        }
        else if (e.KeyCode == Keys.F5 || e.KeyCode == Keys.F6)
        {
            e.SuppressKeyPress = true;

            ListView targetListView = (activeListView == listView1) ? listView2 : listView1;

            bool isMoveOperation = (e.KeyCode == Keys.F6);
            TransferSelectedItems(activeListView, targetListView, isMoveOperation);
        }
        else if (e.KeyCode == Keys.F7)
        {
            e.SuppressKeyPress = true;
            CreateNewFolder(activeListView);
        }
        else if (e.KeyCode == Keys.F8)
        {
            e.SuppressKeyPress = true;
            DeleteSelectedItem(activeListView);
        }
        
    }
    
    
    private void ListViewItem_DoubleClick(object sender, EventArgs e)
    {
        
        ListView listView = sender as ListView;

        if (listView != null && listView.SelectedItems.Count > 0)
        {
            string selectedName = listView.SelectedItems[0].Text;
            string selectedPath = listView.Tag.ToString();

            if (selectedName == "[..]")
            {
                DirectoryInfo dir = new DirectoryInfo(selectedPath);
                if (dir.Parent != null)
                {
                    LoadFilesAndFolders(dir.Parent.FullName, listView);
                }
                return;
            }
            
            string fullPath = Path.Combine(selectedPath, selectedName);

            if (Directory.Exists(fullPath))
            {
                LoadFilesAndFolders(fullPath, listView);
            }
            else if (File.Exists(fullPath))
            {
                try
                {
                    Process.Start(new ProcessStartInfo()
                    {
                        FileName = fullPath,
                        UseShellExecute = true
                    });
                }
                catch (Exception exception)
                {
                    MessageBox.Show($"Nie udało sie otworzyć pliku. Błąd: {exception.Message}");
                }
            }
            
        }

    }

    
    private void TransferSelectedItems(ListView sourceView, ListView targetView, bool isMove)
    {
        if (sourceView.SelectedItems.Count > 0 && sourceView.SelectedItems[0].Text != "[..]")
        {
            string selectedName = sourceView.SelectedItems[0].Text;
            
            string sourcePath = sourceView.Tag.ToString();
            string targetPath = targetView.Tag.ToString();
            
            string fullSourceFilePath = Path.Combine(sourcePath, selectedName);
            string fullTargetFilePath = Path.Combine(targetPath, selectedName);

            if (File.Exists(fullSourceFilePath))
            {
                try
                {
                    if (File.Exists(fullTargetFilePath))
                    {
                        DialogResult dialogResult = MessageBox.Show($"Plik {selectedName} już istnieje w miejscu docelowym. Czy chcesz go nadpisać?",
                                "Potwierdzenie", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                        if (dialogResult == DialogResult.No)
                        {
                            return;
                        }
                        if (isMove) File.Delete(fullTargetFilePath);
                    }
                    
                    if(isMove)
                    {
                        File.Move(fullSourceFilePath, fullTargetFilePath);
                        LoadFilesAndFolders(sourcePath, sourceView);
                        
                    }
                    else
                    {
                        File.Copy(fullSourceFilePath, fullTargetFilePath, true);
                    }
                    
                    
                    
                    LoadFilesAndFolders(targetPath, targetView);
                    string actionMove = isMove ? "przniesiony" : "skopiowany";
                    MessageBox.Show($"Plik {actionMove} pomyślnie!", "Sukces", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception e)
                {
                    string actionError = isMove ? "przenoszenia" : "kopiowania";
                    MessageBox.Show($"Błąd podczas {actionError}: {e.Message}", "Błąd",  MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                
            }
            
        }
        
    }

    private void LoadDrives(ComboBox targetComboBox)
    {
       targetComboBox.Items.Clear();
       DriveInfo[] allDrives = DriveInfo.GetDrives();

       foreach (DriveInfo drive in allDrives)
       {
           if (drive.IsReady)
           {
               targetComboBox.Items.Add(drive.Name);
           }
       }

       targetComboBox.SelectedIndex = 0;
    }

    private void ComboBox_SelectedIndexChanged(object sender, EventArgs e)
    {
        ComboBox activeComboBox = sender as ComboBox;

        if (activeComboBox != null && activeComboBox.SelectedItem != null)
        {
            string selectedDrive = activeComboBox.SelectedItem.ToString();

            ListView targetListView = (activeComboBox == comboBox1) ? listView1 : listView2;
            Label targetLabel = (activeComboBox == comboBox1) ? label1 : label2;
            
            LoadFilesAndFolders(selectedDrive, targetListView);
            UpdateDiskSpaceLabel(selectedDrive,  targetLabel);
            
            
        }
    }


    private void RenameElement(object sender, LabelEditEventArgs e)
    {
        if(e.Label == null) return;
        ListView listView = sender as ListView;
        
        string currentPath = listView.Tag.ToString();

        string oldName = listView.Items[e.Item].Text;
        string newName = e.Label;

        if (string.IsNullOrWhiteSpace(newName) || newName.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
        {
            e.CancelEdit = true;
            MessageBox.Show("Nieprawidłowa nazwa.", "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }
        string oldFullPath = Path.Combine(currentPath, oldName);
        string newFullPath = Path.Combine(currentPath, newName);
        
        if(oldFullPath == newFullPath) return;

        try
        {
            if (File.Exists(oldFullPath))
            {
                File.Move(oldFullPath, newFullPath);
            }
            else if (Directory.Exists(oldFullPath))
            {
                Directory.Move(oldFullPath, newFullPath);
            }

            this.BeginInvoke((MethodInvoker)delegate
            {
                LoadFilesAndFolders(currentPath, listView);
                ListView otherListView = (listView == listView1) ? listView2 : listView1;
                if (otherListView.Tag != null && otherListView.Tag.ToString() == currentPath)
                {
                    LoadFilesAndFolders(currentPath, otherListView);
                }
            });
        }
        catch (Exception exception)
        {
            e.CancelEdit = true;
            MessageBox.Show($"Błąd podczas zmiany nazwy: {exception.Message}", "Błąd", MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private void DeleteSelectedItem(ListView activeListViwe)
    {
        if (activeListViwe.SelectedItems.Count > 0 && activeListViwe.SelectedItems[0].Text != "..")
        {
            string selectedName = activeListViwe.SelectedItems[0].Text;
            string currentPath = activeListViwe.Tag.ToString();
            string fullPath = Path.Combine(currentPath, selectedName);
            
            DialogResult dialogResult = MessageBox.Show(
                $"Czy na pewno chcesz trwale usunąć '{selectedName}'?\nTej operacji nie można cofąć!",
                "Potwierdzenie usunięcia", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (dialogResult == DialogResult.Yes)
            {
                try
                {
                    if (File.Exists(fullPath))
                    {
                        File.Delete(fullPath);
                    }
                    else if (Directory.Exists(fullPath))
                    {
                        Directory.Delete(fullPath, true);
                    }
                    
                    LoadFilesAndFolders(currentPath, activeListViwe);

                    ListView otherListView = (activeListViwe == listView1) ? listView2 : listView1;
                    if (otherListView.Tag != null && otherListView.Tag.ToString() == currentPath)
                    {
                        LoadFilesAndFolders(currentPath, otherListView);
                    }
                }
                catch (Exception e)
                {
                    MessageBox.Show($"Błąd podczas usuwania: {e.Message}", "Błąd", MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
            
        }
    }

    private void CreateNewFolder(ListView activeListView)
    {
        if(activeListView.Tag == null) return;
        
        string currentPath = activeListView.Tag.ToString();
        string baseNeme = "Nowy folder";
        string newFolderName = baseNeme;
        string fullPath = Path.Combine(currentPath, newFolderName);
        
        int counter = 1;
        while (Directory.Exists(fullPath) || File.Exists(fullPath))
        {
            newFolderName = $"{baseNeme} ({counter})";
            fullPath = Path.Combine(currentPath, newFolderName);
            counter++;
        }

        try
        {
            Directory.CreateDirectory(fullPath);
            LoadFilesAndFolders(currentPath, activeListView);
            
            ListViewItem newItem = activeListView.FindItemWithText(newFolderName);
            if (newItem != null)
            {
                activeListView.SelectedItems.Clear();
                newItem.Selected = true;
                newItem.EnsureVisible();
                newItem.BeginEdit();
            }
            
            ListView otherListView = (activeListView == listView1) ? listView2 : listView1;
            if (otherListView.Tag != null && otherListView.Tag.ToString() == currentPath)
            {
                LoadFilesAndFolders(currentPath, otherListView);
            }
            
        }
        catch (Exception e)
        {
            MessageBox.Show($"Błąd podczas tworzenia folderu: {e.Message}", "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
    
    private void UpdateDiskSpaceLabel(string driveName, Label targetLabel)
    {
        try
        {
            DriveInfo drive =  new DriveInfo(driveName);

            if (drive.IsReady)
            {
                double freeSpace = drive.AvailableFreeSpace / (1024.0 * 1024 * 1024); 
                double totalSpaceGB = drive.TotalSize / (1024.0 * 1024 * 1024);

                targetLabel.Text = $"Wolne: {freeSpace:F1} GB z {totalSpaceGB:F1} GB";
            }
            else
            {
                targetLabel.Text = "Dysk niedostępny";
            }
        }
        catch (Exception e)
        {
            targetLabel.Text = "Brak danych o dysku";
        }
    }



    private void PreviewTextFile(ListView activeListView)
    {
        string selectedName = activeListView.SelectedItems[0].Text;
        string currentPath = activeListView.Tag.ToString();
        string fullPath = Path.Combine(currentPath, selectedName);

        if (File.Exists(fullPath))
        {
            string ext = Path.GetExtension(fullPath).ToLower();
            string[] textExtension = {".txt", ",log", ".ini", ".csv", ".cs", ".md", ".json", ".xml" };

            if (Array.Exists(textExtension, element => element == ext))
            {
                try
                {
                    string fileContent = File.ReadAllText(fullPath);

                    Form previewForm = new Form();
                    previewForm.Text = $"Podgląd: {selectedName}";
                    previewForm.Size = new Size(700, 600);
                    previewForm.StartPosition = FormStartPosition.CenterParent;
                    previewForm.Icon = this.Icon;
                    
                    TextBox textBox = new TextBox();
                    textBox.Multiline = true;
                    textBox.ReadOnly = true;
                    textBox.ScrollBars = ScrollBars.Both;
                    textBox.Dock = DockStyle.Fill;
                    
                    
                    textBox.Font = new Font("Consolas", 10);
                    textBox.Text = fileContent;
                    
                    textBox.SelectionStart = 0;
                    textBox.SelectionLength = 0;
                    
                    previewForm.Controls.Add(textBox);
                    previewForm.Show();
                }
                catch (Exception e)
                {
                    MessageBox.Show($"Błąd odczytu pliku: {e.Message}", "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Nasz podgląd obsługuje tylko pliki tekstowe (np. .txt, .cs, .ini).", 
                    "Informacja", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
    
    
    
    
    
    
    
    
}