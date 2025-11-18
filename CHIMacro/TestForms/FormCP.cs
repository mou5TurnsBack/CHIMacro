using System;
using System.Windows.Forms;
using CHIMacro.Test;

namespace CHIMacro.TestForms
{
    public partial class FormCP : Form
    {
        public FormCP()
        {
            InitializeComponent();
        }

        public void LoadFromStatus(Status status)
        {
            txt_ic.Text = status.ic.ToString();
            txt_ia.Text = status.ia.ToString();
            txt_eh.Text = status.eh.ToString();
            txt_ht.Text = status.ht.ToString();
            txt_el.Text = status.el.ToString();
            txt_lt.Text = status.ta.ToString();
            txt_tc.Text = status.tc.ToString();
            txt_ta.Text = status.ta.ToString();
            cbo_pn.Text = status.pn == AbstractTest.PN.p ? "Cathodic" : "Anodic";
            txt_si.Text = status.si.ToString();
            txt_cl.Text = status.cl.ToString();
            rad_potential.Checked = status.priority == AbstractTest.Priority.potential;
            rad_time.Checked = status.priority == AbstractTest.Priority.time;
            txt_fileName.Text = status.fileName;
        }

        public void SaveToStatus(Status status)
        {
            status.tech = "cp";
            status.ic = double.Parse(txt_ic.Text);
            status.ia = double.Parse(txt_ia.Text);
            status.eh = double.Parse(txt_eh.Text);
            status.ht = double.Parse(txt_ht.Text);
            status.el = double.Parse(txt_el.Text);
            status.ta = double.Parse(txt_lt.Text);
            status.tc = double.Parse(txt_tc.Text);
            status.ta = double.Parse(txt_ta.Text);
            status.pn = cbo_pn.Text == "Cathodic" ? AbstractTest.PN.p : AbstractTest.PN.n;
            status.si = double.Parse(txt_si.Text);
            status.cl = int.Parse(txt_cl.Text);
            status.priority = rad_potential.Checked ? AbstractTest.Priority.potential : AbstractTest.Priority.time;
            status.fileName = txt_fileName.Text;
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
