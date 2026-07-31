namespace CHIMacro
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
            this.components = new System.ComponentModel.Container();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.MenuItemTechniques = new System.Windows.Forms.ToolStripMenuItem();
            this.MenuItemTCV = new System.Windows.Forms.ToolStripMenuItem();
            this.MenuItemTLSV = new System.Windows.Forms.ToolStripMenuItem();
            this.MenuItemTTAFEL = new System.Windows.Forms.ToolStripMenuItem();
            this.MenuItemTIT = new System.Windows.Forms.ToolStripMenuItem();
            this.MenuItemTIMP = new System.Windows.Forms.ToolStripMenuItem();
            this.MenuItemTCP = new System.Windows.Forms.ToolStripMenuItem();
            this.MenuItemTOCPT = new System.Windows.Forms.ToolStripMenuItem();
            this.menuItemFile = new System.Windows.Forms.ToolStripMenuItem();
            this.MenuItemFNew = new System.Windows.Forms.ToolStripMenuItem();
            this.MenuItemFRead = new System.Windows.Forms.ToolStripMenuItem();
            this.MenuItemFSave = new System.Windows.Forms.ToolStripMenuItem();
            this.MenuItemFSaveas = new System.Windows.Forms.ToolStripMenuItem();
            this.MenuItemSettings = new System.Windows.Forms.ToolStripMenuItem();
            this.listBoxTests = new System.Windows.Forms.ListBox();
            this.listBoxContextMenu = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.menuEdit = new System.Windows.Forms.ToolStripMenuItem();
            this.menuDelete = new System.Windows.Forms.ToolStripMenuItem();
            this.menuMTop = new System.Windows.Forms.ToolStripMenuItem();
            this.menuMBottom = new System.Windows.Forms.ToolStripMenuItem();
            this.labelTests = new System.Windows.Forms.Label();
            this.textBoxMPath = new System.Windows.Forms.TextBox();
            this.buttonMPath = new System.Windows.Forms.Button();
            this.labelMPath = new System.Windows.Forms.Label();
            this.menuStrip1.SuspendLayout();
            this.listBoxContextMenu.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.MenuItemTechniques,
            this.menuItemFile,
            this.MenuItemSettings});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(456, 28);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // MenuItemTechniques
            // 
            this.MenuItemTechniques.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.MenuItemTCV,
            this.MenuItemTLSV,
            this.MenuItemTTAFEL,
            this.MenuItemTIT,
            this.MenuItemTIMP,
            this.MenuItemTCP,
            this.MenuItemTOCPT});
            this.MenuItemTechniques.Name = "MenuItemTechniques";
            this.MenuItemTechniques.Size = new System.Drawing.Size(104, 24);
            this.MenuItemTechniques.Text = "Techniques";
            this.MenuItemTechniques.ToolTipText = "Add a electrochemical technique to the macro";
            // 
            // MenuItemTCV
            // 
            this.MenuItemTCV.Name = "MenuItemTCV";
            this.MenuItemTCV.Size = new System.Drawing.Size(348, 26);
            this.MenuItemTCV.Text = "CV - Cyclic Voltammetry";
            this.MenuItemTCV.Click += new System.EventHandler(this.MenuItemTCV_Click);
            // 
            // MenuItemTLSV
            // 
            this.MenuItemTLSV.Name = "MenuItemTLSV";
            this.MenuItemTLSV.Size = new System.Drawing.Size(348, 26);
            this.MenuItemTLSV.Text = "LSV - Linear Sweep Voltammetry";
            this.MenuItemTLSV.Click += new System.EventHandler(this.MenuItemTLSV_Click);
            // 
            // MenuItemTTAFEL
            // 
            this.MenuItemTTAFEL.Name = "MenuItemTTAFEL";
            this.MenuItemTTAFEL.Size = new System.Drawing.Size(348, 26);
            this.MenuItemTTAFEL.Text = "TAFEL - Tafel Plot";
            this.MenuItemTTAFEL.Click += new System.EventHandler(this.MenuItemTTAFEL_Click);
            // 
            // MenuItemTIT
            // 
            this.MenuItemTIT.Name = "MenuItemTIT";
            this.MenuItemTIT.Size = new System.Drawing.Size(348, 26);
            this.MenuItemTIT.Text = "i-t - Amperometric i-t Curve";
            this.MenuItemTIT.Click += new System.EventHandler(this.MenuItemTIT_Click);
            // 
            // MenuItemTIMP
            // 
            this.MenuItemTIMP.Name = "MenuItemTIMP";
            this.MenuItemTIMP.Size = new System.Drawing.Size(348, 26);
            this.MenuItemTIMP.Text = "IMP - A.C. Impedance";
            this.MenuItemTIMP.Click += new System.EventHandler(this.MenuItemTIMP_Click);
            // 
            // MenuItemTCP
            // 
            this.MenuItemTCP.Name = "MenuItemTCP";
            this.MenuItemTCP.Size = new System.Drawing.Size(348, 26);
            this.MenuItemTCP.Text = "CP - Chronopotentiometry";
            this.MenuItemTCP.Click += new System.EventHandler(this.MenuItemTCP_Click);
            // 
            // MenuItemTOCPT
            // 
            this.MenuItemTOCPT.Name = "MenuItemTOCPT";
            this.MenuItemTOCPT.Size = new System.Drawing.Size(348, 26);
            this.MenuItemTOCPT.Text = "OCPT - Open Circuit Potential - Time";
            this.MenuItemTOCPT.Click += new System.EventHandler(this.MenuItemTOCPT_Click);
            // 
            // menuItemFile
            // 
            this.menuItemFile.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.MenuItemFNew,
            this.MenuItemFRead,
            this.MenuItemFSave,
            this.MenuItemFSaveas});
            this.menuItemFile.Name = "menuItemFile";
            this.menuItemFile.Size = new System.Drawing.Size(46, 24);
            this.menuItemFile.Text = "File";
            this.menuItemFile.ToolTipText = "Read or save macro files";
            // 
            // MenuItemFNew
            // 
            this.MenuItemFNew.Name = "MenuItemFNew";
            this.MenuItemFNew.Size = new System.Drawing.Size(239, 26);
            this.MenuItemFNew.Text = "New Macro";
            this.MenuItemFNew.Click += new System.EventHandler(this.MenuItemFNew_Click);
            // 
            // MenuItemFRead
            // 
            this.MenuItemFRead.Name = "MenuItemFRead";
            this.MenuItemFRead.Size = new System.Drawing.Size(239, 26);
            this.MenuItemFRead.Text = "Read Macro";
            this.MenuItemFRead.Click += new System.EventHandler(this.MenuItemFRead_Click);
            // 
            // MenuItemFSave
            // 
            this.MenuItemFSave.AccessibleName = "";
            this.MenuItemFSave.Name = "MenuItemFSave";
            this.MenuItemFSave.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.S)));
            this.MenuItemFSave.Size = new System.Drawing.Size(239, 26);
            this.MenuItemFSave.Text = "Save Macro";
            this.MenuItemFSave.Click += new System.EventHandler(this.MenuItemFSave_Click);
            // 
            // MenuItemFSaveas
            // 
            this.MenuItemFSaveas.Name = "MenuItemFSaveas";
            this.MenuItemFSaveas.ShortcutKeys = ((System.Windows.Forms.Keys)(((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Shift) 
            | System.Windows.Forms.Keys.S)));
            this.MenuItemFSaveas.Size = new System.Drawing.Size(239, 26);
            this.MenuItemFSaveas.Text = "Save As";
            this.MenuItemFSaveas.Click += new System.EventHandler(this.MenuItemFSaveas_Click);
            // 
            // MenuItemSettings
            // 
            this.MenuItemSettings.Name = "MenuItemSettings";
            this.MenuItemSettings.Size = new System.Drawing.Size(81, 24);
            this.MenuItemSettings.Text = "Settings";
            this.MenuItemSettings.Visible = false;
            // 
            // listBoxTests
            // 
            this.listBoxTests.AllowDrop = true;
            this.listBoxTests.ContextMenuStrip = this.listBoxContextMenu;
            this.listBoxTests.FormattingEnabled = true;
            this.listBoxTests.ItemHeight = 15;
            this.listBoxTests.Location = new System.Drawing.Point(15, 64);
            this.listBoxTests.Name = "listBoxTests";
            this.listBoxTests.Size = new System.Drawing.Size(423, 349);
            this.listBoxTests.TabIndex = 1;
            this.listBoxTests.DragDrop += new System.Windows.Forms.DragEventHandler(this.listBoxTests_DragDrop);
            this.listBoxTests.DragOver += new System.Windows.Forms.DragEventHandler(this.listBoxTests_DragOver);
            this.listBoxTests.DoubleClick += new System.EventHandler(this.ListBoxTests_DoubleClick);
            this.listBoxTests.MouseDown += new System.Windows.Forms.MouseEventHandler(this.listBoxTests_MouseDown);
            this.listBoxTests.MouseMove += new System.Windows.Forms.MouseEventHandler(this.listBoxTests_MouseMove);
            this.listBoxTests.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.listBoxTests.DrawItem += new System.Windows.Forms.DrawItemEventHandler(this.listBoxTests_DrawItem);
            // 
            // listBoxContextMenu
            // 
            this.listBoxContextMenu.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.listBoxContextMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuEdit,
            this.menuDelete,
            this.menuMTop,
            this.menuMBottom});
            this.listBoxContextMenu.Name = "listBoxContextMenu";
            this.listBoxContextMenu.Size = new System.Drawing.Size(201, 100);
            // 
            // menuEdit
            // 
            this.menuEdit.Name = "menuEdit";
            this.menuEdit.Size = new System.Drawing.Size(200, 24);
            this.menuEdit.Text = "Edit";
            this.menuEdit.Click += new System.EventHandler(this.ListBoxMenuEdit_Click);
            // 
            // menuDelete
            // 
            this.menuDelete.Name = "menuDelete";
            this.menuDelete.Size = new System.Drawing.Size(200, 24);
            this.menuDelete.Text = "Delete";
            this.menuDelete.Click += new System.EventHandler(this.ListBoxMenuDelete_Click);
            // 
            // menuMTop
            // 
            this.menuMTop.Name = "menuMTop";
            this.menuMTop.Size = new System.Drawing.Size(200, 24);
            this.menuMTop.Text = "Move to top";
            this.menuMTop.Click += new System.EventHandler(this.ListBoxMenuMTop_Click);
            // 
            // menuMBottom
            // 
            this.menuMBottom.Name = "menuMBottom";
            this.menuMBottom.Size = new System.Drawing.Size(200, 24);
            this.menuMBottom.Text = "Move to bottom";
            this.menuMBottom.Click += new System.EventHandler(this.ListBoxMenuMBottom_Click);
            // 
            // labelTests
            // 
            this.labelTests.AutoSize = true;
            this.labelTests.Location = new System.Drawing.Point(12, 37);
            this.labelTests.Name = "labelTests";
            this.labelTests.Size = new System.Drawing.Size(47, 15);
            this.labelTests.TabIndex = 2;
            this.labelTests.Text = "Tests";
            // 
            // textBoxMPath
            // 
            this.textBoxMPath.Location = new System.Drawing.Point(15, 448);
            this.textBoxMPath.Name = "textBoxMPath";
            this.textBoxMPath.Size = new System.Drawing.Size(290, 25);
            this.textBoxMPath.TabIndex = 3;
            // 
            // buttonMPath
            // 
            this.buttonMPath.Location = new System.Drawing.Point(311, 448);
            this.buttonMPath.Name = "buttonMPath";
            this.buttonMPath.Size = new System.Drawing.Size(126, 24);
            this.buttonMPath.TabIndex = 4;
            this.buttonMPath.Text = "Open Folder";
            this.buttonMPath.UseVisualStyleBackColor = true;
            this.buttonMPath.Click += new System.EventHandler(this.buttonMPath_Click);
            // 
            // labelMPath
            // 
            this.labelMPath.AutoSize = true;
            this.labelMPath.Location = new System.Drawing.Point(12, 426);
            this.labelMPath.Name = "labelMPath";
            this.labelMPath.Size = new System.Drawing.Size(151, 15);
            this.labelMPath.TabIndex = 5;
            this.labelMPath.Text = "Save data files to";
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(456, 500);
            this.Controls.Add(this.labelMPath);
            this.Controls.Add(this.buttonMPath);
            this.Controls.Add(this.textBoxMPath);
            this.Controls.Add(this.labelTests);
            this.Controls.Add(this.listBoxTests);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "MainForm";
            this.Text = "CHIMacro 6";
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.listBoxContextMenu.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem MenuItemTechniques;
        private System.Windows.Forms.ToolStripMenuItem MenuItemTCV;
        private System.Windows.Forms.ToolStripMenuItem MenuItemTLSV;
        private System.Windows.Forms.ToolStripMenuItem MenuItemTTAFEL;
        private System.Windows.Forms.ToolStripMenuItem MenuItemTIT;
        private System.Windows.Forms.ToolStripMenuItem MenuItemTIMP;
        private System.Windows.Forms.ToolStripMenuItem MenuItemTCP;
        private System.Windows.Forms.ToolStripMenuItem MenuItemTOCPT;
        private System.Windows.Forms.ToolStripMenuItem menuItemFile;
        private System.Windows.Forms.ToolStripMenuItem MenuItemFNew;
        private System.Windows.Forms.ToolStripMenuItem MenuItemFRead;
        private System.Windows.Forms.ToolStripMenuItem MenuItemFSave;
        private System.Windows.Forms.ToolStripMenuItem MenuItemFSaveas;
        private System.Windows.Forms.ToolStripMenuItem MenuItemSettings;
        private System.Windows.Forms.ListBox listBoxTests;
        private System.Windows.Forms.Label labelTests;
        private System.Windows.Forms.ContextMenuStrip listBoxContextMenu;
        private System.Windows.Forms.ToolStripMenuItem menuEdit;
        private System.Windows.Forms.ToolStripMenuItem menuDelete;
        private System.Windows.Forms.ToolStripMenuItem menuMTop;
        private System.Windows.Forms.ToolStripMenuItem menuMBottom;
        private System.Windows.Forms.TextBox textBoxMPath;
        private System.Windows.Forms.Button buttonMPath;
        private System.Windows.Forms.Label labelMPath;
    }
}