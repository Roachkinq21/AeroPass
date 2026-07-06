using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Serialization;

namespace WinFormDemo
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBox1.SelectedItem == null)
                return;

            String selectedItem = listBox1.SelectedItem.ToString();
            int separatorIndex = selectedItem.LastIndexOf(" = ", StringComparison.Ordinal);
            if (separatorIndex < 0)
                return;

            String password = selectedItem.Substring(separatorIndex + 3);
            Clipboard.SetText(password);
            statusLabel.Text = "Password copied to clipboard.";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (String.IsNullOrWhiteSpace(textBox1.Text))
            {
                statusLabel.ForeColor = Color.FromArgb(255, 184, 108);
                statusLabel.Text = "Add a label before generating.";
                textBox1.Focus();
                return;
            }

            String password = passwordGenerator((int)numericUpDown1.Value, checkBox1.Checked, true, checkBox2.Checked, checkBox3.Checked);
            String label = textBox1.Text.Trim();
            listBox1.Items.Add(label + " = " + password);
            statusLabel.ForeColor = Color.FromArgb(119, 214, 170);
            statusLabel.Text = "Password generated successfully.";
            textBox1.Clear();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        public string passwordGenerator(int length, bool includeUppercase, bool includeLowercase, bool includeNumbers, bool includeSpecialChars)
        {
            const string uppercaseChars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            const string lowercaseChars = "abcdefghijklmnopqrstuvwxyz";
            const string numberChars = "0123456789";
            const string specialChars = "!@#$%^&*()_+-=[]{}|;:,.<>?";

            StringBuilder characterSet = new StringBuilder();
            if (includeUppercase)
                characterSet.Append(uppercaseChars);
            if (includeLowercase)
                characterSet.Append(lowercaseChars);
            if (includeNumbers)
                characterSet.Append(numberChars);
            if (includeSpecialChars)
                characterSet.Append(specialChars);
            if (characterSet.Length == 0)
                throw new ArgumentException("At least one character type must be selected.");

            Random random = new Random();
            StringBuilder password = new StringBuilder(length);

            for (int i = 0; i < length; i++)
            {
                int index = random.Next(characterSet.Length);
                password.Append(characterSet[index]);
            }
            return password.ToString();
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            bool includeUppercase = checkBox1.Checked;
        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            bool includeNumbers= checkBox2.Checked;
        }

        private void checkBox3_CheckedChanged(object sender, EventArgs e)
        {
            bool includeSpecialCharacters = checkBox3.Checked;
        }
    }
}
