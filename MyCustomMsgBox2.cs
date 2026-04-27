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
    public partial class MyCustomMsgBox2 : DevExpress.XtraEditors.XtraForm
    {
        public MyCustomMsgBox2()
        {
            InitializeComponent();           
            DevExpress.Skins.SkinManager.EnableFormSkins();
        }
        static MyCustomMsgBox2 MsgBox;
        static DialogResult result = DialogResult.No;
        public static DialogResult Show(string text, string Capiton, string btnOk)
        {
            MsgBox = new MyCustomMsgBox2();
            MsgBox.Text = Capiton;
            MsgBox.label1.Text = text;
            MsgBox.label1.ForeColor = Color.Black;
            MsgBox.simpleButton1.Text = btnOk;            
            MsgBox.ShowDialog();
            return result;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            result = DialogResult.OK;
            MsgBox.Close();
        }       
    }
}
