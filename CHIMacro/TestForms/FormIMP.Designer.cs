namespace CHIMacro.TestForms
{
    partial class FormIMP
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
            this.lbl_fh = new System.Windows.Forms.Label();
            this.txt_fh = new System.Windows.Forms.TextBox();
            this.lbl_fl = new System.Windows.Forms.Label();
            this.txt_fl = new System.Windows.Forms.TextBox();
            this.lbl_amp = new System.Windows.Forms.Label();
            this.txt_amp = new System.Windows.Forms.TextBox();
            this.lbl_qt = new System.Windows.Forms.Label();
            this.txt_qt = new System.Windows.Forms.TextBox();
            this.gbox_sens = new System.Windows.Forms.GroupBox();
            this.chk_impAutoSens = new System.Windows.Forms.CheckBox();
            this.btnManual = new System.Windows.Forms.Button();
            this.lbl_sens = new System.Windows.Forms.Label();
            this.cbo_sens = new System.Windows.Forms.ComboBox();
            this.lbl_fileName = new System.Windows.Forms.Label();
            this.txt_fileName = new System.Windows.Forms.TextBox();
            this.gbox_sens.SuspendLayout();
            this.SuspendLayout();
            // btnOK
            this.btnOK.Location = new System.Drawing.Point(640, 26);
            this.btnOK.Size = new System.Drawing.Size(116, 35);
            this.btnOK.Text = "OK";
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // btnCancel
            this.btnCancel.Location = new System.Drawing.Point(640, 86);
            this.btnCancel.Size = new System.Drawing.Size(116, 35);
            this.btnCancel.Text = "Cancel";
            // lbl_ei
            this.lbl_ei.AutoSize = true;
            this.lbl_ei.Location = new System.Drawing.Point(28, 33);
            this.lbl_ei.Text = "Init E (V)";
            // txt_ei
            this.txt_ei.Location = new System.Drawing.Point(180, 30);
            this.txt_ei.Size = new System.Drawing.Size(220, 23);
            // lbl_fh
            this.lbl_fh.AutoSize = true;
            this.lbl_fh.Location = new System.Drawing.Point(28, 66);
            this.lbl_fh.Text = "High Frequency (Hz)";
            // txt_fh
            this.txt_fh.Location = new System.Drawing.Point(180, 63);
            this.txt_fh.Size = new System.Drawing.Size(220, 23);
            // lbl_fl
            this.lbl_fl.AutoSize = true;
            this.lbl_fl.Location = new System.Drawing.Point(28, 99);
            this.lbl_fl.Text = "Low Frequency (Hz)";
            // txt_fl
            this.txt_fl.Location = new System.Drawing.Point(180, 96);
            this.txt_fl.Size = new System.Drawing.Size(220, 23);
            // lbl_amp
            this.lbl_amp.AutoSize = true;
            this.lbl_amp.Location = new System.Drawing.Point(28, 132);
            this.lbl_amp.Text = "Amplitude (V)";
            // txt_amp
            this.txt_amp.Location = new System.Drawing.Point(180, 129);
            this.txt_amp.Size = new System.Drawing.Size(220, 23);
            // lbl_qt
            this.lbl_qt.AutoSize = true;
            this.lbl_qt.Location = new System.Drawing.Point(28, 165);
            this.lbl_qt.Text = "Quiet Time (sec)";
            // txt_qt
            this.txt_qt.Location = new System.Drawing.Point(180, 162);
            this.txt_qt.Size = new System.Drawing.Size(220, 23);
            // gbox_sens
            this.gbox_sens.Controls.Add(this.chk_impAutoSens);
            this.gbox_sens.Controls.Add(this.btnManual);
            this.gbox_sens.Location = new System.Drawing.Point(30, 200);
            this.gbox_sens.Size = new System.Drawing.Size(370, 70);
            this.gbox_sens.Text = "Sensitivity Scale Setting";
            // chk_impAutoSens
            this.chk_impAutoSens.Location = new System.Drawing.Point(20, 30);
            this.chk_impAutoSens.Text = "Automatic";
            // btnManual
            this.btnManual.Location = new System.Drawing.Point(200, 26);
            this.btnManual.Size = new System.Drawing.Size(100, 30);
            this.btnManual.Text = "Manual";
            // lbl_sens
            this.lbl_sens.AutoSize = true;
            this.lbl_sens.Location = new System.Drawing.Point(28, 280);
            this.lbl_sens.Text = "Sensitivity (A/V)";
            // cbo_sens
            this.cbo_sens.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbo_sens.Items.AddRange(new object[] { "1.e-12", "1.e-11", "1.e-10", "1.e-9", "1.e-8", "1.e-7", "1.e-6", "1.e-5", "1.e-4", "1.e-3", "1.e-2", "1.e-1" });
            this.cbo_sens.Location = new System.Drawing.Point(180, 277);
            this.cbo_sens.Size = new System.Drawing.Size(220, 23);
            // lbl_fileName
            this.lbl_fileName.AutoSize = true;
            this.lbl_fileName.Location = new System.Drawing.Point(28, 320);
            this.lbl_fileName.Text = "File Name";
            // txt_fileName
            this.txt_fileName.Location = new System.Drawing.Point(180, 317);
            this.txt_fileName.Size = new System.Drawing.Size(575, 23);
            // FormIMP
            this.ClientSize = new System.Drawing.Size(800, 370);
            this.Controls.Add(this.txt_fileName);
            this.Controls.Add(this.lbl_fileName);
            this.Controls.Add(this.cbo_sens);
            this.Controls.Add(this.lbl_sens);
            this.Controls.Add(this.gbox_sens);
            this.Controls.Add(this.txt_qt);
            this.Controls.Add(this.lbl_qt);
            this.Controls.Add(this.txt_amp);
            this.Controls.Add(this.lbl_amp);
            this.Controls.Add(this.txt_fl);
            this.Controls.Add(this.lbl_fl);
            this.Controls.Add(this.txt_fh);
            this.Controls.Add(this.lbl_fh);
            this.Controls.Add(this.txt_ei);
            this.Controls.Add(this.lbl_ei);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnOK);
            this.Text = "A.C. Impedance Parameters";
            this.gbox_sens.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
        #endregion
        private System.Windows.Forms.Button btnOK, btnCancel, btnManual;
        private System.Windows.Forms.Label lbl_ei, lbl_fh, lbl_fl, lbl_amp, lbl_qt, lbl_sens, lbl_fileName;
        private System.Windows.Forms.TextBox txt_ei, txt_fh, txt_fl, txt_amp, txt_qt, txt_fileName;
        private System.Windows.Forms.ComboBox cbo_sens;
        private System.Windows.Forms.GroupBox gbox_sens;
        private System.Windows.Forms.CheckBox chk_impAutoSens;
    }
}
