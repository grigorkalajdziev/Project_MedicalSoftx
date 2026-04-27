using System;
using System.Drawing;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;

namespace DXApplication1
{
    public partial class MyCustomMsgBox4 : XtraForm
    {
        public string SelectedValue = null; // The selected payment method

        public MyCustomMsgBox4()
        {
            InitializeComponent();
            DevExpress.Skins.SkinManager.EnableFormSkins();

            // Initially hide the radio group for standard Yes/No dialogs
            radioGroup1.Visible = false;
        }

        static MyCustomMsgBox4 MsgBox;
        static DialogResult result = DialogResult.No;

        // Standard Yes/No dialog
        public static DialogResult Show(string text, string Capiton, string btnYes, string btnNo)
        {
            result = DialogResult.No;
            MsgBox = new MyCustomMsgBox4();
            MsgBox.Text = Capiton;
            MsgBox.label1.Text = text;
            MsgBox.label1.ForeColor = Color.Black;
            MsgBox.simpleButton1.Text = btnYes;
            MsgBox.simpleButton2.Text = btnNo;

            // Show Yes/No buttons
            MsgBox.simpleButton1.Visible = true;
            MsgBox.simpleButton2.Visible = true;

            // Hide the radio group
            MsgBox.radioGroup1.Visible = false;

            MsgBox.ShowDialog();
            return result;
        }

        // Dialog with RadioGroup for selecting an option
        public static string ShowWithOptions(string text, string Capiton, string[] options, string defaultOption = null)
        {
            MsgBox = new MyCustomMsgBox4();
            MsgBox.Text = Capiton;
            MsgBox.label1.Text = text;
            MsgBox.label1.ForeColor = Color.Black;

            // Hide Yes/No buttons
            MsgBox.simpleButton1.Visible = false;
            MsgBox.simpleButton2.Visible = false;

            // Show the existing radio group
            MsgBox.radioGroup1.Visible = true;
            MsgBox.radioGroup1.Properties.Items.Clear();

            // Add the options
            foreach (var opt in options)
            {
                MsgBox.radioGroup1.Properties.Items.Add(new RadioGroupItem(opt, opt));
            }

            // Set default selection
            if (!string.IsNullOrEmpty(defaultOption) && Array.Exists(options, x => x == defaultOption))
            {
                MsgBox.radioGroup1.EditValue = defaultOption;
            }
            else
            {
                MsgBox.radioGroup1.EditValue = options[0];
            }

            // Add OK button dynamically
            SimpleButton btnOK = new SimpleButton
            {
                Text = "OK",
                Dock = DockStyle.Bottom,
                Height = 35
            };
            btnOK.Click += (s, e) =>
            {
                MsgBox.SelectedValue = MsgBox.radioGroup1.EditValue.ToString();
                MsgBox.Close();
            };

            MsgBox.Controls.Add(btnOK);

            MsgBox.ShowDialog();

            return MsgBox.SelectedValue;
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
            if (simpleButton1.Visible) simpleButton1.Focus();
        }
    }
}
