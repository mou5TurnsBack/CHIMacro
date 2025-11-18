using System;
using System.Windows.Forms;
using CHIMacro.Test;

namespace CHIMacro.TestForms
{
    public partial class FormOCPT : Form
    {
        public FormOCPT()
        {
            InitializeComponent();
        }

        public void LoadFromStatus(Status status)
        {
            txt_st.Text = status.st.ToString();
            txt_si.Text = status.si.ToString();
            txt_eh.Text = status.eh.ToString();
            txt_el.Text = status.el.ToString();
            txt_fileName.Text = status.fileName;
        }

        public void SaveToStatus(Status status)
        {
            status.tech = "ocpt";
            status.st = double.Parse(txt_st.Text);
            status.si = double.Parse(txt_si.Text);
            status.eh = double.Parse(txt_eh.Text);
            status.el = double.Parse(txt_el.Text);
            status.fileName = txt_fileName.Text;
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
