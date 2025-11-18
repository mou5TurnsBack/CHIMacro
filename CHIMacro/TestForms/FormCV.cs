using System;
using System.Windows.Forms;
using CHIMacro.Test;

namespace CHIMacro.TestForms
{
    public partial class FormCV : Form
    {
        public FormCV()
        {
            InitializeComponent();
        }

        public void LoadFromStatus(Status status)
        {
            txt_ei.Text = status.ei.ToString();
            txt_eh.Text = status.eh.ToString();
            txt_el.Text = status.el.ToString();
            txt_ef.Text = status.ef.ToString();
            cbo_pn.Text = status.pn == AbstractTest.PN.p ? "Positive" : "Negative";
            txt_v.Text = status.v.ToString();
            txt_cl.Text = status.cl.ToString();
            txt_si.Text = status.si.ToString();
            txt_qt.Text = status.qt.ToString();
            cbo_sens.Text = $"1.e-{status.sens}";
            chk_autoSens.Checked = status.isAutosens;
            txt_fileName.Text = status.fileName;
        }

        public void SaveToStatus(Status status)
        {
            status.tech = "cv";
            status.ei = double.Parse(txt_ei.Text);
            status.eh = double.Parse(txt_eh.Text);
            status.el = double.Parse(txt_el.Text);
            status.ef = double.Parse(txt_ef.Text);
            status.pn = cbo_pn.Text == "Positive" ? AbstractTest.PN.p : AbstractTest.PN.n;
            status.v = double.Parse(txt_v.Text);
            status.cl = int.Parse(txt_cl.Text);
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
