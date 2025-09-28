namespace Darius.Lab03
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
            lblDemoLabel = new Label();
            txtDemotextBox = new TextBox();
            btnDemobutton1 = new Button();
            btnDemobutton2 = new Button();
            chkDemo1 = new CheckBox();
            chkDemo2 = new CheckBox();
            chkDemo3 = new CheckBox();
            SuspendLayout();
            // 
            // lblDemoLabel
            // 
            lblDemoLabel.BorderStyle = BorderStyle.Fixed3D;
            lblDemoLabel.Font = new Font("Wingdings", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDemoLabel.Location = new Point(84, 64);
            lblDemoLabel.Name = "lblDemoLabel";
            lblDemoLabel.Size = new Size(40, 17);
            lblDemoLabel.TabIndex = 0;
            lblDemoLabel.Text = "label1";
            lblDemoLabel.Click += lblDemoLabel_Click;
            // 
            // txtDemotextBox
            // 
            txtDemotextBox.Location = new Point(161, 136);
            txtDemotextBox.Multiline = true;
            txtDemotextBox.Name = "txtDemotextBox";
            txtDemotextBox.Size = new Size(100, 23);
            txtDemotextBox.TabIndex = 1;
            txtDemotextBox.Text = "abc";
            txtDemotextBox.TextChanged += txtDemotextBox_TextChanged;
            // 
            // btnDemobutton1
            // 
            btnDemobutton1.Location = new Point(125, 186);
            btnDemobutton1.Name = "btnDemobutton1";
            btnDemobutton1.Size = new Size(75, 23);
            btnDemobutton1.TabIndex = 2;
            btnDemobutton1.Text = "button1";
            btnDemobutton1.UseVisualStyleBackColor = true;
            btnDemobutton1.Click += btnDemobutton1_Click;
            // 
            // btnDemobutton2
            // 
            btnDemobutton2.Location = new Point(207, 252);
            btnDemobutton2.Name = "btnDemobutton2";
            btnDemobutton2.Size = new Size(75, 23);
            btnDemobutton2.TabIndex = 3;
            btnDemobutton2.Text = "button2";
            btnDemobutton2.UseVisualStyleBackColor = true;
            btnDemobutton2.Click += btnDemobutton2_Click;
            // 
            // chkDemo1
            // 
            chkDemo1.AutoSize = true;
            chkDemo1.Location = new Point(350, 101);
            chkDemo1.Name = "chkDemo1";
            chkDemo1.Size = new Size(82, 19);
            chkDemo1.TabIndex = 4;
            chkDemo1.Text = "checkBox1";
            chkDemo1.UseVisualStyleBackColor = true;
            // 
            // chkDemo2
            // 
            chkDemo2.AutoSize = true;
            chkDemo2.Location = new Point(438, 101);
            chkDemo2.Name = "chkDemo2";
            chkDemo2.Size = new Size(82, 19);
            chkDemo2.TabIndex = 5;
            chkDemo2.Text = "checkBox2";
            chkDemo2.UseVisualStyleBackColor = true;
            // 
            // chkDemo3
            // 
            chkDemo3.AutoSize = true;
            chkDemo3.Location = new Point(526, 101);
            chkDemo3.Name = "chkDemo3";
            chkDemo3.Size = new Size(82, 19);
            chkDemo3.TabIndex = 6;
            chkDemo3.Text = "checkBox3";
            chkDemo3.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(chkDemo3);
            Controls.Add(chkDemo2);
            Controls.Add(chkDemo1);
            Controls.Add(btnDemobutton2);
            Controls.Add(btnDemobutton1);
            Controls.Add(txtDemotextBox);
            Controls.Add(lblDemoLabel);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblDemoLabel;
        private TextBox txtDemotextBox;
        private Button btnDemobutton1;
        private Button btnDemobutton2;
        private CheckBox chkDemo1;
        private CheckBox chkDemo2;
        private CheckBox chkDemo3;
    }
}
