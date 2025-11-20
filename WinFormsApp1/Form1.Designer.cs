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
            Username = new Label();
            UsernameTexBox = new TextBox();
            Password = new Label();
            PasswordTexBox = new TextBox();
            LoginButten = new Button();
            SuspendLayout();
            // 
            // Username
            // 
            Username.AutoSize = true;
            Username.Location = new Point(30, 27);
            Username.Name = "Username";
            Username.Size = new Size(66, 15);
            Username.TabIndex = 0;
            Username.Text = "Username :";
            Username.Click += label1_Click;
            // 
            // UsernameTexBox
            // 
            UsernameTexBox.Location = new Point(135, 27);
            UsernameTexBox.Name = "UsernameTexBox";
            UsernameTexBox.Size = new Size(203, 23);
            UsernameTexBox.TabIndex = 1;
            UsernameTexBox.TextChanged += textBox1_TextChanged;
            // 
            // Password
            // 
            Password.AutoSize = true;
            Password.Location = new Point(33, 82);
            Password.Name = "Password";
            Password.Size = new Size(63, 15);
            Password.TabIndex = 2;
            Password.Text = "Password :";
            Password.Click += label2_Click;
            // 
            // PasswordTexBox
            // 
            PasswordTexBox.Location = new Point(135, 79);
            PasswordTexBox.Name = "PasswordTexBox";
            PasswordTexBox.Size = new Size(203, 23);
            PasswordTexBox.TabIndex = 3;
            // 
            // LoginButten
            // 
            LoginButten.Location = new Point(33, 131);
            LoginButten.Name = "LoginButten";
            LoginButten.Size = new Size(305, 34);
            LoginButten.TabIndex = 4;
            LoginButten.Text = "Login";
            LoginButten.UseVisualStyleBackColor = true;
            LoginButten.Click += LoginButten_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Highlight;
            ClientSize = new Size(386, 196);
            Controls.Add(LoginButten);
            Controls.Add(PasswordTexBox);
            Controls.Add(Password);
            Controls.Add(UsernameTexBox);
            Controls.Add(Username);
            Name = "Form1";
            Text = "LoginPage";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label Username;
        private TextBox UsernameTexBox;
        private Label Password;
        private TextBox PasswordTexBox;
        private Button LoginButten;
    }
}
