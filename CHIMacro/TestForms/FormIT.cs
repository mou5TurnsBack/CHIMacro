using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using CHIMacro.Test;

namespace CHIMacro.TestForms
{
    public partial class FormIT : Form
    {
        public FormIT()
        {
            InitializeComponent();
        }

        // 加载Status数据到界面控件
        public void LoadFromStatus(Status status)
        {
            txt_ei.Text = status.ei.ToString();
            txt_si.Text = status.si.ToString();
            txt_st.Text = status.st.ToString();
            txt_qt.Text = status.qt.ToString();
            cbo_sens.Text = $"1.e-{status.sens}";
            txt_fileName.Text = status.fileName;
        }

        // 界面数据回写至Status
        public void SaveToStatus(Status status)
        {
            status.tech = "i-t";
            status.ei = double.Parse(txt_ei.Text);
            status.si = double.Parse(txt_si.Text);
            status.st = double.Parse(txt_st.Text);
            status.qt = double.Parse(txt_qt.Text);
            status.sens = int.Parse(cbo_sens.Text.Split('-')[1]);
            status.fileName = txt_fileName.Text;
        }

        // OK按钮点击
        private void btnOK_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        // Cancel按钮自动绑定关闭，无需额外代码
    }
}
