using System;
using System.Windows.Forms;
using CHIMacro.Test;

namespace CHIMacro.TestForms
{
    public partial class FormIMP : Form
    {
        public FormIMP()
        {
            InitializeComponent();
        }

        public void LoadFromStatus(Status status)
        {
            txt_ei.Text = status.ei.ToString();
            txt_fh.Text = status.fh.ToString();
            txt_fl.Text = status.fl.ToString();
            txt_amp.Text = status.amp.ToString();
            txt_qt.Text = status.qt.ToString();
            chk_impAutoSens.Checked = status.isImpAutosens;
            cbo_sens.Text = $"1.e-{status.sens}";
            txt_fileName.Text = status.fileName;
        }

        public void SaveToStatus(Status status)
        {
            status.tech = "imp";
            status.ei = double.Parse(txt_ei.Text);
            status.fh = double.Parse(txt_fh.Text);
            status.fl = double.Parse(txt_fl.Text);
            status.amp = double.Parse(txt_amp.Text);
            status.qt = double.Parse(txt_qt.Text);
            status.sens = int.Parse(cbo_sens.Text.Split('-')[1]);
            status.isImpAutosens = chk_impAutoSens.Checked;
            status.fileName = txt_fileName.Text;
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
