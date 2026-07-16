namespace CHIMacro.TestForms
{
    partial class FormTAFEL
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }
        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            this.btnOK = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.lbl_ei = new System.Windows.Forms.Label();
            this.txt_ei = new System.Windows.Forms.TextBox();
            this.lbl_ef = new System.Windows.Forms.Label();
            this.txt_ef = new System.Windows.Forms.TextBox();
            this.lbl_cl = new System.Windows.Forms.Label();
            this.txt_cl = new System.Windows.Forms.TextBox();
            this.lbl_ht = new System.Windows.Forms.Label();
            this.txt_ht = new System.Windows.Forms.TextBox();
            this.lbl_v = new System.Windows.Forms.Label();
            this.txt_v = new System.Windows.Forms.TextBox();
            this.lbl_qt = new System.Windows.Forms.Label();
            this.txt_qt = new System.Windows.Forms.TextBox();
            this.lbl_sens = new System.Windows.Forms.Label();
            this.cbo_sens = new System.Windows.Forms.ComboBox();
            this.chk_autoSens = new System.Windows.Forms.CheckBox();
            this.lbl_fileName = new System.Windows.Forms.Label();
            this.txt_fileName = new System.Windows.Forms.TextBox();
            this.checkBoxAutoNaming = new System.Windows.Forms.CheckBox();
            this.SuspendLayout();
            // 
            // btnOK
            // 
            this.btnOK.Location = new System.Drawing.Point(640, 26);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(116, 35);
            this.btnOK.TabIndex = 18;
            this.btnOK.Text = "OK";
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(640, 86);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(116, 35);
            this.btnCancel.TabIndex = 17;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // lbl_ei
            // 
            this.lbl_ei.AutoSize = true;
            this.lbl_ei.Location = new System.Drawing.Point(28, 33);
            this.lbl_ei.Name = "lbl_ei";
            this.lbl_ei.Size = new System.Drawing.Size(87, 15);
            this.lbl_ei.TabIndex = 16;
            this.lbl_ei.Text = "Init E (V)";
            // 
            // txt_ei
            // 
            this.txt_ei.Location = new System.Drawing.Point(180, 30);
            this.txt_ei.Name = "txt_ei";
            this.txt_ei.Size = new System.Drawing.Size(220, 25);
            this.txt_ei.TabIndex = 15;
            // 
            // lbl_ef
            // 
            this.lbl_ef.AutoSize = true;
            this.lbl_ef.Location = new System.Drawing.Point(28, 66);
            this.lbl_ef.Name = "lbl_ef";
            this.lbl_ef.Size = new System.Drawing.Size(95, 15);
            this.lbl_ef.TabIndex = 14;
            this.lbl_ef.Text = "Final E (V)";
            // 
            // txt_ef
            // 
            this.txt_ef.Location = new System.Drawing.Point(180, 63);
            this.txt_ef.Name = "txt_ef";
            this.txt_ef.Size = new System.Drawing.Size(220, 25);
            this.txt_ef.TabIndex = 13;
            // 
            // lbl_cl
            // 
            this.lbl_cl.AutoSize = true;
            this.lbl_cl.Location = new System.Drawing.Point(28, 99);
            this.lbl_cl.Name = "lbl_cl";
            this.lbl_cl.Size = new System.Drawing.Size(111, 15);
            this.lbl_cl.TabIndex = 12;
            this.lbl_cl.Text = "Sweep Segment";
            // 
            // txt_cl
            // 
            this.txt_cl.Location = new System.Drawing.Point(180, 96);
            this.txt_cl.Name = "txt_cl";
            this.txt_cl.Size = new System.Drawing.Size(220, 25);
            this.txt_cl.TabIndex = 11;
            // 
            // lbl_ht
            // 
            this.lbl_ht.AutoSize = true;
            this.lbl_ht.Location = new System.Drawing.Point(28, 132);
            this.lbl_ht.Name = "lbl_ht";
            this.lbl_ht.Size = new System.Drawing.Size(199, 15);
            this.lbl_ht.TabIndex = 10;
            this.lbl_ht.Text = "Hold Time at Final E (s)";
            // 
            // txt_ht
            // 
            this.txt_ht.Location = new System.Drawing.Point(180, 129);
            this.txt_ht.Name = "txt_ht";
            this.txt_ht.Size = new System.Drawing.Size(220, 25);
            this.txt_ht.TabIndex = 9;
            // 
            // lbl_v
            // 
            this.lbl_v.AutoSize = true;
            this.lbl_v.Location = new System.Drawing.Point(28, 165);
            this.lbl_v.Name = "lbl_v";
            this.lbl_v.Size = new System.Drawing.Size(127, 15);
            this.lbl_v.TabIndex = 8;
            this.lbl_v.Text = "Scan Rate (V/s)";
            // 
            // txt_v
            // 
            this.txt_v.Location = new System.Drawing.Point(180, 162);
            this.txt_v.Name = "txt_v";
            this.txt_v.Size = new System.Drawing.Size(220, 25);
            this.txt_v.TabIndex = 7;
            // 
            // lbl_qt
            // 
            this.lbl_qt.AutoSize = true;
            this.lbl_qt.Location = new System.Drawing.Point(28, 198);
            this.lbl_qt.Name = "lbl_qt";
            this.lbl_qt.Size = new System.Drawing.Size(135, 15);
            this.lbl_qt.TabIndex = 6;
            this.lbl_qt.Text = "Quiet Time (sec)";
            // 
            // txt_qt
            // 
            this.txt_qt.Location = new System.Drawing.Point(180, 195);
            this.txt_qt.Name = "txt_qt";
            this.txt_qt.Size = new System.Drawing.Size(220, 25);
            this.txt_qt.TabIndex = 5;
            // 
            // lbl_sens
            // 
            this.lbl_sens.AutoSize = true;
            this.lbl_sens.Location = new System.Drawing.Point(28, 231);
            this.lbl_sens.Name = "lbl_sens";
            this.lbl_sens.Size = new System.Drawing.Size(143, 15);
            this.lbl_sens.TabIndex = 4;
            this.lbl_sens.Text = "Sensitivity (A/V)";
            // 
            // cbo_sens
            // 
            this.cbo_sens.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbo_sens.Items.AddRange(new object[] {
            "1.e-12",
            "1.e-11",
            "1.e-10",
            "1.e-9",
            "1.e-8",
            "1.e-7",
            "1.e-6",
            "1.e-5",
            "1.e-4",
            "1.e-3",
            "1.e-2",
            "1.e-1"});
            this.cbo_sens.Location = new System.Drawing.Point(180, 228);
            this.cbo_sens.Name = "cbo_sens";
            this.cbo_sens.Size = new System.Drawing.Size(220, 23);
            this.cbo_sens.TabIndex = 3;
            // 
            // chk_autoSens
            // 
            this.chk_autoSens.Location = new System.Drawing.Point(30, 264);
            this.chk_autoSens.Name = "chk_autoSens";
            this.chk_autoSens.Size = new System.Drawing.Size(120, 22);
            this.chk_autoSens.TabIndex = 2;
            this.chk_autoSens.Text = "Auto Sens";
            // 
            // lbl_fileName
            // 
            this.lbl_fileName.AutoSize = true;
            this.lbl_fileName.Location = new System.Drawing.Point(28, 310);
            this.lbl_fileName.Name = "lbl_fileName";
            this.lbl_fileName.Size = new System.Drawing.Size(79, 15);
            this.lbl_fileName.TabIndex = 1;
            this.lbl_fileName.Text = "File Name";
            // 
            // txt_fileName
            // 
            this.txt_fileName.Location = new System.Drawing.Point(180, 307);
            this.txt_fileName.Name = "txt_fileName";
            this.txt_fileName.Size = new System.Drawing.Size(575, 25);
            this.txt_fileName.TabIndex = 0;
            // 
            // checkBoxAutoNaming
            // 
            this.checkBoxAutoNaming.AutoSize = true;
            this.checkBoxAutoNaming.Location = new System.Drawing.Point(638, 267);
            this.checkBoxAutoNaming.Name = "checkBoxAutoNaming";
            this.checkBoxAutoNaming.Size = new System.Drawing.Size(117, 19);
            this.checkBoxAutoNaming.TabIndex = 19;
            this.checkBoxAutoNaming.Text = "Auto Naming";
            this.checkBoxAutoNaming.UseVisualStyleBackColor = true;
            this.checkBoxAutoNaming.CheckedChanged += new System.EventHandler(this.checkBoxAutoNaming_CheckedChanged);
            // 
            // FormTAFEL
            // 
            this.ClientSize = new System.Drawing.Size(800, 360);
            this.Controls.Add(this.checkBoxAutoNaming);
            this.Controls.Add(this.txt_fileName);
            this.Controls.Add(this.lbl_fileName);
            this.Controls.Add(this.chk_autoSens);
            this.Controls.Add(this.cbo_sens);
            this.Controls.Add(this.lbl_sens);
            this.Controls.Add(this.txt_qt);
            this.Controls.Add(this.lbl_qt);
            this.Controls.Add(this.txt_v);
            this.Controls.Add(this.lbl_v);
            this.Controls.Add(this.txt_ht);
            this.Controls.Add(this.lbl_ht);
            this.Controls.Add(this.txt_cl);
            this.Controls.Add(this.lbl_cl);
            this.Controls.Add(this.txt_ef);
            this.Controls.Add(this.lbl_ef);
            this.Controls.Add(this.txt_ei);
            this.Controls.Add(this.lbl_ei);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnOK);
            this.Name = "FormTAFEL";
            this.Text = "Tafel Plot Parameters";
            this.ResumeLayout(false);
            this.PerformLayout();

        }
        #endregion
        private System.Windows.Forms.Button btnOK, btnCancel;
        private System.Windows.Forms.Label lbl_ei, lbl_ef, lbl_cl, lbl_ht, lbl_v, lbl_qt, lbl_sens, lbl_fileName;
        private System.Windows.Forms.TextBox txt_ei, txt_ef, txt_cl, txt_ht, txt_v, txt_qt, txt_fileName;
        private System.Windows.Forms.ComboBox cbo_sens;
        private System.Windows.Forms.CheckBox chk_autoSens;
        private System.Windows.Forms.CheckBox checkBoxAutoNaming;
    }
}
