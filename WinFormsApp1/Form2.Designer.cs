namespace WinFormsApp1
{
    partial class Form2
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            textBoxfirst = new TextBox();
            textBoxlast = new TextBox();
            textBoxemail = new TextBox();
            textBoxbirthday = new TextBox();
            submitbutten = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(40, 39);
            label1.Name = "label1";
            label1.Size = new Size(127, 15);
            label1.TabIndex = 0;
            label1.Text = "whats your first name :";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(40, 78);
            label2.Name = "label2";
            label2.Size = new Size(125, 15);
            label2.TabIndex = 1;
            label2.Text = "whats your last name :";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(40, 112);
            label3.Name = "label3";
            label3.Size = new Size(103, 15);
            label3.TabIndex = 2;
            label3.Text = "whats your email :";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(40, 145);
            label4.Name = "label4";
            label4.Size = new Size(118, 15);
            label4.TabIndex = 3;
            label4.Text = "whats your birthday :";
            // 
            // textBoxfirst
            // 
            textBoxfirst.Location = new Point(214, 38);
            textBoxfirst.Name = "textBoxfirst";
            textBoxfirst.Size = new Size(126, 23);
            textBoxfirst.TabIndex = 4;
            // 
            // textBoxlast
            // 
            textBoxlast.Location = new Point(214, 75);
            textBoxlast.Name = "textBoxlast";
            textBoxlast.Size = new Size(126, 23);
            textBoxlast.TabIndex = 5;
            // 
            // textBoxemail
            // 
            textBoxemail.Location = new Point(214, 112);
            textBoxemail.Name = "textBoxemail";
            textBoxemail.Size = new Size(229, 23);
            textBoxemail.TabIndex = 6;
            // 
            // textBoxbirthday
            // 
            textBoxbirthday.Location = new Point(214, 145);
            textBoxbirthday.Name = "textBoxbirthday";
            textBoxbirthday.Size = new Size(126, 23);
            textBoxbirthday.TabIndex = 7;
            // 
            // submitbutten
            // 
            submitbutten.BackColor = SystemColors.Info;
            submitbutten.Location = new Point(341, 188);
            submitbutten.Name = "submitbutten";
            submitbutten.Size = new Size(90, 38);
            submitbutten.TabIndex = 8;
            submitbutten.Text = "submit";
            submitbutten.UseVisualStyleBackColor = false;
            submitbutten.Click += submitbutten_Click;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(483, 238);
            Controls.Add(submitbutten);
            Controls.Add(textBoxbirthday);
            Controls.Add(textBoxemail);
            Controls.Add(textBoxlast);
            Controls.Add(textBoxfirst);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form2";
            Text = "User Information";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox textBoxfirst;
        private TextBox textBoxlast;
        private TextBox textBoxemail;
        private TextBox textBoxbirthday;
        private Button submitbutten;
    }
}