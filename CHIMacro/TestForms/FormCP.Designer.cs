namespace CHIMacro.TestForms
{
    partial class FormCP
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
            this.lbl_ic = new System.Windows.Forms.Label();
            this.txt_ic = new System.Windows.Forms.TextBox();
            this.lbl_ia = new System.Windows.Forms.Label();
            this.txt_ia = new System.Windows.Forms.TextBox();
            this.lbl_eh = new System.Windows.Forms.Label();
            this.txt_eh = new System.Windows.Forms.TextBox();
            this.lbl_ht = new System.Windows.Forms.Label();
            this.txt_ht = new System.Windows.Forms.TextBox();
            this.lbl_el = new System.Windows.Forms.Label();
            this.txt_el = new System.Windows.Forms.TextBox();
            this.lbl_lt = new System.Windows.Forms.Label();
            this.txt_lt = new System.Windows.Forms.TextBox();
            this.lbl_tc = new System.Windows.Forms.Label();
            this.txt_tc = new System.Windows.Forms.TextBox();
            this.lbl_ta = new System.Windows.Forms.Label();
            this.txt_ta = new System.Windows.Forms.TextBox();
            this.lbl_pn = new System.Windows.Forms.Label();
            this.cbo_pn = new System.Windows.Forms.ComboBox();
            this.lbl_si = new System.Windows.Forms.Label();
            this.txt_si = new System.Windows.Forms.TextBox();
            this.lbl_cl = new System.Windows.Forms.Label();
            this.txt_cl = new System.Windows.Forms.TextBox();
            this.gbox_priority = new System.Windows.Forms.GroupBox();
            this.rad_potential = new System.Windows.Forms.RadioButton();
            this.rad_time = new System.Windows.Forms.RadioButton();
            this.lbl_fileName = new System.Windows.Forms.Label();
            this.txt_fileName = new System.Windows.Forms.TextBox();
            this.checkBoxAutoNaming = new System.Windows.Forms.CheckBox();
            this.gbox_priority.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnOK
            // 
            this.btnOK.Location = new System.Drawing.Point(640, 26);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(116, 35);
            this.btnOK.TabIndex = 26;
            this.btnOK.Text = "OK";
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(640, 86);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(116, 35);
            this.btnCancel.TabIndex = 25;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // lbl_ic
            // 
            this.lbl_ic.AutoSize = true;
            this.lbl_ic.Location = new System.Drawing.Point(28, 33);
            this.lbl_ic.Name = "lbl_ic";
            this.lbl_ic.Size = new System.Drawing.Size(167, 15);
            this.lbl_ic.TabIndex = 24;
            this.lbl_ic.Text = "Cathodic Current (A)";
            // 
            // txt_ic
            // 
            this.txt_ic.Location = new System.Drawing.Point(180, 30);
            this.txt_ic.Name = "txt_ic";
            this.txt_ic.Size = new System.Drawing.Size(220, 25);
            this.txt_ic.TabIndex = 23;
            // 
            // lbl_ia
            // 
            this.lbl_ia.AutoSize = true;
            this.lbl_ia.Location = new System.Drawing.Point(28, 66);
            this.lbl_ia.Name = "lbl_ia";
            this.lbl_ia.Size = new System.Drawing.Size(151, 15);
            this.lbl_ia.TabIndex = 22;
            this.lbl_ia.Text = "Anodic Current (A)";
            // 
            // txt_ia
            // 
            this.txt_ia.Location = new System.Drawing.Point(180, 63);
            this.txt_ia.Name = "txt_ia";
            this.txt_ia.Size = new System.Drawing.Size(220, 25);
            this.txt_ia.TabIndex = 21;
            // 
            // lbl_eh
            // 
            this.lbl_eh.AutoSize = true;
            this.lbl_eh.Location = new System.Drawing.Point(28, 99);
            this.lbl_eh.Name = "lbl_eh";
            this.lbl_eh.Size = new System.Drawing.Size(135, 15);
            this.lbl_eh.TabIndex = 20;
            this.lbl_eh.Text = "High E Limit (V)";
            // 
            // txt_eh
            // 
            this.txt_eh.Location = new System.Drawing.Point(180, 96);
            this.txt_eh.Name = "txt_eh";
            this.txt_eh.Size = new System.Drawing.Size(220, 25);
            this.txt_eh.TabIndex = 19;
            // 
            // lbl_ht
            // 
            this.lbl_ht.AutoSize = true;
            this.lbl_ht.Location = new System.Drawing.Point(28, 132);
            this.lbl_ht.Name = "lbl_ht";
            this.lbl_ht.Size = new System.Drawing.Size(183, 15);
            this.lbl_ht.TabIndex = 18;
            this.lbl_ht.Text = "High E Hold Time (sec)";
            // 
            // txt_ht
            // 
            this.txt_ht.Location = new System.Drawing.Point(180, 129);
            this.txt_ht.Name = "txt_ht";
            this.txt_ht.Size = new System.Drawing.Size(220, 25);
            this.txt_ht.TabIndex = 17;
            // 
            // lbl_el
            // 
            this.lbl_el.AutoSize = true;
            this.lbl_el.Location = new System.Drawing.Point(28, 165);
            this.lbl_el.Name = "lbl_el";
            this.lbl_el.Size = new System.Drawing.Size(127, 15);
            this.lbl_el.TabIndex = 16;
            this.lbl_el.Text = "Low E Limit (V)";
            // 
            // txt_el
            // 
            this.txt_el.Location = new System.Drawing.Point(180, 162);
            this.txt_el.Name = "txt_el";
            this.txt_el.Size = new System.Drawing.Size(220, 25);
            this.txt_el.TabIndex = 15;
            // 
            // lbl_lt
            // 
            this.lbl_lt.AutoSize = true;
            this.lbl_lt.Location = new System.Drawing.Point(28, 198);
            this.lbl_lt.Name = "lbl_lt";
            this.lbl_lt.Size = new System.Drawing.Size(175, 15);
            this.lbl_lt.TabIndex = 14;
            this.lbl_lt.Text = "Low E Hold time (sec)";
            // 
            // txt_lt
            // 
            this.txt_lt.Location = new System.Drawing.Point(180, 195);
            this.txt_lt.Name = "txt_lt";
            this.txt_lt.Size = new System.Drawing.Size(220, 25);
            this.txt_lt.TabIndex = 13;
            // 
            // lbl_tc
            // 
            this.lbl_tc.AutoSize = true;
            this.lbl_tc.Location = new System.Drawing.Point(28, 231);
            this.lbl_tc.Name = "lbl_tc";
            this.lbl_tc.Size = new System.Drawing.Size(159, 15);
            this.lbl_tc.TabIndex = 12;
            this.lbl_tc.Text = "Cathodic Time (sec)";
            // 
            // txt_tc
            // 
            this.txt_tc.Location = new System.Drawing.Point(180, 228);
            this.txt_tc.Name = "txt_tc";
            this.txt_tc.Size = new System.Drawing.Size(220, 25);
            this.txt_tc.TabIndex = 11;
            // 
            // lbl_ta
            // 
            this.lbl_ta.AutoSize = true;
            this.lbl_ta.Location = new System.Drawing.Point(28, 264);
            this.lbl_ta.Name = "lbl_ta";
            this.lbl_ta.Size = new System.Drawing.Size(143, 15);
            this.lbl_ta.TabIndex = 10;
            this.lbl_ta.Text = "Anodic Time (sec)";
            // 
            // txt_ta
            // 
            this.txt_ta.Location = new System.Drawing.Point(180, 261);
            this.txt_ta.Name = "txt_ta";
            this.txt_ta.Size = new System.Drawing.Size(220, 25);
            this.txt_ta.TabIndex = 9;
            // 
            // lbl_pn
            // 
            this.lbl_pn.AutoSize = true;
            this.lbl_pn.Location = new System.Drawing.Point(28, 297);
            this.lbl_pn.Name = "lbl_pn";
            this.lbl_pn.Size = new System.Drawing.Size(135, 15);
            this.lbl_pn.TabIndex = 8;
            this.lbl_pn.Text = "Initial Polarity";
            // 
            // cbo_pn
            // 
            this.cbo_pn.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbo_pn.Items.AddRange(new object[] {
            "Cathodic",
            "Anodic"});
            this.cbo_pn.Location = new System.Drawing.Point(180, 294);
            this.cbo_pn.Name = "cbo_pn";
            this.cbo_pn.Size = new System.Drawing.Size(220, 23);
            this.cbo_pn.TabIndex = 7;
            // 
            // lbl_si
            // 
            this.lbl_si.AutoSize = true;
            this.lbl_si.Location = new System.Drawing.Point(28, 330);
            this.lbl_si.Name = "lbl_si";
            this.lbl_si.Size = new System.Drawing.Size(199, 15);
            this.lbl_si.TabIndex = 6;
            this.lbl_si.Text = "Data Storage Intvl (sec)";
            // 
            // txt_si
            // 
            this.txt_si.Location = new System.Drawing.Point(180, 327);
            this.txt_si.Name = "txt_si";
            this.txt_si.Size = new System.Drawing.Size(220, 25);
            this.txt_si.TabIndex = 5;
            // 
            // lbl_cl
            // 
            this.lbl_cl.AutoSize = true;
            this.lbl_cl.Location = new System.Drawing.Point(28, 363);
            this.lbl_cl.Name = "lbl_cl";
            this.lbl_cl.Size = new System.Drawing.Size(151, 15);
            this.lbl_cl.TabIndex = 4;
            this.lbl_cl.Text = "Number of Segments";
            // 
            // txt_cl
            // 
            this.txt_cl.Location = new System.Drawing.Point(180, 360);
            this.txt_cl.Name = "txt_cl";
            this.txt_cl.Size = new System.Drawing.Size(220, 25);
            this.txt_cl.TabIndex = 3;
            // 
            // gbox_priority
            // 
            this.gbox_priority.Controls.Add(this.rad_potential);
            this.gbox_priority.Controls.Add(this.rad_time);
            this.gbox_priority.Location = new System.Drawing.Point(30, 395);
            this.gbox_priority.Name = "gbox_priority";
            this.gbox_priority.Size = new System.Drawing.Size(370, 70);
            this.gbox_priority.TabIndex = 2;
            this.gbox_priority.TabStop = false;
            this.gbox_priority.Text = "Current Switching Priority";
            // 
            // rad_potential
            // 
            this.rad_potential.Location = new System.Drawing.Point(20, 30);
            this.rad_potential.Name = "rad_potential";
            this.rad_potential.Size = new System.Drawing.Size(104, 24);
            this.rad_potential.TabIndex = 0;
            this.rad_potential.Text = "Potential";
            // 
            // rad_time
            // 
            this.rad_time.Location = new System.Drawing.Point(200, 30);
            this.rad_time.Name = "rad_time";
            this.rad_time.Size = new System.Drawing.Size(104, 24);
            this.rad_time.TabIndex = 1;
            this.rad_time.Text = "Time";
            // 
            // lbl_fileName
            // 
            this.lbl_fileName.AutoSize = true;
            this.lbl_fileName.Location = new System.Drawing.Point(28, 480);
            this.lbl_fileName.Name = "lbl_fileName";
            this.lbl_fileName.Size = new System.Drawing.Size(79, 15);
            this.lbl_fileName.TabIndex = 1;
            this.lbl_fileName.Text = "File Name";
            // 
            // txt_fileName
            // 
            this.txt_fileName.Location = new System.Drawing.Point(180, 477);
            this.txt_fileName.Name = "txt_fileName";
            this.txt_fileName.Size = new System.Drawing.Size(575, 25);
            this.txt_fileName.TabIndex = 0;
            // 
            // checkBoxAutoNaming
            // 
            this.checkBoxAutoNaming.AutoSize = true;
            this.checkBoxAutoNaming.Location = new System.Drawing.Point(638, 446);
            this.checkBoxAutoNaming.Name = "checkBoxAutoNaming";
            this.checkBoxAutoNaming.Size = new System.Drawing.Size(117, 19);
            this.checkBoxAutoNaming.TabIndex = 27;
            this.checkBoxAutoNaming.Text = "Auto Naming";
            this.checkBoxAutoNaming.UseVisualStyleBackColor = true;
            this.checkBoxAutoNaming.CheckedChanged += new System.EventHandler(this.checkBoxAutoNaming_CheckedChanged);
            // 
            // FormCP
            // 
            this.ClientSize = new System.Drawing.Size(800, 530);
            this.Controls.Add(this.checkBoxAutoNaming);
            this.Controls.Add(this.txt_fileName);
            this.Controls.Add(this.lbl_fileName);
            this.Controls.Add(this.gbox_priority);
            this.Controls.Add(this.txt_cl);
            this.Controls.Add(this.lbl_cl);
            this.Controls.Add(this.txt_si);
            this.Controls.Add(this.lbl_si);
            this.Controls.Add(this.cbo_pn);
            this.Controls.Add(this.lbl_pn);
            this.Controls.Add(this.txt_ta);
            this.Controls.Add(this.lbl_ta);
            this.Controls.Add(this.txt_tc);
            this.Controls.Add(this.lbl_tc);
            this.Controls.Add(this.txt_lt);
            this.Controls.Add(this.lbl_lt);
            this.Controls.Add(this.txt_el);
            this.Controls.Add(this.lbl_el);
            this.Controls.Add(this.txt_ht);
            this.Controls.Add(this.lbl_ht);
            this.Controls.Add(this.txt_eh);
            this.Controls.Add(this.lbl_eh);
            this.Controls.Add(this.txt_ia);
            this.Controls.Add(this.lbl_ia);
            this.Controls.Add(this.txt_ic);
            this.Controls.Add(this.lbl_ic);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnOK);
            this.Name = "FormCP";
            this.Text = "Chronopotentiometry Parameters";
            this.gbox_priority.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }
        #endregion
        private System.Windows.Forms.Button btnOK, btnCancel;
        private System.Windows.Forms.Label lbl_ic, lbl_ia, lbl_eh, lbl_ht, lbl_el, lbl_lt, lbl_tc, lbl_ta, lbl_pn, lbl_si, lbl_cl, lbl_fileName;
        private System.Windows.Forms.TextBox txt_ic, txt_ia, txt_eh, txt_ht, txt_el, txt_lt, txt_tc, txt_ta, txt_si, txt_cl, txt_fileName;
        private System.Windows.Forms.ComboBox cbo_pn;
        private System.Windows.Forms.GroupBox gbox_priority;
        private System.Windows.Forms.RadioButton rad_potential, rad_time;
        private System.Windows.Forms.CheckBox checkBoxAutoNaming;
    }
}
