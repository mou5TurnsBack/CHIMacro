using System;
using System.Windows.Forms;
using CHIMacro.Test;
namespace CHIMacro.TestForms
{
    public partial class FormOCPT : Form
    {
        private MainForm main;
        public OCPT iocpt = new OCPT();
        public FormOCPT(MainForm main)
        {
            this.main = main;
            InitializeComponent();
        }
        public void FillParameters()
        {
            txt_st.Text = iocpt.st.ToString();
            txt_si.Text = "0";
            txt_eh.Text = iocpt.eh.ToString();
            txt_el.Text = iocpt.el.ToString();
            txt_fileName.Text = iocpt.fileName;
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
            iocpt.st = double.Parse(txt_st.Text);
            iocpt.eh = double.Parse(txt_eh.Text);
            iocpt.el = double.Parse(txt_el.Text);
            iocpt.fileName = txt_fileName.Text;
            main.pointer.ChangeTo(iocpt);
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
                iocpt.st = double.Parse(txt_st.Text);
                txt_fileName.AppendText(MainForm.AutoFixFileName(iocpt.ToString()));
                txt_fileName.ReadOnly = true;
            }
            else
                txt_fileName.ReadOnly = false;
        }

    }
}
