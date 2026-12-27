using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;


namespace WinFormDemo
{
    public partial class Form1 : Form
    {
        private const string PasswordFileName = "password.txt";

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            if (!File.Exists(PasswordFileName))
                return;

            foreach (string line in File.ReadLines(PasswordFileName))
            {
                if (!String.IsNullOrWhiteSpace(line))
                    listBox1.Items.Add(line);
            }
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBox1.SelectedItem == null)
                return;

            var selectedItem = listBox1.SelectedItem.ToString();
            var separatorIndex = selectedItem.LastIndexOf(" = ", StringComparison.Ordinal);
            if (separatorIndex < 0)
                return;


            String password = selectedItem.Substring(separatorIndex + 3);
            Clipboard.SetText(password);
            statusLabel.Text = @"Password copied to clipboard.";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (String.IsNullOrWhiteSpace(textBox1.Text))
            {
                statusLabel.ForeColor = Color.FromArgb(255, 184, 108);
                statusLabel.Text = @"Add a label before generating.";
                textBox1.Focus();
                return;
            }

            String password = PasswordGenerator((int)numericUpDown1.Value, checkBox1.Checked, true, checkBox2.Checked,
                checkBox3.Checked);
            String label = textBox1.Text.Trim();
            String generatedPassword = label + " = " + password;

            try
            {
                File.AppendAllLines(PasswordFileName, new[] { generatedPassword });
                listBox1.Items.Add(generatedPassword);
                statusLabel.ForeColor = Color.FromArgb(119, 214, 170);
                statusLabel.Text = @"Password generated successfully.";
                textBox1.Clear();
            }
            catch (IOException)
            {
                statusLabel.ForeColor = Color.IndianRed;
                statusLabel.Text = @"Could not save the password.";
            }
            catch (UnauthorizedAccessException)
            {
                statusLabel.ForeColor = Color.IndianRed;
                statusLabel.Text = @"No permission to save the password.";
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
        }

        private string PasswordGenerator(int length, bool includeUppercase, bool includeLowercase, bool includeNumbers,
            bool includeSpecialChars)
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
            var includeUppercase = checkBox1.Checked;
        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            var includeNumbers = checkBox2.Checked;
        }

        private void checkBox3_CheckedChanged(object sender, EventArgs e)
        {
            var includeSpecialCharacters = checkBox3.Checked;
        }

        private void Delete_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show(@"Delete the selected password?", @"Confirmation", MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                if (listBox1.SelectedIndex < 0) return;
                listBox1.Items.RemoveAt(listBox1.SelectedIndex);

                File.WriteAllLines(
                    PasswordFileName,
                    listBox1.Items.Cast<string>());
            }
            else
            {
                return;
            }
            
            
            
        }



        private void AddPassword_Click_1(object sender, EventArgs e)
        {
            String label = CustomLabel.Text.Trim();
            String password = CustomPass.Text.Trim();
            String generatedPassword = label + " = " + password;

            try
            {
                File.AppendAllLines(PasswordFileName, new[] { generatedPassword });
                listBox1.Items.Add(generatedPassword);
                statusLabel.ForeColor = Color.FromArgb(119, 214, 170);
                statusLabel.Text = @"Password generated successfully.";
                textBox1.Clear();
            }
            catch (IOException)
            {
                statusLabel.ForeColor = Color.IndianRed;
                statusLabel.Text = @"Could not save the password.";
            }
            catch (UnauthorizedAccessException)
            {
                statusLabel.ForeColor = Color.IndianRed;
                statusLabel.Text = @"No permission to save the password.";
            }
        }
    }
}