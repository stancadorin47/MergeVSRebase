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
            btnFeatureE = new Button();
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
            // btnFeatureE
            // 
            btnFeatureE.Location = new Point(281, 122);
            btnFeatureE.Name = "btnFeatureE";
            btnFeatureE.Size = new Size(162, 72);
            btnFeatureE.TabIndex = 1;
            btnFeatureE.Text = "Feature E";
            btnFeatureE.UseVisualStyleBackColor = true;
            btnFeatureE.Click += btnFeatureE_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnFeatureE);
            Controls.Add(btnMaster);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
        }

        #endregion

        private Button btnMaster;
        private Button btnFeatureE;
    }
}
