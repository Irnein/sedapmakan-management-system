namespace Asproto.Customer_class
{
    partial class ChefPage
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
            this.csidepanel = new System.Windows.Forms.Panel();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.btnlgout = new System.Windows.Forms.Button();
            this.btnupdprf = new System.Windows.Forms.Button();
            this.btnvieworders = new System.Windows.Forms.Button();
            this.btnMenuManager = new System.Windows.Forms.Button();
            this.mainPanel = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.csidepanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.mainPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // csidepanel
            // 
            this.csidepanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(234)))), ((int)(((byte)(219)))));
            this.csidepanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.csidepanel.Controls.Add(this.pictureBox2);
            this.csidepanel.Controls.Add(this.btnlgout);
            this.csidepanel.Controls.Add(this.btnupdprf);
            this.csidepanel.Controls.Add(this.btnvieworders);
            this.csidepanel.Controls.Add(this.btnMenuManager);
            this.csidepanel.Dock = System.Windows.Forms.DockStyle.Left;
            this.csidepanel.Location = new System.Drawing.Point(0, 0);
            this.csidepanel.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.csidepanel.Name = "csidepanel";
            this.csidepanel.Size = new System.Drawing.Size(201, 614);
            this.csidepanel.TabIndex = 1;
            this.csidepanel.Paint += new System.Windows.Forms.PaintEventHandler(this.csidepanel_Paint);
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = global::Asproto.Properties.Resources.sedapmakanLOGO;
            this.pictureBox2.Location = new System.Drawing.Point(2, 0);
            this.pictureBox2.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(197, 193);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox2.TabIndex = 9;
            this.pictureBox2.TabStop = false;
            // 
            // btnlgout
            // 
            this.btnlgout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(88)))), ((int)(((byte)(67)))), ((int)(((byte)(24)))));
            this.btnlgout.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.btnlgout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnlgout.Font = new System.Drawing.Font("Palatino Linotype", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnlgout.ForeColor = System.Drawing.Color.Cornsilk;
            this.btnlgout.Location = new System.Drawing.Point(-7, 510);
            this.btnlgout.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnlgout.Name = "btnlgout";
            this.btnlgout.Size = new System.Drawing.Size(208, 55);
            this.btnlgout.TabIndex = 7;
            this.btnlgout.Text = "Log Out";
            this.btnlgout.UseVisualStyleBackColor = false;
            this.btnlgout.Click += new System.EventHandler(this.btnlgout_Click);
            // 
            // btnupdprf
            // 
            this.btnupdprf.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(88)))), ((int)(((byte)(67)))), ((int)(((byte)(24)))));
            this.btnupdprf.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.btnupdprf.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnupdprf.Font = new System.Drawing.Font("Palatino Linotype", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnupdprf.ForeColor = System.Drawing.Color.Cornsilk;
            this.btnupdprf.Location = new System.Drawing.Point(-7, 344);
            this.btnupdprf.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnupdprf.Name = "btnupdprf";
            this.btnupdprf.Size = new System.Drawing.Size(208, 55);
            this.btnupdprf.TabIndex = 4;
            this.btnupdprf.Text = "Edit Profile";
            this.btnupdprf.UseVisualStyleBackColor = false;
            this.btnupdprf.Click += new System.EventHandler(this.btnupdprf_Click);
            // 
            // btnvieworders
            // 
            this.btnvieworders.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(88)))), ((int)(((byte)(67)))), ((int)(((byte)(24)))));
            this.btnvieworders.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.btnvieworders.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnvieworders.Font = new System.Drawing.Font("Palatino Linotype", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnvieworders.ForeColor = System.Drawing.Color.Cornsilk;
            this.btnvieworders.Location = new System.Drawing.Point(-7, 285);
            this.btnvieworders.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnvieworders.Name = "btnvieworders";
            this.btnvieworders.Size = new System.Drawing.Size(208, 55);
            this.btnvieworders.TabIndex = 3;
            this.btnvieworders.Text = "View orders";
            this.btnvieworders.UseVisualStyleBackColor = false;
            this.btnvieworders.Click += new System.EventHandler(this.btnvieworders_Click);
            // 
            // btnMenuManager
            // 
            this.btnMenuManager.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(88)))), ((int)(((byte)(67)))), ((int)(((byte)(24)))));
            this.btnMenuManager.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.btnMenuManager.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMenuManager.Font = new System.Drawing.Font("Palatino Linotype", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMenuManager.ForeColor = System.Drawing.Color.Cornsilk;
            this.btnMenuManager.Location = new System.Drawing.Point(-7, 226);
            this.btnMenuManager.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnMenuManager.Name = "btnMenuManager";
            this.btnMenuManager.Size = new System.Drawing.Size(208, 55);
            this.btnMenuManager.TabIndex = 1;
            this.btnMenuManager.Text = "Manage Menu";
            this.btnMenuManager.UseVisualStyleBackColor = false;
            this.btnMenuManager.Click += new System.EventHandler(this.btnMenuManager_Click);
            // 
            // mainPanel
            // 
            this.mainPanel.Controls.Add(this.pictureBox1);
            this.mainPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mainPanel.Location = new System.Drawing.Point(201, 0);
            this.mainPanel.Name = "mainPanel";
            this.mainPanel.Size = new System.Drawing.Size(824, 614);
            this.mainPanel.TabIndex = 4;
            this.mainPanel.Paint += new System.Windows.Forms.PaintEventHandler(this.mainPanel_Paint);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::Asproto.Properties.Resources.bgimage1;
            this.pictureBox1.Location = new System.Drawing.Point(0, 0);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(824, 614);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 1;
            this.pictureBox1.TabStop = false;
            // 
            // ChefPage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1025, 614);
            this.Controls.Add(this.mainPanel);
            this.Controls.Add(this.csidepanel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "ChefPage";
            this.Text = "ChefPage";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.ChefPage_FormClosed);
            this.Load += new System.EventHandler(this.ChefPage_Load);
            this.csidepanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.mainPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel csidepanel;
        private System.Windows.Forms.Button btnlgout;
        private System.Windows.Forms.Button btnupdprf;
        private System.Windows.Forms.Button btnvieworders;
        private System.Windows.Forms.Button btnMenuManager;
        private System.Windows.Forms.Panel mainPanel;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.PictureBox pictureBox2;
    }
}