namespace WindowsFormsApp2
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

        private System.Windows.Forms.Button escapeButton;

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.escapeButton = new System.Windows.Forms.Button();
            this.SuspendLayout();

            this.escapeButton.Location = new System.Drawing.Point(300, 200);
            this.escapeButton.Name = "escapeButton";
            this.escapeButton.Size = new System.Drawing.Size(200, 50);
            this.escapeButton.TabIndex = 0;
            this.escapeButton.Text = "";
            this.escapeButton.UseVisualStyleBackColor = true;
            this.escapeButton.MouseMove += new System.Windows.Forms.MouseEventHandler(this.EscapeButton_MouseMove);

            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.escapeButton);
            this.Text = "Form1";
            this.ResumeLayout(false);
        }
    }
}

