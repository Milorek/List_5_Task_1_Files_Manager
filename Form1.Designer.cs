namespace List_5_Task_1_Files_Manager;

partial class Form1
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }

        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    /// Required method for Designer support - do not modify
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        panel1 = new System.Windows.Forms.Panel();
        label6 = new System.Windows.Forms.Label();
        label5 = new System.Windows.Forms.Label();
        label4 = new System.Windows.Forms.Label();
        label3 = new System.Windows.Forms.Label();
        panel2 = new System.Windows.Forms.Panel();
        tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
        panel3 = new System.Windows.Forms.Panel();
        listView1 = new System.Windows.Forms.ListView();
        ElementName = new System.Windows.Forms.ColumnHeader();
        FileType = new System.Windows.Forms.ColumnHeader();
        Size = new System.Windows.Forms.ColumnHeader();
        CreatedTime = new System.Windows.Forms.ColumnHeader();
        Attributes = new System.Windows.Forms.ColumnHeader();
        panel6 = new System.Windows.Forms.Panel();
        panel5 = new System.Windows.Forms.Panel();
        label1 = new System.Windows.Forms.Label();
        comboBox1 = new System.Windows.Forms.ComboBox();
        panel4 = new System.Windows.Forms.Panel();
        listView2 = new System.Windows.Forms.ListView();
        columnHeader6 = new System.Windows.Forms.ColumnHeader();
        columnHeader7 = new System.Windows.Forms.ColumnHeader();
        columnHeader8 = new System.Windows.Forms.ColumnHeader();
        columnHeader9 = new System.Windows.Forms.ColumnHeader();
        columnHeader10 = new System.Windows.Forms.ColumnHeader();
        panel8 = new System.Windows.Forms.Panel();
        panel7 = new System.Windows.Forms.Panel();
        label2 = new System.Windows.Forms.Label();
        comboBox2 = new System.Windows.Forms.ComboBox();
        panel9 = new System.Windows.Forms.Panel();
        fileSystemWatcher1 = new System.IO.FileSystemWatcher();
        columnHeader1 = new System.Windows.Forms.ColumnHeader();
        columnHeader2 = new System.Windows.Forms.ColumnHeader();
        columnHeader3 = new System.Windows.Forms.ColumnHeader();
        columnHeader4 = new System.Windows.Forms.ColumnHeader();
        columnHeader5 = new System.Windows.Forms.ColumnHeader();
        label7 = new System.Windows.Forms.Label();
        label8 = new System.Windows.Forms.Label();
        panel1.SuspendLayout();
        tableLayoutPanel1.SuspendLayout();
        panel3.SuspendLayout();
        panel5.SuspendLayout();
        panel4.SuspendLayout();
        panel7.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)fileSystemWatcher1).BeginInit();
        SuspendLayout();
        // 
        // panel1
        // 
        panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        panel1.Controls.Add(label8);
        panel1.Controls.Add(label7);
        panel1.Controls.Add(label6);
        panel1.Controls.Add(label5);
        panel1.Controls.Add(label4);
        panel1.Controls.Add(label3);
        panel1.Dock = System.Windows.Forms.DockStyle.Top;
        panel1.Location = new System.Drawing.Point(0, 0);
        panel1.Name = "panel1";
        panel1.Size = new System.Drawing.Size(800, 57);
        panel1.TabIndex = 0;
        // 
        // label6
        // 
        label6.Location = new System.Drawing.Point(308, 8);
        label6.Name = "label6";
        label6.Size = new System.Drawing.Size(77, 23);
        label6.TabIndex = 3;
        label6.Text = "F6 = Przenieś";
        // 
        // label5
        // 
        label5.Location = new System.Drawing.Point(232, 8);
        label5.Name = "label5";
        label5.Size = new System.Drawing.Size(70, 23);
        label5.TabIndex = 2;
        label5.Text = "F5 = Kopiuj";
        // 
        // label4
        // 
        label4.Location = new System.Drawing.Point(114, 8);
        label4.Name = "label4";
        label4.Size = new System.Drawing.Size(112, 23);
        label4.TabIndex = 1;
        label4.Text = "F3 = Podgląd pliku";
        // 
        // label3
        // 
        label3.Location = new System.Drawing.Point(3, 8);
        label3.Name = "label3";
        label3.Size = new System.Drawing.Size(105, 23);
        label3.TabIndex = 0;
        label3.Text = "F2 = Zmień nazwę";
        // 
        // panel2
        // 
        panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        panel2.Dock = System.Windows.Forms.DockStyle.Bottom;
        panel2.Location = new System.Drawing.Point(0, 401);
        panel2.Name = "panel2";
        panel2.Size = new System.Drawing.Size(800, 49);
        panel2.TabIndex = 1;
        // 
        // tableLayoutPanel1
        // 
        tableLayoutPanel1.CellBorderStyle = System.Windows.Forms.TableLayoutPanelCellBorderStyle.Single;
        tableLayoutPanel1.ColumnCount = 3;
        tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 45F));
        tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 10F));
        tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 45F));
        tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 45F));
        tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 10F));
        tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 45F));
        tableLayoutPanel1.Controls.Add(panel3, 0, 0);
        tableLayoutPanel1.Controls.Add(panel4, 2, 0);
        tableLayoutPanel1.Controls.Add(panel9, 1, 0);
        tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
        tableLayoutPanel1.Location = new System.Drawing.Point(0, 57);
        tableLayoutPanel1.Name = "tableLayoutPanel1";
        tableLayoutPanel1.RowCount = 1;
        tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
        tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
        tableLayoutPanel1.Size = new System.Drawing.Size(800, 344);
        tableLayoutPanel1.TabIndex = 2;
        // 
        // panel3
        // 
        panel3.Controls.Add(listView1);
        panel3.Controls.Add(panel6);
        panel3.Controls.Add(panel5);
        panel3.Dock = System.Windows.Forms.DockStyle.Fill;
        panel3.Location = new System.Drawing.Point(1, 1);
        panel3.Margin = new System.Windows.Forms.Padding(0);
        panel3.Name = "panel3";
        panel3.Size = new System.Drawing.Size(358, 342);
        panel3.TabIndex = 0;
        // 
        // listView1
        // 
        listView1.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] { ElementName, FileType, Size, CreatedTime, Attributes });
        listView1.Dock = System.Windows.Forms.DockStyle.Fill;
        listView1.FullRowSelect = true;
        listView1.LabelEdit = true;
        listView1.LabelWrap = false;
        listView1.Location = new System.Drawing.Point(0, 32);
        listView1.Name = "listView1";
        listView1.Size = new System.Drawing.Size(358, 283);
        listView1.TabIndex = 3;
        listView1.UseCompatibleStateImageBehavior = false;
        listView1.View = System.Windows.Forms.View.Details;
        listView1.MouseDoubleClick += ListViewItem_DoubleClick;
        // 
        // ElementName
        // 
        ElementName.Name = "ElementName";
        ElementName.Text = "Nazwa";
        // 
        // FileType
        // 
        FileType.Name = "FileType";
        FileType.Text = "Typ pliku";
        // 
        // Size
        // 
        Size.Name = "Size";
        Size.Text = "Rozmiar";
        // 
        // CreatedTime
        // 
        CreatedTime.Name = "CreatedTime";
        CreatedTime.Text = "Data utw.";
        // 
        // Attributes
        // 
        Attributes.Name = "Attributes";
        Attributes.Text = "Atrybuty";
        Attributes.Width = 126;
        // 
        // panel6
        // 
        panel6.Dock = System.Windows.Forms.DockStyle.Bottom;
        panel6.Location = new System.Drawing.Point(0, 315);
        panel6.Name = "panel6";
        panel6.Size = new System.Drawing.Size(358, 27);
        panel6.TabIndex = 2;
        // 
        // panel5
        // 
        panel5.Controls.Add(label1);
        panel5.Controls.Add(comboBox1);
        panel5.Dock = System.Windows.Forms.DockStyle.Top;
        panel5.Location = new System.Drawing.Point(0, 0);
        panel5.Name = "panel5";
        panel5.Size = new System.Drawing.Size(358, 32);
        panel5.TabIndex = 0;
        // 
        // label1
        // 
        label1.AutoSize = true;
        label1.Location = new System.Drawing.Point(54, -1);
        label1.Name = "label1";
        label1.Size = new System.Drawing.Size(38, 15);
        label1.TabIndex = 1;
        label1.Text = "label1";
        // 
        // comboBox1
        // 
        comboBox1.FormattingEnabled = true;
        comboBox1.Location = new System.Drawing.Point(0, 0);
        comboBox1.Name = "comboBox1";
        comboBox1.Size = new System.Drawing.Size(48, 23);
        comboBox1.TabIndex = 0;
        // 
        // panel4
        // 
        panel4.Controls.Add(listView2);
        panel4.Controls.Add(panel8);
        panel4.Controls.Add(panel7);
        panel4.Dock = System.Windows.Forms.DockStyle.Fill;
        panel4.Location = new System.Drawing.Point(440, 1);
        panel4.Margin = new System.Windows.Forms.Padding(0);
        panel4.Name = "panel4";
        panel4.Size = new System.Drawing.Size(359, 342);
        panel4.TabIndex = 1;
        // 
        // listView2
        // 
        listView2.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] { columnHeader6, columnHeader7, columnHeader8, columnHeader9, columnHeader10 });
        listView2.Dock = System.Windows.Forms.DockStyle.Fill;
        listView2.FullRowSelect = true;
        listView2.LabelEdit = true;
        listView2.Location = new System.Drawing.Point(0, 32);
        listView2.Name = "listView2";
        listView2.Size = new System.Drawing.Size(359, 283);
        listView2.TabIndex = 4;
        listView2.UseCompatibleStateImageBehavior = false;
        listView2.View = System.Windows.Forms.View.Details;
        // 
        // columnHeader6
        // 
        columnHeader6.Name = "columnHeader6";
        columnHeader6.Text = "Nazwa";
        // 
        // columnHeader7
        // 
        columnHeader7.Name = "columnHeader7";
        columnHeader7.Text = "Typ";
        // 
        // columnHeader8
        // 
        columnHeader8.Name = "columnHeader8";
        columnHeader8.Text = "Rozmiar";
        // 
        // columnHeader9
        // 
        columnHeader9.Name = "columnHeader9";
        columnHeader9.Text = "Data utworzenia";
        // 
        // columnHeader10
        // 
        columnHeader10.Name = "columnHeader10";
        columnHeader10.Text = "Atrybuty";
        // 
        // panel8
        // 
        panel8.Dock = System.Windows.Forms.DockStyle.Bottom;
        panel8.Location = new System.Drawing.Point(0, 315);
        panel8.Name = "panel8";
        panel8.Size = new System.Drawing.Size(359, 27);
        panel8.TabIndex = 3;
        // 
        // panel7
        // 
        panel7.Controls.Add(label2);
        panel7.Controls.Add(comboBox2);
        panel7.Dock = System.Windows.Forms.DockStyle.Top;
        panel7.Location = new System.Drawing.Point(0, 0);
        panel7.Name = "panel7";
        panel7.Size = new System.Drawing.Size(359, 32);
        panel7.TabIndex = 1;
        // 
        // label2
        // 
        label2.AutoSize = true;
        label2.Location = new System.Drawing.Point(54, -1);
        label2.Name = "label2";
        label2.Size = new System.Drawing.Size(38, 15);
        label2.TabIndex = 2;
        label2.Text = "label2";
        // 
        // comboBox2
        // 
        comboBox2.FormattingEnabled = true;
        comboBox2.Location = new System.Drawing.Point(0, 0);
        comboBox2.Name = "comboBox2";
        comboBox2.Size = new System.Drawing.Size(48, 23);
        comboBox2.TabIndex = 1;
        // 
        // panel9
        // 
        panel9.Dock = System.Windows.Forms.DockStyle.Fill;
        panel9.Location = new System.Drawing.Point(363, 4);
        panel9.Name = "panel9";
        panel9.Size = new System.Drawing.Size(73, 336);
        panel9.TabIndex = 2;
        // 
        // fileSystemWatcher1
        // 
        fileSystemWatcher1.EnableRaisingEvents = true;
        fileSystemWatcher1.SynchronizingObject = this;
        // 
        // columnHeader1
        // 
        columnHeader1.Name = "columnHeader1";
        // 
        // columnHeader2
        // 
        columnHeader2.Name = "columnHeader2";
        // 
        // columnHeader3
        // 
        columnHeader3.Name = "columnHeader3";
        // 
        // columnHeader4
        // 
        columnHeader4.Name = "columnHeader4";
        // 
        // columnHeader5
        // 
        columnHeader5.Name = "columnHeader5";
        // 
        // label7
        // 
        label7.Location = new System.Drawing.Point(391, 8);
        label7.Name = "label7";
        label7.Size = new System.Drawing.Size(106, 23);
        label7.TabIndex = 4;
        label7.Text = "F7 = Nowy Folder";
        // 
        // label8
        // 
        label8.Location = new System.Drawing.Point(493, 8);
        label8.Name = "label8";
        label8.Size = new System.Drawing.Size(106, 23);
        label8.TabIndex = 5;
        label8.Text = "F8 = Usuń";
        // 
        // Form1
        // 
        AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        BackColor = System.Drawing.SystemColors.Control;
        ClientSize = new System.Drawing.Size(800, 450);
        Controls.Add(tableLayoutPanel1);
        Controls.Add(panel2);
        Controls.Add(panel1);
        Location = new System.Drawing.Point(15, 15);
        panel1.ResumeLayout(false);
        tableLayoutPanel1.ResumeLayout(false);
        panel3.ResumeLayout(false);
        panel5.ResumeLayout(false);
        panel5.PerformLayout();
        panel4.ResumeLayout(false);
        panel7.ResumeLayout(false);
        panel7.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)fileSystemWatcher1).EndInit();
        ResumeLayout(false);
    }

    private System.Windows.Forms.Label label7;
    private System.Windows.Forms.Label label8;

    private System.Windows.Forms.Label label6;

    private System.Windows.Forms.Label label5;

    private System.Windows.Forms.Label label4;

    private System.Windows.Forms.Label label3;

    private System.Windows.Forms.Label label1;
    private System.Windows.Forms.Label label2;

    private System.Windows.Forms.ComboBox comboBox1;
    private System.Windows.Forms.ComboBox comboBox2;

    private System.Windows.Forms.ColumnHeader columnHeader6;
    private System.Windows.Forms.ColumnHeader columnHeader7;
    private System.Windows.Forms.ColumnHeader columnHeader8;
    private System.Windows.Forms.ColumnHeader columnHeader9;
    private System.Windows.Forms.ColumnHeader columnHeader10;
    private System.Windows.Forms.ListView listView2;

    private System.Windows.Forms.ColumnHeader ElementName;

    private System.Windows.Forms.ColumnHeader CreatedTime;

    private System.Windows.Forms.ColumnHeader columnHeader1;
    private System.Windows.Forms.ColumnHeader columnHeader2;
    private System.Windows.Forms.ColumnHeader columnHeader3;
    private System.Windows.Forms.ColumnHeader columnHeader4;
    private System.Windows.Forms.ColumnHeader columnHeader5;

    private System.Windows.Forms.ColumnHeader Attributes;

    private System.Windows.Forms.ColumnHeader Size;

    private System.Windows.Forms.ColumnHeader FileType;

    private System.Windows.Forms.ListView listView1;

    private System.IO.FileSystemWatcher fileSystemWatcher1;

    private System.Windows.Forms.Panel panel9;

    private System.Windows.Forms.Panel panel7;
    private System.Windows.Forms.Panel panel8;

    private System.Windows.Forms.Panel panel6;

    private System.Windows.Forms.Panel panel5;

    private System.Windows.Forms.Panel panel4;

    private System.Windows.Forms.Panel panel3;

    private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;

    private System.Windows.Forms.Panel panel2;

    private System.Windows.Forms.Panel panel1;

    #endregion
}