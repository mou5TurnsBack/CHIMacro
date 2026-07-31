using System;
using System.Windows.Forms;
using CHIMacro.Test;
namespace CHIMacro.TestForms
{
    public partial class FormLSV : Form
    {
        private MainForm main;
        public LSV ilsv = new LSV();
        public FormLSV(MainForm main)
        {
            this.main = main;
            InitializeComponent();
        }
        public void FillParameters()
        {
            txt_ei.Text = ilsv.ei.ToString();
            txt_ef.Text = ilsv.ef.ToString();
            txt_v.Text = ilsv.v.ToString();
            txt_si.Text = ilsv.si.ToString();
            txt_qt.Text = ilsv.qt.ToString();
            cbo_sens.Text = $"1.e-{ilsv.sens}";
            chk_autoSens.Checked = ilsv.isAutosens;
            txt_fileName.Text = ilsv.fileName;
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
            ilsv.ei = double.Parse(txt_ei.Text);
            ilsv.ef = double.Parse(txt_ef.Text);
            ilsv.v = double.Parse(txt_v.Text);
            ilsv.si = double.Parse(txt_si.Text);
            ilsv.qt = double.Parse(txt_qt.Text);
            ilsv.sens = int.Parse(cbo_sens.Text.Split('-')[1]);
            ilsv.isAutosens = chk_autoSens.Checked;
            ilsv.fileName = txt_fileName.Text;
            main.pointer.ChangeTo(ilsv);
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
                ilsv.ei = double.Parse(txt_ei.Text);
                ilsv.ef = double.Parse(txt_ef.Text);
                ilsv.v = double.Parse(txt_v.Text);
                txt_fileName.AppendText(MainForm.AutoFixFileName(ilsv.ToString()));
                txt_fileName.ReadOnly = true;
            }
            else
                txt_fileName.ReadOnly = false;
        }

    }
}
