namespace WinFormsApp1
{
    partial class nForm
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
            checkBoxClose = new CheckBox();
            button1 = new Button();
            SuspendLayout();
            // 
            // checkBoxClose
            // 
            checkBoxClose.AutoSize = true;
            checkBoxClose.Location = new Point(669, 25);
            checkBoxClose.Name = "checkBoxClose";
            checkBoxClose.Size = new Size(109, 19);
            checkBoxClose.TabIndex = 0;
            checkBoxClose.Text = "Close(not Hide)";
            checkBoxClose.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            button1.Location = new Point(356, 223);
            button1.Name = "button1";
            button1.Size = new Size(98, 23);
            button1.TabIndex = 1;
            button1.Text = "GREENPEACE";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // nForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Green;
            ClientSize = new Size(800, 450);
            Controls.Add(button1);
            Controls.Add(checkBoxClose);
            FormBorderStyle = FormBorderStyle.None;
            Name = "nForm";
            Text = "nForm";
            FormClosing += nForm_FormClosing;
            Load += nForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private void nForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            //if (checkBoxClose.Checked) return;
            if (nclose) return;
            e.Cancel = true;
            Hide();
        }

        private CheckBox checkBoxClose;
        private Button button1;
    }
}