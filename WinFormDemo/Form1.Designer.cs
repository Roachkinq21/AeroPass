namespace WinFormDemo
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.button1 = new System.Windows.Forms.Button();
            this.listBox1 = new System.Windows.Forms.ListBox();
            this.checkBox1 = new System.Windows.Forms.CheckBox();
            this.checkBox2 = new System.Windows.Forms.CheckBox();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.Passwords = new System.Windows.Forms.Label();
            this.checkBox3 = new System.Windows.Forms.CheckBox();
            this.numericUpDown1 = new System.Windows.Forms.NumericUpDown();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.titleLabel = new System.Windows.Forms.Label();
            this.generatorPanel = new System.Windows.Forms.Panel();
            this.generatorHeading = new System.Windows.Forms.Label();
            this.optionsLabel = new System.Windows.Forms.Label();
            this.vaultPanel = new System.Windows.Forms.Panel();
            this.togglePasswordsButton = new System.Windows.Forms.Button();
            this.Delete = new System.Windows.Forms.Button();
            this.copyHintLabel = new System.Windows.Forms.Label();
            this.statusLabel = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label5 = new System.Windows.Forms.Label();
            this.CustomPass = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.CustomLabel = new System.Windows.Forms.TextBox();
            this.AddPassword = new System.Windows.Forms.Button();
            this.timer1 = new System.Timers.Timer();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).BeginInit();
            this.generatorPanel.SuspendLayout();
            this.vaultPanel.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.timer1)).BeginInit();
            this.SuspendLayout();
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(124)))), ((int)(((byte)(92)))), ((int)(((byte)(255)))));
            this.button1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button1.FlatAppearance.BorderSize = 0;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.button1.ForeColor = System.Drawing.Color.White;
            this.button1.Location = new System.Drawing.Point(24, 278);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(322, 44);
            this.button1.TabIndex = 5;
            this.button1.Text = "Generate password";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // listBox1
            // 
            this.listBox1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(24)))), ((int)(((byte)(38)))));
            this.listBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.listBox1.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.listBox1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(237)))), ((int)(((byte)(245)))));
            this.listBox1.FormattingEnabled = true;
            this.listBox1.HorizontalScrollbar = true;
            this.listBox1.ItemHeight = 17;
            this.listBox1.Location = new System.Drawing.Point(24, 82);
            this.listBox1.Name = "listBox1";
            this.listBox1.Size = new System.Drawing.Size(390, 444);
            this.listBox1.TabIndex = 6;
            this.listBox1.SelectedIndexChanged += new System.EventHandler(this.listBox1_SelectedIndexChanged);
            // 
            // checkBox1
            // 
            this.checkBox1.AutoSize = true;
            this.checkBox1.Checked = true;
            this.checkBox1.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkBox1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.checkBox1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.checkBox1.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.checkBox1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(222)))), ((int)(((byte)(232)))));
            this.checkBox1.Location = new System.Drawing.Point(24, 165);
            this.checkBox1.Name = "checkBox1";
            this.checkBox1.Size = new System.Drawing.Size(130, 21);
            this.checkBox1.TabIndex = 2;
            this.checkBox1.Text = "Include uppercase";
            this.checkBox1.UseVisualStyleBackColor = true;
            // 
            // checkBox2
            // 
            this.checkBox2.AutoSize = true;
            this.checkBox2.Checked = true;
            this.checkBox2.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkBox2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.checkBox2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.checkBox2.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.checkBox2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(222)))), ((int)(((byte)(232)))));
            this.checkBox2.Location = new System.Drawing.Point(24, 196);
            this.checkBox2.Name = "checkBox2";
            this.checkBox2.Size = new System.Drawing.Size(120, 21);
            this.checkBox2.TabIndex = 3;
            this.checkBox2.Text = "Include numbers";
            this.checkBox2.UseVisualStyleBackColor = true;
            // 
            // textBox1
            // 
            this.textBox1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(24)))), ((int)(((byte)(38)))));
            this.textBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBox1.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.textBox1.ForeColor = System.Drawing.Color.White;
            this.textBox1.Location = new System.Drawing.Point(24, 58);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(322, 27);
            this.textBox1.TabIndex = 0;
            // 
            // Passwords
            // 
            this.Passwords.AutoSize = true;
            this.Passwords.Font = new System.Drawing.Font("Segoe UI Semibold", 15F, System.Drawing.FontStyle.Bold);
            this.Passwords.ForeColor = System.Drawing.Color.White;
            this.Passwords.Location = new System.Drawing.Point(18, 18);
            this.Passwords.Name = "Passwords";
            this.Passwords.Size = new System.Drawing.Size(147, 28);
            this.Passwords.TabIndex = 7;
            this.Passwords.Text = "Password vault";
            // 
            // checkBox3
            // 
            this.checkBox3.AutoSize = true;
            this.checkBox3.Checked = true;
            this.checkBox3.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkBox3.Cursor = System.Windows.Forms.Cursors.Hand;
            this.checkBox3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.checkBox3.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.checkBox3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(222)))), ((int)(((byte)(232)))));
            this.checkBox3.Location = new System.Drawing.Point(24, 227);
            this.checkBox3.Name = "checkBox3";
            this.checkBox3.Size = new System.Drawing.Size(173, 21);
            this.checkBox3.TabIndex = 4;
            this.checkBox3.Text = "Include special characters";
            this.checkBox3.UseVisualStyleBackColor = true;
            // 
            // numericUpDown1
            // 
            this.numericUpDown1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(24)))), ((int)(((byte)(38)))));
            this.numericUpDown1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.numericUpDown1.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.numericUpDown1.ForeColor = System.Drawing.Color.White;
            this.numericUpDown1.Location = new System.Drawing.Point(24, 116);
            this.numericUpDown1.Maximum = new decimal(new int[] { 64, 0, 0, 0 });
            this.numericUpDown1.Minimum = new decimal(new int[] { 10, 0, 0, 0 });
            this.numericUpDown1.Name = "numericUpDown1";
            this.numericUpDown1.Size = new System.Drawing.Size(118, 27);
            this.numericUpDown1.TabIndex = 1;
            this.numericUpDown1.Value = new decimal(new int[] { 16, 0, 0, 0 });
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(168)))), ((int)(((byte)(172)))), ((int)(((byte)(190)))));
            this.label1.Location = new System.Drawing.Point(24, 40);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(97, 15);
            this.label1.TabIndex = 10;
            this.label1.Text = "PASSWORD FOR";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(168)))), ((int)(((byte)(172)))), ((int)(((byte)(190)))));
            this.label2.Location = new System.Drawing.Point(24, 98);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(52, 15);
            this.label2.TabIndex = 11;
            this.label2.Text = "LENGTH";
            // 
            // titleLabel
            // 
            this.titleLabel.AutoSize = true;
            this.titleLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 26F, System.Drawing.FontStyle.Bold);
            this.titleLabel.ForeColor = System.Drawing.Color.White;
            this.titleLabel.Location = new System.Drawing.Point(12, 9);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.Size = new System.Drawing.Size(164, 47);
            this.titleLabel.TabIndex = 12;
            this.titleLabel.Text = "AeroPass";
            // 
            // generatorPanel
            // 
            this.generatorPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(39)))), ((int)(((byte)(57)))));
            this.generatorPanel.Controls.Add(this.generatorHeading);
            this.generatorPanel.Controls.Add(this.label1);
            this.generatorPanel.Controls.Add(this.textBox1);
            this.generatorPanel.Controls.Add(this.label2);
            this.generatorPanel.Controls.Add(this.numericUpDown1);
            this.generatorPanel.Controls.Add(this.optionsLabel);
            this.generatorPanel.Controls.Add(this.checkBox1);
            this.generatorPanel.Controls.Add(this.checkBox2);
            this.generatorPanel.Controls.Add(this.checkBox3);
            this.generatorPanel.Controls.Add(this.button1);
            this.generatorPanel.Location = new System.Drawing.Point(12, 59);
            this.generatorPanel.Name = "generatorPanel";
            this.generatorPanel.Size = new System.Drawing.Size(370, 345);
            this.generatorPanel.TabIndex = 14;
            // 
            // generatorHeading
            // 
            this.generatorHeading.AutoSize = true;
            this.generatorHeading.Font = new System.Drawing.Font("Segoe UI Semibold", 15F, System.Drawing.FontStyle.Bold);
            this.generatorHeading.ForeColor = System.Drawing.Color.White;
            this.generatorHeading.Location = new System.Drawing.Point(18, 18);
            this.generatorHeading.Name = "generatorHeading";
            this.generatorHeading.Size = new System.Drawing.Size(0, 28);
            this.generatorHeading.TabIndex = 12;
            // 
            // optionsLabel
            // 
            this.optionsLabel.AutoSize = true;
            this.optionsLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.optionsLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(168)))), ((int)(((byte)(172)))), ((int)(((byte)(190)))));
            this.optionsLabel.Location = new System.Drawing.Point(20, 205);
            this.optionsLabel.Name = "optionsLabel";
            this.optionsLabel.Size = new System.Drawing.Size(0, 15);
            this.optionsLabel.TabIndex = 13;
            // 
            // vaultPanel
            // 
            this.vaultPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(39)))), ((int)(((byte)(57)))));
            this.vaultPanel.Controls.Add(this.togglePasswordsButton);
            this.vaultPanel.Controls.Add(this.Delete);
            this.vaultPanel.Controls.Add(this.Passwords);
            this.vaultPanel.Controls.Add(this.copyHintLabel);
            this.vaultPanel.Controls.Add(this.listBox1);
            this.vaultPanel.Controls.Add(this.statusLabel);
            this.vaultPanel.Location = new System.Drawing.Point(388, 59);
            this.vaultPanel.Name = "vaultPanel";
            this.vaultPanel.Size = new System.Drawing.Size(439, 622);
            this.vaultPanel.TabIndex = 15;
            // 
            // togglePasswordsButton
            // 
            this.togglePasswordsButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(124)))), ((int)(((byte)(92)))), ((int)(((byte)(255)))));
            this.togglePasswordsButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.togglePasswordsButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.togglePasswordsButton.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.togglePasswordsButton.ForeColor = System.Drawing.Color.White;
            this.togglePasswordsButton.Location = new System.Drawing.Point(192, 543);
            this.togglePasswordsButton.Name = "togglePasswordsButton";
            this.togglePasswordsButton.Size = new System.Drawing.Size(113, 35);
            this.togglePasswordsButton.TabIndex = 10;
            this.togglePasswordsButton.Text = "Show/Hide";
            this.togglePasswordsButton.UseVisualStyleBackColor = false;
            this.togglePasswordsButton.Click += new System.EventHandler(this.ShowHide_Click);
            // 
            // Delete
            // 
            this.Delete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(124)))), ((int)(((byte)(92)))), ((int)(((byte)(255)))));
            this.Delete.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Delete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Delete.Font = new System.Drawing.Font("Segoe UI Semibold", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Delete.ForeColor = System.Drawing.Color.White;
            this.Delete.Location = new System.Drawing.Point(311, 543);
            this.Delete.Name = "Delete";
            this.Delete.Size = new System.Drawing.Size(103, 35);
            this.Delete.TabIndex = 5;
            this.Delete.Text = "Delete";
            this.Delete.UseVisualStyleBackColor = false;
            this.Delete.Click += new System.EventHandler(this.Delete_Click);
            // 
            // copyHintLabel
            // 
            this.copyHintLabel.AutoSize = true;
            this.copyHintLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.copyHintLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(160)))), ((int)(((byte)(181)))));
            this.copyHintLabel.Location = new System.Drawing.Point(20, 55);
            this.copyHintLabel.Name = "copyHintLabel";
            this.copyHintLabel.Size = new System.Drawing.Size(0, 15);
            this.copyHintLabel.TabIndex = 8;
            // 
            // statusLabel
            // 
            this.statusLabel.AutoSize = true;
            this.statusLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.statusLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(214)))), ((int)(((byte)(170)))));
            this.statusLabel.Location = new System.Drawing.Point(20, 352);
            this.statusLabel.Name = "statusLabel";
            this.statusLabel.Size = new System.Drawing.Size(0, 15);
            this.statusLabel.TabIndex = 9;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(39)))), ((int)(((byte)(57)))));
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.CustomPass);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.CustomLabel);
            this.panel1.Controls.Add(this.AddPassword);
            this.panel1.Location = new System.Drawing.Point(12, 411);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(370, 270);
            this.panel1.TabIndex = 16;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.label5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(168)))), ((int)(((byte)(172)))), ((int)(((byte)(190)))));
            this.label5.Location = new System.Drawing.Point(24, 102);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(72, 15);
            this.label5.TabIndex = 14;
            this.label5.Text = "PASSWORD";
            // 
            // CustomPass
            // 
            this.CustomPass.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(24)))), ((int)(((byte)(38)))));
            this.CustomPass.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.CustomPass.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.CustomPass.ForeColor = System.Drawing.Color.White;
            this.CustomPass.Location = new System.Drawing.Point(24, 120);
            this.CustomPass.Name = "CustomPass";
            this.CustomPass.Size = new System.Drawing.Size(322, 27);
            this.CustomPass.TabIndex = 13;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI Semibold", 15F, System.Drawing.FontStyle.Bold);
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(18, 18);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(0, 28);
            this.label3.TabIndex = 12;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.label4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(168)))), ((int)(((byte)(172)))), ((int)(((byte)(190)))));
            this.label4.Location = new System.Drawing.Point(24, 40);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(97, 15);
            this.label4.TabIndex = 10;
            this.label4.Text = "PASSWORD FOR";
            // 
            // CustomLabel
            // 
            this.CustomLabel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(24)))), ((int)(((byte)(38)))));
            this.CustomLabel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.CustomLabel.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.CustomLabel.ForeColor = System.Drawing.Color.White;
            this.CustomLabel.Location = new System.Drawing.Point(24, 58);
            this.CustomLabel.Name = "CustomLabel";
            this.CustomLabel.Size = new System.Drawing.Size(322, 27);
            this.CustomLabel.TabIndex = 0;
            // 
            // AddPassword
            // 
            this.AddPassword.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(124)))), ((int)(((byte)(92)))), ((int)(((byte)(255)))));
            this.AddPassword.Cursor = System.Windows.Forms.Cursors.Hand;
            this.AddPassword.FlatAppearance.BorderSize = 0;
            this.AddPassword.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.AddPassword.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.AddPassword.ForeColor = System.Drawing.Color.White;
            this.AddPassword.Location = new System.Drawing.Point(24, 186);
            this.AddPassword.Name = "AddPassword";
            this.AddPassword.Size = new System.Drawing.Size(322, 44);
            this.AddPassword.TabIndex = 5;
            this.AddPassword.Text = "Add Password";
            this.AddPassword.UseVisualStyleBackColor = false;
            this.AddPassword.Click += new System.EventHandler(this.AddPassword_Click_1);
            // 
            // timer1
            // 
            this.timer1.Enabled = true;
            this.timer1.SynchronizingObject = this;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(18)))), ((int)(((byte)(30)))));
            this.ClientSize = new System.Drawing.Size(839, 696);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.vaultPanel);
            this.Controls.Add(this.generatorPanel);
            this.Controls.Add(this.titleLabel);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Location = new System.Drawing.Point(15, 15);
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).EndInit();
            this.generatorPanel.ResumeLayout(false);
            this.generatorPanel.PerformLayout();
            this.vaultPanel.ResumeLayout(false);
            this.vaultPanel.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.timer1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Button togglePasswordsButton;

        private System.Timers.Timer timer1;

        private System.Windows.Forms.TextBox CustomPass;

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox CustomLabel;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button AddPassword;

        private System.Windows.Forms.Button Delete;

        #endregion

        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.ListBox listBox1;
        private System.Windows.Forms.CheckBox checkBox1;
        private System.Windows.Forms.CheckBox checkBox2;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Label Passwords;
        private System.Windows.Forms.CheckBox checkBox3;
        private System.Windows.Forms.NumericUpDown numericUpDown1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Panel generatorPanel;
        private System.Windows.Forms.Label generatorHeading;
        private System.Windows.Forms.Label optionsLabel;
        private System.Windows.Forms.Panel vaultPanel;
        private System.Windows.Forms.Label copyHintLabel;
        private System.Windows.Forms.Label statusLabel;
    }
}
