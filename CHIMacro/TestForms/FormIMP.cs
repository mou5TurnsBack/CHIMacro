using System;
using System.Windows.Forms;
using CHIMacro.Test;
namespace CHIMacro.TestForms
{
    public partial class FormIMP : Form
    {
        private MainForm main;
        public IMP iimp = new IMP();
        public FormIMP(MainForm main)
        {
            this.main = main;
            InitializeComponent();
        }
        public void FillParameters()
        {
            txt_ei.Text = iimp.ei.ToString();
            txt_fh.Text = iimp.fh.ToString();
            txt_fl.Text = iimp.fl.ToString();
            txt_amp.Text = iimp.amp.ToString();
            txt_qt.Text = iimp.qt.ToString();
            chk_impAutoSens.Checked = iimp.isImpAutosens;
            cbo_sens.Text = $"1.e-{iimp.sens}";
            txt_fileName.Text = iimp.fileName;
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
            iimp.ei = double.Parse(txt_ei.Text);
            iimp.fh = double.Parse(txt_fh.Text);
            iimp.fl = double.Parse(txt_fl.Text);
            iimp.amp = double.Parse(txt_amp.Text);
            iimp.qt = double.Parse(txt_qt.Text);
            iimp.sens = int.Parse(cbo_sens.Text.Split('-')[1]);
            iimp.isImpAutosens = chk_impAutoSens.Checked;
            iimp.fileName = txt_fileName.Text;
            main.pointer.ChangeTo(iimp);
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
                iimp.ei = double.Parse(txt_ei.Text);
                txt_fileName.AppendText(MainForm.AutoFixFileName(iimp.ToString()));
                txt_fileName.ReadOnly = true;
            }
            else
                txt_fileName.ReadOnly = false;
        }

    }
}
