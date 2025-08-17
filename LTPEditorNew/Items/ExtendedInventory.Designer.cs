namespace LTPEditorNew
{
    partial class ExtendedInventory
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ExtendedInventory));
            this.InventoryFirstBox = new System.Windows.Forms.PictureBox();
            this.InventorySecondBox = new System.Windows.Forms.PictureBox();
            this.InventoryStoreBox = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.InventoryFirstBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.InventorySecondBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.InventoryStoreBox)).BeginInit();
            this.SuspendLayout();
            // 
            // InventoryFirstBox
            // 
            this.InventoryFirstBox.BackColor = System.Drawing.Color.Black;
            this.InventoryFirstBox.Location = new System.Drawing.Point(19, 65);
            this.InventoryFirstBox.Name = "InventoryFirstBox";
            this.InventoryFirstBox.Size = new System.Drawing.Size(260, 132);
            this.InventoryFirstBox.TabIndex = 0;
            this.InventoryFirstBox.TabStop = false;
            this.InventoryFirstBox.Tag = "0";
            this.InventoryFirstBox.MouseClick += new System.Windows.Forms.MouseEventHandler(this.pictureBox_MouseClick);
            this.InventoryFirstBox.MouseMove += new System.Windows.Forms.MouseEventHandler(this.DrawToolTip);
            // 
            // InventorySecondBox
            // 
            this.InventorySecondBox.BackColor = System.Drawing.Color.Black;
            this.InventorySecondBox.Location = new System.Drawing.Point(19, 202);
            this.InventorySecondBox.Name = "InventorySecondBox";
            this.InventorySecondBox.Size = new System.Drawing.Size(260, 132);
            this.InventorySecondBox.TabIndex = 1;
            this.InventorySecondBox.TabStop = false;
            this.InventorySecondBox.Tag = "1";
            this.InventorySecondBox.MouseClick += new System.Windows.Forms.MouseEventHandler(this.pictureBox_MouseClick);
            this.InventorySecondBox.MouseMove += new System.Windows.Forms.MouseEventHandler(this.DrawToolTip);
            // 
            // InventoryStoreBox
            // 
            this.InventoryStoreBox.BackColor = System.Drawing.Color.Black;
            this.InventoryStoreBox.Location = new System.Drawing.Point(19, 417);
            this.InventoryStoreBox.Name = "InventoryStoreBox";
            this.InventoryStoreBox.Size = new System.Drawing.Size(260, 132);
            this.InventoryStoreBox.TabIndex = 2;
            this.InventoryStoreBox.TabStop = false;
            this.InventoryStoreBox.Tag = "2";
            this.InventoryStoreBox.MouseClick += new System.Windows.Forms.MouseEventHandler(this.pictureBox_MouseClick);
            this.InventoryStoreBox.MouseMove += new System.Windows.Forms.MouseEventHandler(this.DrawToolTip);
            // 
            // ExtendedInventory
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.ClientSize = new System.Drawing.Size(297, 608);
            this.Controls.Add(this.InventoryStoreBox);
            this.Controls.Add(this.InventorySecondBox);
            this.Controls.Add(this.InventoryFirstBox);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "ExtendedInventory";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "ExtendedInventory";
            this.MouseClick += new System.Windows.Forms.MouseEventHandler(this.ExtendedInventory_MouseClick);
            this.MouseDown += new System.Windows.Forms.MouseEventHandler(this.ExtendedInventory_MouseDown);
            this.MouseMove += new System.Windows.Forms.MouseEventHandler(this.ExtendedInventory_MouseMove);
            ((System.ComponentModel.ISupportInitialize)(this.InventoryFirstBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.InventorySecondBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.InventoryStoreBox)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox InventoryFirstBox;
        private System.Windows.Forms.PictureBox InventorySecondBox;
        private System.Windows.Forms.PictureBox InventoryStoreBox;
    }
}