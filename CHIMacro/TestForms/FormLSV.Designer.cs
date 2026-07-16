namespace CHIMacro.TestForms
{
    partial class FormLSV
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
            this.btnOK = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.lbl_ei = new System.Windows.Forms.Label();
            this.txt_ei = new System.Windows.Forms.TextBox();
            this.lbl_ef = new System.Windows.Forms.Label();
            this.txt_ef = new System.Windows.Forms.TextBox();
            this.lbl_v = new System.Windows.Forms.Label();
            this.txt_v = new System.Windows.Forms.TextBox();
            this.lbl_si = new System.Windows.Forms.Label();
            this.txt_si = new System.Windows.Forms.TextBox();
            this.lbl_qt = new System.Windows.Forms.Label();
            this.txt_qt = new System.Windows.Forms.TextBox();
            this.lbl_sens = new System.Windows.Forms.Label();
            this.cbo_sens = new System.Windows.Forms.ComboBox();
            this.chk_OCPcenter = new System.Windows.Forms.CheckBox();
            this.chk_autoSens = new System.Windows.Forms.CheckBox();
            this.chk_auxSignal = new System.Windows.Forms.CheckBox();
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
            this.btnOK.TabIndex = 0;
            this.btnOK.Text = "OK";
            this.btnOK.UseVisualStyleBackColor = true;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(640, 86);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(116, 35);
            this.btnCancel.TabIndex = 1;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // lbl_ei
            // 
            this.lbl_ei.AutoSize = true;
            this.lbl_ei.Location = new System.Drawing.Point(28, 33);
            this.lbl_ei.Name = "lbl_ei";
            this.lbl_ei.Size = new System.Drawing.Size(87, 15);
            this.lbl_ei.TabIndex = 2;
            this.lbl_ei.Text = "Init E (V)";
            // 
            // txt_ei
            // 
            this.txt_ei.Location = new System.Drawing.Point(180, 30);
            this.txt_ei.Name = "txt_ei";
            this.txt_ei.Size = new System.Drawing.Size(220, 25);
            this.txt_ei.TabIndex = 3;
            // 
            // lbl_ef
            // 
            this.lbl_ef.AutoSize = true;
            this.lbl_ef.Location = new System.Drawing.Point(28, 66);
            this.lbl_ef.Name = "lbl_ef";
            this.lbl_ef.Size = new System.Drawing.Size(95, 15);
            this.lbl_ef.TabIndex = 4;
            this.lbl_ef.Text = "Final E (V)";
            // 
            // txt_ef
            // 
            this.txt_ef.Location = new System.Drawing.Point(180, 63);
            this.txt_ef.Name = "txt_ef";
            this.txt_ef.Size = new System.Drawing.Size(220, 25);
            this.txt_ef.TabIndex = 5;
            // 
            // lbl_v
            // 
            this.lbl_v.AutoSize = true;
            this.lbl_v.Location = new System.Drawing.Point(28, 99);
            this.lbl_v.Name = "lbl_v";
            this.lbl_v.Size = new System.Drawing.Size(127, 15);
            this.lbl_v.TabIndex = 6;
            this.lbl_v.Text = "Scan Rate (V/s)";
            // 
            // txt_v
            // 
            this.txt_v.Location = new System.Drawing.Point(180, 96);
            this.txt_v.Name = "txt_v";
            this.txt_v.Size = new System.Drawing.Size(220, 25);
            this.txt_v.TabIndex = 7;
            // 
            // lbl_si
            // 
            this.lbl_si.AutoSize = true;
            this.lbl_si.Location = new System.Drawing.Point(28, 132);
            this.lbl_si.Name = "lbl_si";
            this.lbl_si.Size = new System.Drawing.Size(159, 15);
            this.lbl_si.TabIndex = 8;
            this.lbl_si.Text = "Sample Interval (V)";
            // 
            // txt_si
            // 
            this.txt_si.Location = new System.Drawing.Point(180, 129);
            this.txt_si.Name = "txt_si";
            this.txt_si.Size = new System.Drawing.Size(220, 25);
            this.txt_si.TabIndex = 9;
            // 
            // lbl_qt
            // 
            this.lbl_qt.AutoSize = true;
            this.lbl_qt.Location = new System.Drawing.Point(28, 165);
            this.lbl_qt.Name = "lbl_qt";
            this.lbl_qt.Size = new System.Drawing.Size(135, 15);
            this.lbl_qt.TabIndex = 10;
            this.lbl_qt.Text = "Quiet Time (sec)";
            // 
            // txt_qt
            // 
            this.txt_qt.Location = new System.Drawing.Point(180, 162);
            this.txt_qt.Name = "txt_qt";
            this.txt_qt.Size = new System.Drawing.Size(220, 25);
            this.txt_qt.TabIndex = 11;
            // 
            // lbl_sens
            // 
            this.lbl_sens.AutoSize = true;
            this.lbl_sens.Location = new System.Drawing.Point(28, 198);
            this.lbl_sens.Name = "lbl_sens";
            this.lbl_sens.Size = new System.Drawing.Size(143, 15);
            this.lbl_sens.TabIndex = 12;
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
            this.cbo_sens.Location = new System.Drawing.Point(180, 195);
            this.cbo_sens.Name = "cbo_sens";
            this.cbo_sens.Size = new System.Drawing.Size(220, 23);
            this.cbo_sens.TabIndex = 13;
            // 
            // chk_OCPcenter
            // 
            this.chk_OCPcenter.Location = new System.Drawing.Point(30, 230);
            this.chk_OCPcenter.Name = "chk_OCPcenter";
            this.chk_OCPcenter.Size = new System.Drawing.Size(420, 22);
            this.chk_OCPcenter.TabIndex = 14;
            this.chk_OCPcenter.Text = "Open Circuit Potential as the Center Potential";
            this.chk_OCPcenter.UseVisualStyleBackColor = true;
            // 
            // chk_autoSens
            // 
            this.chk_autoSens.Location = new System.Drawing.Point(30, 258);
            this.chk_autoSens.Name = "chk_autoSens";
            this.chk_autoSens.Size = new System.Drawing.Size(360, 22);
            this.chk_autoSens.TabIndex = 15;
            this.chk_autoSens.Text = "Auto Sens if Scan Rate <= 0.01 V/s";
            this.chk_autoSens.UseVisualStyleBackColor = true;
            // 
            // chk_auxSignal
            // 
            this.chk_auxSignal.Location = new System.Drawing.Point(30, 286);
            this.chk_auxSignal.Name = "chk_auxSignal";
            this.chk_auxSignal.Size = new System.Drawing.Size(440, 22);
            this.chk_auxSignal.TabIndex = 16;
            this.chk_auxSignal.Text = "Auxiliary Signal Recording if Scan Rate <= 0.25 V/s";
            this.chk_auxSignal.UseVisualStyleBackColor = true;
            // 
            // lbl_fileName
            // 
            this.lbl_fileName.AutoSize = true;
            this.lbl_fileName.Location = new System.Drawing.Point(28, 330);
            this.lbl_fileName.Name = "lbl_fileName";
            this.lbl_fileName.Size = new System.Drawing.Size(79, 15);
            this.lbl_fileName.TabIndex = 17;
            this.lbl_fileName.Text = "File Name";
            // 
            // txt_fileName
            // 
            this.txt_fileName.Location = new System.Drawing.Point(180, 327);
            this.txt_fileName.Name = "txt_fileName";
            this.txt_fileName.Size = new System.Drawing.Size(575, 25);
            this.txt_fileName.TabIndex = 18;
            // 
            // checkBoxAutoNaming
            // 
            this.checkBoxAutoNaming.AutoSize = true;
            this.checkBoxAutoNaming.Location = new System.Drawing.Point(638, 288);
            this.checkBoxAutoNaming.Name = "checkBoxAutoNaming";
            this.checkBoxAutoNaming.Size = new System.Drawing.Size(117, 19);
            this.checkBoxAutoNaming.TabIndex = 19;
            this.checkBoxAutoNaming.Text = "Auto Naming";
            this.checkBoxAutoNaming.UseVisualStyleBackColor = true;
            this.checkBoxAutoNaming.CheckedChanged += new System.EventHandler(this.checkBoxAutoNaming_CheckedChanged);
            // 
            // FormLSV
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 380);
            this.Controls.Add(this.checkBoxAutoNaming);
            this.Controls.Add(this.txt_fileName);
            this.Controls.Add(this.lbl_fileName);
            this.Controls.Add(this.chk_auxSignal);
            this.Controls.Add(this.chk_autoSens);
            this.Controls.Add(this.chk_OCPcenter);
            this.Controls.Add(this.cbo_sens);
            this.Controls.Add(this.lbl_sens);
            this.Controls.Add(this.txt_qt);
            this.Controls.Add(this.lbl_qt);
            this.Controls.Add(this.txt_si);
            this.Controls.Add(this.lbl_si);
            this.Controls.Add(this.txt_v);
            this.Controls.Add(this.lbl_v);
            this.Controls.Add(this.txt_ef);
            this.Controls.Add(this.lbl_ef);
            this.Controls.Add(this.txt_ei);
            this.Controls.Add(this.lbl_ei);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnOK);
            this.Name = "FormLSV";
            this.Text = "Linear Sweep Voltammetry Parameters";
            this.ResumeLayout(false);
            this.PerformLayout();

        }
        #endregion

        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Label lbl_ei;
        private System.Windows.Forms.TextBox txt_ei;
        private System.Windows.Forms.Label lbl_ef;
        private System.Windows.Forms.TextBox txt_ef;
        private System.Windows.Forms.Label lbl_v;
        private System.Windows.Forms.TextBox txt_v;
        private System.Windows.Forms.Label lbl_si;
        private System.Windows.Forms.TextBox txt_si;
        private System.Windows.Forms.Label lbl_qt;
        private System.Windows.Forms.TextBox txt_qt;
        private System.Windows.Forms.Label lbl_sens;
        private System.Windows.Forms.ComboBox cbo_sens;
        private System.Windows.Forms.CheckBox chk_OCPcenter;
        private System.Windows.Forms.CheckBox chk_autoSens;
        private System.Windows.Forms.CheckBox chk_auxSignal;
        private System.Windows.Forms.Label lbl_fileName;
        private System.Windows.Forms.TextBox txt_fileName;
        private System.Windows.Forms.CheckBox checkBoxAutoNaming;
    }
}
