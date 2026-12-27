using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Security.Cryptography;

namespace WinFormDemo
{
    public partial class Form1 : Form
    {
        private const string PasswordFileName = "password.dat";
        private const string Separator = " = ";
        private const string Mask = "**********";
        private bool showPasswords;

        public Form1()
        {
            InitializeComponent();
            listBox1.Format += listBox1_Format;
            FormClosing += Form1_FormClosing;
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            SaveFile();
        }

        private void SaveFile()
        {
            string text = String.Join("\n", listBox1.Items.Cast<string>());
            byte[] encrypted = ProtectedData.Protect(Encoding.UTF8.GetBytes(text), null, DataProtectionScope.CurrentUser);
            File.WriteAllBytes(PasswordFileName, encrypted);
        }

        
        private void Form1_Load(object sender, EventArgs e)
        {
            string[] lines = new string[0];
            bool importing = !File.Exists(PasswordFileName) && File.Exists("password.txt");

            if (importing)
            {
                lines = File.ReadAllLines("password.txt");
            }
            else if (File.Exists(PasswordFileName))
            {
                try
                {
                    byte[] decrypted = ProtectedData.Unprotect(File.ReadAllBytes(PasswordFileName), null,
                        DataProtectionScope.CurrentUser);
                    lines = Encoding.UTF8.GetString(decrypted).Split('\n');
                }
                catch (CryptographicException)
                {
                    // Quit without saving, so the file isn't overwritten with an empty list
                    MessageBox.Show(@"Could not decrypt the password file.");
                    Environment.Exit(1);
                }
            }

            foreach (string line in lines)
            {
                if (!String.IsNullOrWhiteSpace(line))
                    listBox1.Items.Add(line);
            }

            if (importing)
            {
                SaveFile();
                File.Delete("password.txt");
            }
        }

        
        // Adding passwords

        private void button1_Click(object sender, EventArgs e)
        {
            if (String.IsNullOrWhiteSpace(textBox1.Text))
            {
                ShowStatus(@"Add a label before generating.", Color.FromArgb(255, 184, 108));
                textBox1.Focus();
                return;
            }

            String password = PasswordGenerator((int)numericUpDown1.Value, checkBox1.Checked, checkBox2.Checked,
                checkBox3.Checked);
            String label = textBox1.Text.Trim();

            SavePassword(label + Separator + password);
        }

        private void AddPassword_Click_1(object sender, EventArgs e)
        {
            String label = CustomLabel.Text.Trim();
            String password = CustomPass.Text.Trim();

            SavePassword(label + Separator + password);
        }

        // Password list

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBox1.SelectedItem == null)
                return;

            var selectedItem = listBox1.SelectedItem.ToString();
            var separatorIndex = selectedItem.LastIndexOf(Separator, StringComparison.Ordinal);
            if (separatorIndex < 0)
                return;

            String password = selectedItem.Substring(separatorIndex + Separator.Length);
            Clipboard.SetText(password);
            statusLabel.Text = @"Password copied to clipboard.";
        }

        private void listBox1_Format(object sender, ListControlConvertEventArgs e)
        {
            if (showPasswords)
                return;

            var line = (string)e.ListItem;
            var separatorIndex = line.LastIndexOf(Separator, StringComparison.Ordinal);

            e.Value = separatorIndex < 0
                ? Mask
                : line.Substring(0, separatorIndex + Separator.Length) + Mask;
        }

        private void ShowHide_Click(object sender, EventArgs e)
        {
            showPasswords = !showPasswords;
            togglePasswordsButton.Text = showPasswords ? "Hide passwords" : "Show passwords";

            // Otherwise rebuilding the list reselects the row and copies it again
            listBox1.ClearSelected();

            // Switching this off and on rebuilds the displayed text
            listBox1.FormattingEnabled = false;
            listBox1.FormattingEnabled = true;
        }

        private void Delete_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex < 0)
                return;

            var result = MessageBox.Show(@"Delete the selected password?", @"Confirmation", MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);
            if (result != DialogResult.Yes)
                return;

            listBox1.Items.RemoveAt(listBox1.SelectedIndex);
            File.WriteAllLines(PasswordFileName, listBox1.Items.Cast<string>());
        }

        // Helpers

        private string PasswordGenerator(int length, bool includeUppercase, bool includeNumbers,
            bool includeSpecialChars)
        {
            const string uppercaseChars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            const string lowercaseChars = "abcdefghijklmnopqrstuvwxyz";
            const string numberChars = "0123456789";
            const string specialChars = "!@#$%^&*()_+-=[]{}|;:,.<>?";

            // Lowercase letters are always included
            StringBuilder characterSet = new StringBuilder(lowercaseChars);
            if (includeUppercase)
                characterSet.Append(uppercaseChars);
            if (includeNumbers)
                characterSet.Append(numberChars);
            if (includeSpecialChars)
                characterSet.Append(specialChars);

            Random random = new Random();
            StringBuilder password = new StringBuilder(length);

            for (int i = 0; i < length; i++)
            {
                int index = random.Next(characterSet.Length);
                password.Append(characterSet[index]);
            }

            return password.ToString();
        }

        private void SavePassword(string generatedPassword)
        {
            try
            {
                listBox1.Items.Add(generatedPassword);
                SaveFile();
                ShowStatus(@"Password generated successfully.", Color.FromArgb(119, 214, 170));
                textBox1.Clear();
            }
            catch (IOException)
            {
                ShowStatus(@"Could not save the password.", Color.IndianRed);
            }
            catch (UnauthorizedAccessException)
            {
                ShowStatus(@"No permission to save the password.", Color.IndianRed);
            }
        }

        private void ShowStatus(string message, Color color)
        {
            statusLabel.ForeColor = color;
            statusLabel.Text = message;
        }


    }
}