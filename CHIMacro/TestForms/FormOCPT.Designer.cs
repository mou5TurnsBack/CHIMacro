namespace CHIMacro.TestForms
{
    partial class FormOCPT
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
            this.lbl_st = new System.Windows.Forms.Label();
            this.txt_st = new System.Windows.Forms.TextBox();
            this.lbl_si = new System.Windows.Forms.Label();
            this.txt_si = new System.Windows.Forms.TextBox();
            this.lbl_eh = new System.Windows.Forms.Label();
            this.txt_eh = new System.Windows.Forms.TextBox();
            this.lbl_el = new System.Windows.Forms.Label();
            this.txt_el = new System.Windows.Forms.TextBox();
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
            this.btnOK.TabIndex = 11;
            this.btnOK.Text = "OK";
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(640, 86);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(116, 35);
            this.btnCancel.TabIndex = 10;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // lbl_st
            // 
            this.lbl_st.AutoSize = true;
            this.lbl_st.Location = new System.Drawing.Point(28, 33);
            this.lbl_st.Name = "lbl_st";
            this.lbl_st.Size = new System.Drawing.Size(119, 15);
            this.lbl_st.TabIndex = 9;
            this.lbl_st.Text = "Run Time (sec)";
            // 
            // txt_st
            // 
            this.txt_st.Location = new System.Drawing.Point(180, 30);
            this.txt_st.Name = "txt_st";
            this.txt_st.Size = new System.Drawing.Size(220, 25);
            this.txt_st.TabIndex = 8;
            // 
            // lbl_si
            // 
            this.lbl_si.AutoSize = true;
            this.lbl_si.Location = new System.Drawing.Point(28, 66);
            this.lbl_si.Name = "lbl_si";
            this.lbl_si.Size = new System.Drawing.Size(175, 15);
            this.lbl_si.TabIndex = 7;
            this.lbl_si.Text = "Sample Interval (sec)";
            // 
            // txt_si
            // 
            this.txt_si.Location = new System.Drawing.Point(180, 63);
            this.txt_si.Name = "txt_si";
            this.txt_si.Size = new System.Drawing.Size(220, 25);
            this.txt_si.TabIndex = 6;
            // 
            // lbl_eh
            // 
            this.lbl_eh.AutoSize = true;
            this.lbl_eh.Location = new System.Drawing.Point(28, 99);
            this.lbl_eh.Name = "lbl_eh";
            this.lbl_eh.Size = new System.Drawing.Size(135, 15);
            this.lbl_eh.TabIndex = 5;
            this.lbl_eh.Text = "High E Limit (V)";
            // 
            // txt_eh
            // 
            this.txt_eh.Location = new System.Drawing.Point(180, 96);
            this.txt_eh.Name = "txt_eh";
            this.txt_eh.Size = new System.Drawing.Size(220, 25);
            this.txt_eh.TabIndex = 4;
            // 
            // lbl_el
            // 
            this.lbl_el.AutoSize = true;
            this.lbl_el.Location = new System.Drawing.Point(28, 132);
            this.lbl_el.Name = "lbl_el";
            this.lbl_el.Size = new System.Drawing.Size(127, 15);
            this.lbl_el.TabIndex = 3;
            this.lbl_el.Text = "Low E Limit (V)";
            // 
            // txt_el
            // 
            this.txt_el.Location = new System.Drawing.Point(180, 129);
            this.txt_el.Name = "txt_el";
            this.txt_el.Size = new System.Drawing.Size(220, 25);
            this.txt_el.TabIndex = 2;
            // 
            // lbl_fileName
            // 
            this.lbl_fileName.AutoSize = true;
            this.lbl_fileName.Location = new System.Drawing.Point(28, 180);
            this.lbl_fileName.Name = "lbl_fileName";
            this.lbl_fileName.Size = new System.Drawing.Size(79, 15);
            this.lbl_fileName.TabIndex = 1;
            this.lbl_fileName.Text = "File Name";
            // 
            // txt_fileName
            // 
            this.txt_fileName.Location = new System.Drawing.Point(180, 177);
            this.txt_fileName.Name = "txt_fileName";
            this.txt_fileName.Size = new System.Drawing.Size(575, 25);
            this.txt_fileName.TabIndex = 0;
            // 
            // checkBoxAutoNaming
            // 
            this.checkBoxAutoNaming.AutoSize = true;
            this.checkBoxAutoNaming.Location = new System.Drawing.Point(638, 135);
            this.checkBoxAutoNaming.Name = "checkBoxAutoNaming";
            this.checkBoxAutoNaming.Size = new System.Drawing.Size(117, 19);
            this.checkBoxAutoNaming.TabIndex = 12;
            this.checkBoxAutoNaming.Text = "Auto Naming";
            this.checkBoxAutoNaming.UseVisualStyleBackColor = true;
            this.checkBoxAutoNaming.CheckedChanged += new System.EventHandler(this.checkBoxAutoNaming_CheckedChanged);
            // 
            // FormOCPT
            // 
            this.ClientSize = new System.Drawing.Size(800, 240);
            this.Controls.Add(this.checkBoxAutoNaming);
            this.Controls.Add(this.txt_fileName);
            this.Controls.Add(this.lbl_fileName);
            this.Controls.Add(this.txt_el);
            this.Controls.Add(this.lbl_el);
            this.Controls.Add(this.txt_eh);
            this.Controls.Add(this.lbl_eh);
            this.Controls.Add(this.txt_si);
            this.Controls.Add(this.lbl_si);
            this.Controls.Add(this.txt_st);
            this.Controls.Add(this.lbl_st);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnOK);
            this.Name = "FormOCPT";
            this.Text = "Open Circuit Potential - Time Parameters";
            this.ResumeLayout(false);
            this.PerformLayout();

        }
        #endregion
        private System.Windows.Forms.Button btnOK, btnCancel;
        private System.Windows.Forms.Label lbl_st, lbl_si, lbl_eh, lbl_el, lbl_fileName;
        private System.Windows.Forms.TextBox txt_st, txt_si, txt_eh, txt_el, txt_fileName;
        private System.Windows.Forms.CheckBox checkBoxAutoNaming;
    }
}
