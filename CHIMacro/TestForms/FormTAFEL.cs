using System;
using System.Windows.Forms;
using CHIMacro.Test;
namespace CHIMacro.TestForms
{
    public partial class FormTAFEL : Form
    {
        private MainForm main;
        public TAFEL itafel = new TAFEL();
        public FormTAFEL(MainForm main)
        {
            this.main = main;
            InitializeComponent();
        }
        public void FillParameters()
        {
            txt_ei.Text = itafel.ei.ToString();
            txt_ef.Text = itafel.ef.ToString();
            txt_cl.Text = itafel.cl.ToString();
            txt_ht.Text = itafel.ht.ToString();
            txt_v.Text = itafel.v.ToString();
            txt_qt.Text = itafel.qt.ToString();
            cbo_sens.Text = $"1.e-{itafel.sens}";
            chk_autoSens.Checked = itafel.isAutosens;
            txt_fileName.Text = itafel.fileName;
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
            itafel.ei = double.Parse(txt_ei.Text);
            itafel.ef = double.Parse(txt_ef.Text);
            itafel.cl = int.Parse(txt_cl.Text);
            itafel.ht = double.Parse(txt_ht.Text);
            itafel.v = double.Parse(txt_v.Text);
            itafel.qt = double.Parse(txt_qt.Text);
            itafel.sens = int.Parse(cbo_sens.Text.Split('-')[1]);
            itafel.isAutosens = chk_autoSens.Checked;
            itafel.fileName = txt_fileName.Text;
            main.pointer.ChangeTo(itafel);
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
                itafel.ei = double.Parse(txt_ei.Text);
                itafel.ef = double.Parse(txt_ef.Text);
                itafel.v = double.Parse(txt_v.Text);
                txt_fileName.AppendText(MainForm.AutoFixFileName(itafel.ToString()));
                txt_fileName.ReadOnly = true;
            }
            else
                txt_fileName.ReadOnly = false;
        }

    }
}
