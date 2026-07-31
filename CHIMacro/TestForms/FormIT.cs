using System;
using System.Windows.Forms;
using CHIMacro.Test;
namespace CHIMacro.TestForms
{
    public partial class FormIT : Form
    {
        private MainForm main;
        public IT iit = new IT();
        public FormIT(MainForm main)
        {
            this.main = main;
            InitializeComponent();
        }
        public void FillParameters()
        {
            txt_ei.Text = iit.ei.ToString();
            txt_si.Text = iit.si.ToString();
            txt_st.Text = iit.st.ToString();
            txt_qt.Text = iit.qt.ToString();
            cbo_sens.Text = $"1.e-{iit.sens}";
            txt_fileName.Text = iit.fileName;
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
            iit.ei = double.Parse(txt_ei.Text);
            iit.si = double.Parse(txt_si.Text);
            iit.st = double.Parse(txt_st.Text);
            iit.qt = double.Parse(txt_qt.Text);
            iit.sens = int.Parse(cbo_sens.Text.Split('-')[1]);
            iit.fileName = txt_fileName.Text;
            main.pointer.ChangeTo(iit);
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
                iit.ei = double.Parse(txt_ei.Text);
                txt_fileName.AppendText(MainForm.AutoFixFileName(iit.ToString()));
                txt_fileName.ReadOnly = true;
            }
            else
                txt_fileName.ReadOnly = false;
        }

    }
}
