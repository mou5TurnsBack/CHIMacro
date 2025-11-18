using System;
using System.Windows.Forms;
using CHIMacro.Test;

namespace CHIMacro.TestForms
{
    public partial class FormLSV : Form
    {
        public FormLSV()
        {
            InitializeComponent();
        }

        // 从Status加载参数到界面控件
        public void LoadFromStatus(Status status)
        {
            txt_ei.Text = status.ei.ToString();
            txt_ef.Text = status.ef.ToString();
            txt_v.Text = status.v.ToString();
            txt_si.Text = status.si.ToString();
            txt_qt.Text = status.qt.ToString();
            cbo_sens.Text = $"1.e-{status.sens}";
            chk_autoSens.Checked = status.isAutosens;
            txt_fileName.Text = status.fileName;
        }

        // 界面参数回写入Status
        public void SaveToStatus(Status status)
        {
            status.tech = "lsv";
            status.ei = double.Parse(txt_ei.Text);
            status.ef = double.Parse(txt_ef.Text);
            status.v = double.Parse(txt_v.Text);
            status.si = double.Parse(txt_si.Text);
            status.qt = double.Parse(txt_qt.Text);
            status.sens = int.Parse(cbo_sens.Text.Split('-')[1]);
            status.isAutosens = chk_autoSens.Checked;
            status.fileName = txt_fileName.Text;
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
