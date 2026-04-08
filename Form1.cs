namespace List_5_Task_1_Files_Manager;
using System.IO;
using System.Diagnostics;

public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();
        LoadFilesAndFolders(@"C:\", listView1);
        LoadFilesAndFolders(@"C:\", listView2);
        SetUpListView(listView1);
        SetUpListView(listView2);
        listView1.DoubleClick += new EventHandler(ListViewItem_DoubleClick);
        listView2.DoubleClick += new EventHandler(ListViewItem_DoubleClick);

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
}