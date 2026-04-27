using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using DevExpress.XtraBars.Ribbon;

namespace DXApplication1
{
    public partial class MyCustomMsgBox : DevExpress.XtraEditors.XtraForm
    {
        public MyCustomMsgBox()
        {
            InitializeComponent();            
            DevExpress.Skins.SkinManager.EnableFormSkins();
            
        }
        static MyCustomMsgBox MsgBox;
        static DialogResult result = DialogResult.No;
        public static DialogResult Show(string text, string Capiton, string btnYes, string btnNo)
        {
            result = DialogResult.No;
            MsgBox = new MyCustomMsgBox();
            MsgBox.Text = Capiton;
            MsgBox.label1.Text = text;
            MsgBox.label1.ForeColor = Color.Black;
            MsgBox.simpleButton1.Text = btnYes;
            MsgBox.simpleButton2.Text = btnNo;          
            MsgBox.ShowDialog();
            
            return result;
        }

        private void simpleButton1_Click(object sender, EventArgs e)
        {
            result = DialogResult.Yes;
            MsgBox.Close();
        }

        private void simpleButton2_Click(object sender, EventArgs e)
        {
            result = DialogResult.No;
            MsgBox.Close();
        }

        private void MyCustomMsgBox_Shown(object sender, EventArgs e)
        {
            MsgBox.simpleButton1.Focus();
        }             
    }
}
