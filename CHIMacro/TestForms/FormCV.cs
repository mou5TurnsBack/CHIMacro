using System;
using System.Windows.Forms;
using CHIMacro.Test;
namespace CHIMacro.TestForms
{
    public partial class FormCV : Form
    {
        private MainForm main;
        public CV icv = new CV();
        public FormCV(MainForm main)
        {
            this.main = main;
            InitializeComponent();
        }
        public void FillParameters()
        {
            txt_ei.Text = icv.ei.ToString();
            txt_eh.Text = icv.eh.ToString();
            txt_el.Text = icv.el.ToString();
            txt_ef.Text = "0";
            cbo_pn.Text = icv.pn == AbstractTest.PN.p ? "Positive" : "Negative";
            txt_v.Text = icv.v.ToString();
            txt_cl.Text = icv.cl.ToString();
            txt_si.Text = icv.si.ToString();
            txt_qt.Text = icv.qt.ToString();
            cbo_sens.Text = $"1.e-{icv.sens}";
            chk_autoSens.Checked = icv.isAutosens;
            txt_fileName.Text = icv.fileName;
        }
        private void btnOK_Click(object sender, EventArgs e)
        {
            switch (MainForm.CheckFileNameValidity(txt_fileName.Text))
            {
                case MainForm.FileNameValidity.Valid:
                    txt_fileName.Text = txt_fileName.Text.Trim();
                    break;
                case MainForm.FileNameValidity.Invalid_CHI:
                    if (MessageBox.Show("File name should not contain '.'. Click 'Yes' for auto fix.", "File name syntax error", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                        txt_fileName.Text = MainForm.AutoFixFileName(txt_fileName.Text);
                    return;
                case MainForm.FileNameValidity.Invalid_System:
                    MessageBox.Show("File name is not valid.", "File name syntax error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
            }
            icv.ei = double.Parse(txt_ei.Text);
            icv.eh = double.Parse(txt_eh.Text);
            icv.el = double.Parse(txt_el.Text);
            icv.pn = cbo_pn.Text == "Positive" ? AbstractTest.PN.p : AbstractTest.PN.n;
            icv.v = double.Parse(txt_v.Text);
            icv.cl = int.Parse(txt_cl.Text);
            icv.si = double.Parse(txt_si.Text);
            icv.qt = double.Parse(txt_qt.Text);
            icv.sens = int.Parse(cbo_sens.Text.Split('-')[1]);
            icv.isAutosens = chk_autoSens.Checked;
            icv.fileName = txt_fileName.Text;
            main.pointer.ChangeTo(icv);
            main.CheckDuplicateFileName();
            main.RefreshAll();
            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void checkBoxAutoNaming_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxAutoNaming.Checked)
            {
                txt_fileName.Clear();
                icv.eh = double.Parse(txt_eh.Text);
                icv.el = double.Parse(txt_el.Text);
                icv.v = double.Parse(txt_v.Text);
                icv.pn = cbo_pn.Text == "Positive" ? AbstractTest.PN.p : AbstractTest.PN.n;
                txt_fileName.AppendText(MainForm.AutoFixFileName(icv.ToString()));
                txt_fileName.ReadOnly = true;
            }
            else
                txt_fileName.ReadOnly = false;
        }

    }
}
