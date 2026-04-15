namespace MergeVsRebase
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
            btnMaster = new Button();
            btnFeatureA1 = new Button();
            btnFeatureA2 = new Button();
            SuspendLayout();
            // 
            // btnMaster
            // 
            btnMaster.Location = new Point(281, 30);
            btnMaster.Name = "btnMaster";
            btnMaster.Size = new Size(162, 72);
            btnMaster.TabIndex = 0;
            btnMaster.Text = "Master";
            btnMaster.UseVisualStyleBackColor = true;
            btnMaster.Click += button1_Click;
            // 
            // btnFeatureA1
            // 
            btnFeatureA1.Location = new Point(281, 108);
            btnFeatureA1.Name = "btnFeatureA1";
            btnFeatureA1.Size = new Size(162, 72);
            btnFeatureA1.TabIndex = 1;
            btnFeatureA1.Text = "Feature A1";
            btnFeatureA1.UseVisualStyleBackColor = true;
            btnFeatureA1.Click += button2_Click;
            // 
            // btnFeatureA2
            // 
            btnFeatureA2.Location = new Point(281, 186);
            btnFeatureA2.Name = "btnFeatureA2";
            btnFeatureA2.Size = new Size(162, 72);
            btnFeatureA2.TabIndex = 2;
            btnFeatureA2.Text = "Feature A2";
            btnFeatureA2.UseVisualStyleBackColor = true;
            btnFeatureA2.Click += btnFeatureA2_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnFeatureA2);
            Controls.Add(btnFeatureA1);
            Controls.Add(button1);
            Controls.Add(btnMaster);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
        }

        #endregion

        private Button btnMaster;
        private Button btnFeatureA1;
        private Button btnFeatureA2;
    }
}
