using System;
using System.Windows.Forms;
using CHIMacro.Test;

namespace CHIMacro.TestForms
{
    public partial class FormCP : Form
    {
        private MainForm main;
        public CP icp = new CP();
        public FormCP(MainForm main)
        {
            this.main = main;
            InitializeComponent();
        }

        public void FillParameters()
        {
            txt_ic.Text = icp.ic.ToString();
            txt_ia.Text = icp.ia.ToString();
            txt_eh.Text = icp.eh.ToString();
            txt_el.Text = icp.el.ToString();
            txt_tc.Text = icp.tc.ToString();
            txt_ta.Text = icp.ta.ToString();
            cbo_pn.Text = icp.pn == AbstractTest.PN.p ? "Cathodic" : "Anodic";
            txt_si.Text = icp.si.ToString();
            txt_cl.Text = icp.cl.ToString();
            rad_potential.Checked = icp.priority == AbstractTest.Priority.potential;
            rad_time.Checked = icp.priority == AbstractTest.Priority.time;
            txt_fileName.Text = icp.fileName;

            txt_ht.Text = "0";
            txt_lt.Text = "0";
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            // check file name
            switch (MainForm.CheckFileNameValidity(txt_fileName.Text))
            {
                case MainForm.FileNameValidity.Valid :
                    txt_fileName.Text = txt_fileName.Text.Trim();
                    break;
                case MainForm.FileNameValidity.Invalid_CHI :
                    if (MessageBox.Show("File name should not contain '.'. Click 'Yes' for auto fix.", "File name syntax error", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                        txt_fileName.Text = MainForm.AutoFixFileName(txt_fileName.Text);
                    return;
                case MainForm.FileNameValidity.Invalid_System :
                    MessageBox.Show("File name is not valid.", "File name syntax error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
            }
            // change internal state
            icp.ic = double.Parse(txt_ic.Text);
            icp.ia = double.Parse(txt_ia.Text);
            icp.eh = double.Parse(txt_eh.Text);
            icp.el = double.Parse(txt_el.Text);
            icp.tc = double.Parse(txt_tc.Text);
            icp.ta = double.Parse(txt_ta.Text);
            icp.pn = cbo_pn.Text == "Cathodic" ? AbstractTest.PN.p : AbstractTest.PN.n;
            icp.si = double.Parse(txt_si.Text);
            icp.cl = int.Parse(txt_cl.Text);
            icp.priority = rad_potential.Checked ? AbstractTest.Priority.potential : AbstractTest.Priority.time;
            icp.fileName = txt_fileName.Text;
            // change pointer
            main.pointer.ChangeTo(icp);
            main.CheckDuplicateFileName();
            main.RefreshAll();
            DialogResult = DialogResult.OK;
            Close();
        }

        private void checkBoxAutoNaming_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxAutoNaming.Checked)
            {
                txt_fileName.Clear();

                icp.ic = double.Parse(txt_ic.Text);
                icp.ia = double.Parse(txt_ia.Text);
                icp.pn = cbo_pn.Text == "Cathodic" ? AbstractTest.PN.p : AbstractTest.PN.n;

                txt_fileName.AppendText(MainForm.AutoFixFileName(icp.ToString()));
                txt_fileName.ReadOnly = true;
            }
            else
                txt_fileName.ReadOnly = false;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
