
namespace TeltonikaTask
{
    partial class Form1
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
            this.buttonLoadConfig = new System.Windows.Forms.Button();
            this.buttonSave = new System.Windows.Forms.Button();
            this.buttonDefaultConfig = new System.Windows.Forms.Button();
            this.labelConfigData = new System.Windows.Forms.Label();
            this.buttonGenerate = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // buttonLoadConfig
            // 
            this.buttonLoadConfig.Location = new System.Drawing.Point(12, 12);
            this.buttonLoadConfig.Name = "buttonLoadConfig";
            this.buttonLoadConfig.Size = new System.Drawing.Size(98, 23);
            this.buttonLoadConfig.TabIndex = 0;
            this.buttonLoadConfig.Text = "Load Config...";
            this.buttonLoadConfig.UseVisualStyleBackColor = true;
            this.buttonLoadConfig.Click += new System.EventHandler(this.buttonLoadConfig_Click);
            // 
            // buttonSave
            // 
            this.buttonSave.Location = new System.Drawing.Point(237, 12);
            this.buttonSave.Name = "buttonSave";
            this.buttonSave.Size = new System.Drawing.Size(75, 23);
            this.buttonSave.TabIndex = 1;
            this.buttonSave.Text = "Save";
            this.buttonSave.UseVisualStyleBackColor = true;
            this.buttonSave.Click += new System.EventHandler(this.buttonSave_Click);
            // 
            // buttonDefaultConfig
            // 
            this.buttonDefaultConfig.Location = new System.Drawing.Point(116, 12);
            this.buttonDefaultConfig.Name = "buttonDefaultConfig";
            this.buttonDefaultConfig.Size = new System.Drawing.Size(115, 23);
            this.buttonDefaultConfig.TabIndex = 2;
            this.buttonDefaultConfig.Text = "Load Default Config";
            this.buttonDefaultConfig.UseVisualStyleBackColor = true;
            this.buttonDefaultConfig.Click += new System.EventHandler(this.buttonDefaultConfig_Click);
            // 
            // labelConfigData
            // 
            this.labelConfigData.AutoSize = true;
            this.labelConfigData.Location = new System.Drawing.Point(381, 12);
            this.labelConfigData.Name = "labelConfigData";
            this.labelConfigData.Size = new System.Drawing.Size(45, 26);
            this.labelConfigData.TabIndex = 3;
            this.labelConfigData.Text = "Version:\r\nUptime:";
            // 
            // buttonGenerate
            // 
            this.buttonGenerate.Location = new System.Drawing.Point(12, 41);
            this.buttonGenerate.Name = "buttonGenerate";
            this.buttonGenerate.Size = new System.Drawing.Size(192, 23);
            this.buttonGenerate.TabIndex = 4;
            this.buttonGenerate.Text = "Generate Passwords For Selected";
            this.buttonGenerate.UseVisualStyleBackColor = true;
            this.buttonGenerate.Click += new System.EventHandler(this.buttonGenerate_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(597, 472);
            this.Controls.Add(this.buttonGenerate);
            this.Controls.Add(this.labelConfigData);
            this.Controls.Add(this.buttonDefaultConfig);
            this.Controls.Add(this.buttonSave);
            this.Controls.Add(this.buttonLoadConfig);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button buttonLoadConfig;
        private System.Windows.Forms.Button buttonSave;
        private System.Windows.Forms.Button buttonDefaultConfig;
        private System.Windows.Forms.Label labelConfigData;
        private System.Windows.Forms.Button buttonGenerate;
    }
}

