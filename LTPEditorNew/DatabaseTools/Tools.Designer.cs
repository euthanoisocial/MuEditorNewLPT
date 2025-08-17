namespace LTPEditorNew
{
    partial class Tools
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Tools));
            this.dbConverterBtn = new System.Windows.Forms.Button();
            this.dbClearBtn = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // dbConverterBtn
            // 
            this.dbConverterBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.dbConverterBtn.Location = new System.Drawing.Point(12, 12);
            this.dbConverterBtn.Name = "dbConverterBtn";
            this.dbConverterBtn.Size = new System.Drawing.Size(221, 60);
            this.dbConverterBtn.TabIndex = 9;
            this.dbConverterBtn.Text = "Database Converter";
            this.dbConverterBtn.UseVisualStyleBackColor = true;
            this.dbConverterBtn.Click += new System.EventHandler(this.dbConverterBtn_Click);
            // 
            // dbClearBtn
            // 
            this.dbClearBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.dbClearBtn.Location = new System.Drawing.Point(255, 12);
            this.dbClearBtn.Name = "dbClearBtn";
            this.dbClearBtn.Size = new System.Drawing.Size(221, 60);
            this.dbClearBtn.TabIndex = 10;
            this.dbClearBtn.Text = "Clear Database";
            this.dbClearBtn.UseVisualStyleBackColor = true;
            this.dbClearBtn.Click += new System.EventHandler(this.dbClearBtn_Click);
            // 
            // Tools
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(488, 247);
            this.Controls.Add(this.dbClearBtn);
            this.Controls.Add(this.dbConverterBtn);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "Tools";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "LTPEditor :: Tools";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.Tools_FormClosed);
            this.Load += new System.EventHandler(this.Tools_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button dbConverterBtn;
        private System.Windows.Forms.Button dbClearBtn;
    }
}