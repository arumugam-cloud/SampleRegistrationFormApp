namespace WinFormsApp1
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            FirstName = new TextBox();
            LastName = new TextBox();
            EmailID = new TextBox();
            Password = new TextBox();
            ConfirmPassword = new TextBox();
            GenderUpDown = new DomainUpDown();
            chkTermsOfService = new CheckBox();
            btnSave = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.BackColor = Color.Teal;
            label1.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Snow;
            label1.Location = new Point(-171, 27);
            label1.Name = "label1";
            label1.Size = new Size(1100, 75);
            label1.TabIndex = 1;
            label1.Text = "Registration Form";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // FirstName
            // 
            FirstName.Location = new Point(12, 172);
            FirstName.Multiline = true;
            FirstName.Name = "FirstName";
            FirstName.PlaceholderText = "First Name";
            FirstName.Size = new Size(340, 50);
            FirstName.TabIndex = 2;
            // 
            // LastName
            // 
            LastName.Location = new Point(389, 172);
            LastName.Multiline = true;
            LastName.Name = "LastName";
            LastName.PlaceholderText = "Last Name";
            LastName.Size = new Size(369, 50);
            LastName.TabIndex = 3;
            // 
            // EmailID
            // 
            EmailID.Location = new Point(12, 256);
            EmailID.Multiline = true;
            EmailID.Name = "EmailID";
            EmailID.PlaceholderText = "Email ID";
            EmailID.Size = new Size(638, 50);
            EmailID.TabIndex = 4;
            // 
            // Password
            // 
            Password.Location = new Point(12, 351);
            Password.Multiline = true;
            Password.Name = "Password";
            Password.PlaceholderText = "Password";
            Password.Size = new Size(638, 50);
            Password.TabIndex = 5;
            // 
            // ConfirmPassword
            // 
            ConfirmPassword.Location = new Point(12, 445);
            ConfirmPassword.Multiline = true;
            ConfirmPassword.Name = "ConfirmPassword";
            ConfirmPassword.PlaceholderText = "Confirm Password";
            ConfirmPassword.Size = new Size(638, 50);
            ConfirmPassword.TabIndex = 6;
            // 
            // GenderUpDown
            // 
            GenderUpDown.BorderStyle = BorderStyle.None;
            GenderUpDown.Items.Add("Male");
            GenderUpDown.Items.Add("Female");
            GenderUpDown.Location = new Point(12, 539);
            GenderUpDown.Name = "GenderUpDown";
            GenderUpDown.Size = new Size(187, 23);
            GenderUpDown.TabIndex = 10;
            GenderUpDown.Text = "Gender";
            // 
            // chkTermsOfService
            // 
            chkTermsOfService.AutoSize = true;
            chkTermsOfService.Location = new Point(12, 617);
            chkTermsOfService.Name = "chkTermsOfService";
            chkTermsOfService.Size = new Size(238, 24);
            chkTermsOfService.TabIndex = 11;
            chkTermsOfService.Text = "I accept to the Terms of Service";
            chkTermsOfService.UseVisualStyleBackColor = true;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.Teal;
            btnSave.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSave.ForeColor = SystemColors.ButtonHighlight;
            btnSave.Location = new Point(309, 678);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(163, 87);
            btnSave.TabIndex = 12;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 777);
            Controls.Add(btnSave);
            Controls.Add(chkTermsOfService);
            Controls.Add(GenderUpDown);
            Controls.Add(ConfirmPassword);
            Controls.Add(Password);
            Controls.Add(EmailID);
            Controls.Add(LastName);
            Controls.Add(FirstName);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox FirstName;
        private TextBox LastName;
        private TextBox EmailID;
        private TextBox Password;
        private TextBox ConfirmPassword;
        private DomainUpDown GenderUpDown;
        private CheckBox chkTermsOfService;
        private Button btnSave;
    }
}
