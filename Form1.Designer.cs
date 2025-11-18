namespace WinFormsApp1
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Button btnChangeColor;
        private System.Windows.Forms.Button btnChangeText;
        private System.Windows.Forms.Label lblDisplay;
        private System.Windows.Forms.ComboBox cmbColors;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            btnChangeColor = new System.Windows.Forms.Button();
            btnChangeText = new System.Windows.Forms.Button();
            lblDisplay = new System.Windows.Forms.Label();
            cmbColors = new System.Windows.Forms.ComboBox();
            SuspendLayout();
            // 
            // btnChangeColor
            // 
            btnChangeColor.Location = new System.Drawing.Point(30, 30);
            btnChangeColor.Name = "btnChangeColor";
            btnChangeColor.Size = new System.Drawing.Size(150, 30);
            btnChangeColor.TabIndex = 0;
            btnChangeColor.Text = "Change Color";
            btnChangeColor.UseVisualStyleBackColor = true;
            btnChangeColor.Click += btnChangeColor_Click;
            // 
            // btnChangeText
            // 
            btnChangeText.Location = new System.Drawing.Point(200, 30);
            btnChangeText.Name = "btnChangeText";
            btnChangeText.Size = new System.Drawing.Size(150, 30);
            btnChangeText.TabIndex = 1;
            btnChangeText.Text = "Change Text";
            btnChangeText.UseVisualStyleBackColor = true;
            btnChangeText.Click += btnChangeText_Click;
            // 
            // lblDisplay
            // 
            lblDisplay.AutoSize = true;
            lblDisplay.Location = new System.Drawing.Point(30, 120);
            lblDisplay.Name = "lblDisplay";
            lblDisplay.Size = new System.Drawing.Size(151, 15);
            lblDisplay.TabIndex = 3;
            lblDisplay.Text = "Welcome to Events Lab";
            // 
            // cmbColors
            // 
            cmbColors.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbColors.FormattingEnabled = true;
            cmbColors.Location = new System.Drawing.Point(30, 80);
            cmbColors.Name = "cmbColors";
            cmbColors.Size = new System.Drawing.Size(150, 23);
            cmbColors.TabIndex = 2;
            // 
            // Form1
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(420, 200);
            Controls.Add(cmbColors);
            Controls.Add(lblDisplay);
            Controls.Add(btnChangeText);
            Controls.Add(btnChangeColor);
            Name = "Form1";
            Text = "Event Playground";
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
