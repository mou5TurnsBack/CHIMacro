namespace CHIMacro.TestForms
{
    partial class FormIT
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
            this.lbl_si = new System.Windows.Forms.Label();
            this.txt_si = new System.Windows.Forms.TextBox();
            this.lbl_st = new System.Windows.Forms.Label();
            this.txt_st = new System.Windows.Forms.TextBox();
            this.lbl_qt = new System.Windows.Forms.Label();
            this.txt_qt = new System.Windows.Forms.TextBox();
            this.lbl_sens = new System.Windows.Forms.Label();
            this.cbo_sens = new System.Windows.Forms.ComboBox();
            this.lbl_fileName = new System.Windows.Forms.Label();
            this.txt_fileName = new System.Windows.Forms.TextBox();
            this.checkBoxAutoNaming = new System.Windows.Forms.CheckBox();
            this.SuspendLayout();
            // 
            // btnOK
            // 
            this.btnOK.Location = new System.Drawing.Point(639, 26);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(116, 35);
            this.btnOK.TabIndex = 0;
            this.btnOK.Text = "OK";
            this.btnOK.UseVisualStyleBackColor = true;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(639, 86);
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
            this.lbl_ei.Location = new System.Drawing.Point(28, 36);
            this.lbl_ei.Name = "lbl_ei";
            this.lbl_ei.Size = new System.Drawing.Size(87, 15);
            this.lbl_ei.TabIndex = 2;
            this.lbl_ei.Text = "Init E (V)";
            // 
            // txt_ei
            // 
            this.txt_ei.Location = new System.Drawing.Point(180, 33);
            this.txt_ei.Name = "txt_ei";
            this.txt_ei.Size = new System.Drawing.Size(220, 25);
            this.txt_ei.TabIndex = 3;
            // 
            // lbl_si
            // 
            this.lbl_si.AutoSize = true;
            this.lbl_si.Location = new System.Drawing.Point(28, 70);
            this.lbl_si.Name = "lbl_si";
            this.lbl_si.Size = new System.Drawing.Size(175, 15);
            this.lbl_si.TabIndex = 4;
            this.lbl_si.Text = "Sample Interval (sec)";
            // 
            // txt_si
            // 
            this.txt_si.Location = new System.Drawing.Point(180, 67);
            this.txt_si.Name = "txt_si";
            this.txt_si.Size = new System.Drawing.Size(220, 25);
            this.txt_si.TabIndex = 5;
            // 
            // lbl_st
            // 
            this.lbl_st.AutoSize = true;
            this.lbl_st.Location = new System.Drawing.Point(28, 104);
            this.lbl_st.Name = "lbl_st";
            this.lbl_st.Size = new System.Drawing.Size(119, 15);
            this.lbl_st.TabIndex = 6;
            this.lbl_st.Text = "Run Time (sec)";
            // 
            // txt_st
            // 
            this.txt_st.Location = new System.Drawing.Point(180, 101);
            this.txt_st.Name = "txt_st";
            this.txt_st.Size = new System.Drawing.Size(220, 25);
            this.txt_st.TabIndex = 7;
            // 
            // lbl_qt
            // 
            this.lbl_qt.AutoSize = true;
            this.lbl_qt.Location = new System.Drawing.Point(28, 138);
            this.lbl_qt.Name = "lbl_qt";
            this.lbl_qt.Size = new System.Drawing.Size(135, 15);
            this.lbl_qt.TabIndex = 8;
            this.lbl_qt.Text = "Quiet Time (sec)";
            // 
            // txt_qt
            // 
            this.txt_qt.Location = new System.Drawing.Point(180, 135);
            this.txt_qt.Name = "txt_qt";
            this.txt_qt.Size = new System.Drawing.Size(220, 25);
            this.txt_qt.TabIndex = 9;
            // 
            // lbl_sens
            // 
            this.lbl_sens.AutoSize = true;
            this.lbl_sens.Location = new System.Drawing.Point(28, 172);
            this.lbl_sens.Name = "lbl_sens";
            this.lbl_sens.Size = new System.Drawing.Size(143, 15);
            this.lbl_sens.TabIndex = 10;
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
            this.cbo_sens.Location = new System.Drawing.Point(180, 169);
            this.cbo_sens.Name = "cbo_sens";
            this.cbo_sens.Size = new System.Drawing.Size(220, 23);
            this.cbo_sens.TabIndex = 11;
            // 
            // lbl_fileName
            // 
            this.lbl_fileName.AutoSize = true;
            this.lbl_fileName.Location = new System.Drawing.Point(28, 217);
            this.lbl_fileName.Name = "lbl_fileName";
            this.lbl_fileName.Size = new System.Drawing.Size(79, 15);
            this.lbl_fileName.TabIndex = 12;
            this.lbl_fileName.Text = "File Name";
            // 
            // txt_fileName
            // 
            this.txt_fileName.Location = new System.Drawing.Point(180, 214);
            this.txt_fileName.Name = "txt_fileName";
            this.txt_fileName.Size = new System.Drawing.Size(575, 25);
            this.txt_fileName.TabIndex = 13;
            // 
            // checkBoxAutoNaming
            // 
            this.checkBoxAutoNaming.AutoSize = true;
            this.checkBoxAutoNaming.Location = new System.Drawing.Point(638, 173);
            this.checkBoxAutoNaming.Name = "checkBoxAutoNaming";
            this.checkBoxAutoNaming.Size = new System.Drawing.Size(117, 19);
            this.checkBoxAutoNaming.TabIndex = 14;
            this.checkBoxAutoNaming.Text = "Auto Naming";
            this.checkBoxAutoNaming.UseVisualStyleBackColor = true;
            this.checkBoxAutoNaming.CheckedChanged += new System.EventHandler(this.checkBoxAutoNaming_CheckedChanged);
            // 
            // FormIT
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 278);
            this.Controls.Add(this.checkBoxAutoNaming);
            this.Controls.Add(this.txt_fileName);
            this.Controls.Add(this.lbl_fileName);
            this.Controls.Add(this.cbo_sens);
            this.Controls.Add(this.lbl_sens);
            this.Controls.Add(this.txt_qt);
            this.Controls.Add(this.lbl_qt);
            this.Controls.Add(this.txt_st);
            this.Controls.Add(this.lbl_st);
            this.Controls.Add(this.txt_si);
            this.Controls.Add(this.lbl_si);
            this.Controls.Add(this.txt_ei);
            this.Controls.Add(this.lbl_ei);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnOK);
            this.Name = "FormIT";
            this.Text = "i-t Curve Parameters";
            this.ResumeLayout(false);
            this.PerformLayout();

        }
        #endregion

        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Label lbl_ei;
        private System.Windows.Forms.TextBox txt_ei;
        private System.Windows.Forms.Label lbl_si;
        private System.Windows.Forms.TextBox txt_si;
        private System.Windows.Forms.Label lbl_st;
        private System.Windows.Forms.TextBox txt_st;
        private System.Windows.Forms.Label lbl_qt;
        private System.Windows.Forms.TextBox txt_qt;
        private System.Windows.Forms.Label lbl_sens;
        private System.Windows.Forms.ComboBox cbo_sens;
        private System.Windows.Forms.Label lbl_fileName;
        private System.Windows.Forms.TextBox txt_fileName;
        private System.Windows.Forms.CheckBox checkBoxAutoNaming;
    }
}
