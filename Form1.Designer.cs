namespace Translator_Pig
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
            BT_Translate = new Button();
            BT_Close = new Button();
            BT_Clear = new Button();
            TB1 = new TextBox();
            TB2 = new TextBox();
            label1 = new Label();
            label2 = new Label();
            SuspendLayout();
            // 
            // BT_Translate
            // 
            BT_Translate.Location = new Point(34, 371);
            BT_Translate.Name = "BT_Translate";
            BT_Translate.Size = new Size(75, 23);
            BT_Translate.TabIndex = 0;
            BT_Translate.Text = "Translate";
            BT_Translate.UseVisualStyleBackColor = true;
            BT_Translate.Click += BT_Translate_Click;
            // 
            // BT_Close
            // 
            BT_Close.Location = new Point(470, 371);
            BT_Close.Name = "BT_Close";
            BT_Close.Size = new Size(75, 23);
            BT_Close.TabIndex = 1;
            BT_Close.Text = "Exit";
            BT_Close.UseVisualStyleBackColor = true;
            BT_Close.Click += BT_Close_Click;
            // 
            // BT_Clear
            // 
            BT_Clear.Location = new Point(160, 371);
            BT_Clear.Name = "BT_Clear";
            BT_Clear.Size = new Size(75, 23);
            BT_Clear.TabIndex = 2;
            BT_Clear.Text = "Clear";
            BT_Clear.UseVisualStyleBackColor = true;
            BT_Clear.Click += BT_Clear_Click_1;
            // 
            // TB1
            // 
            TB1.Location = new Point(34, 40);
            TB1.Multiline = true;
            TB1.Name = "TB1";
            TB1.Size = new Size(536, 126);
            TB1.TabIndex = 3;
            // 
            // TB2
            // 
            TB2.Location = new Point(34, 208);
            TB2.Multiline = true;
            TB2.Name = "TB2";
            TB2.ReadOnly = true;
            TB2.Size = new Size(536, 126);
            TB2.TabIndex = 4;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(34, 9);
            label1.Name = "label1";
            label1.Size = new Size(69, 15);
            label1.TabIndex = 5;
            label1.Text = "English Text";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(34, 179);
            label2.Name = "label2";
            label2.Size = new Size(85, 15);
            label2.TabIndex = 6;
            label2.Text = "Translated Text";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(599, 406);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(TB2);
            Controls.Add(TB1);
            Controls.Add(BT_Clear);
            Controls.Add(BT_Close);
            Controls.Add(BT_Translate);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button BT_Translate;
        private Button BT_Close;
        private Button BT_Clear;
        private TextBox TB1;
        private TextBox TB2;
        private Label label1;
        private Label label2;
    }
}
