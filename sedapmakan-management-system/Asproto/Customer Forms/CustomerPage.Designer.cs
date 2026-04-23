namespace Asproto
{
    partial class CustomerPage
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
            this.btnUserProfile = new System.Windows.Forms.Button();
            this.btnCheckBalance = new System.Windows.Forms.Button();
            this.btnrefundstatus = new System.Windows.Forms.Button();
            this.btnsendfeedback = new System.Windows.Forms.Button();
            this.btnViewOrders = new System.Windows.Forms.Button();
            this.btnshowMenupage = new System.Windows.Forms.Button();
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
            this.csidepanel.Controls.Add(this.btnUserProfile);
            this.csidepanel.Controls.Add(this.btnCheckBalance);
            this.csidepanel.Controls.Add(this.btnrefundstatus);
            this.csidepanel.Controls.Add(this.btnsendfeedback);
            this.csidepanel.Controls.Add(this.btnViewOrders);
            this.csidepanel.Controls.Add(this.btnshowMenupage);
            this.csidepanel.Dock = System.Windows.Forms.DockStyle.Left;
            this.csidepanel.Location = new System.Drawing.Point(0, 0);
            this.csidepanel.Margin = new System.Windows.Forms.Padding(2);
            this.csidepanel.Name = "csidepanel";
            this.csidepanel.Size = new System.Drawing.Size(201, 614);
            this.csidepanel.TabIndex = 0;
            this.csidepanel.Paint += new System.Windows.Forms.PaintEventHandler(this.csidepanel_Paint);
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = global::Asproto.Properties.Resources.sedapmakanLOGO;
            this.pictureBox2.Location = new System.Drawing.Point(2, 2);
            this.pictureBox2.Margin = new System.Windows.Forms.Padding(2);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(197, 193);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox2.TabIndex = 8;
            this.pictureBox2.TabStop = false;
            // 
            // btnlgout
            // 
            this.btnlgout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(88)))), ((int)(((byte)(67)))), ((int)(((byte)(24)))));
            this.btnlgout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnlgout.Font = new System.Drawing.Font("Palatino Linotype", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnlgout.ForeColor = System.Drawing.Color.Cornsilk;
            this.btnlgout.Location = new System.Drawing.Point(-8, 551);
            this.btnlgout.Margin = new System.Windows.Forms.Padding(2);
            this.btnlgout.Name = "btnlgout";
            this.btnlgout.Size = new System.Drawing.Size(209, 55);
            this.btnlgout.TabIndex = 7;
            this.btnlgout.Text = "Log Out";
            this.btnlgout.UseVisualStyleBackColor = false;
            this.btnlgout.Click += new System.EventHandler(this.btnlgout_Click);
            // 
            // btnUserProfile
            // 
            this.btnUserProfile.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(88)))), ((int)(((byte)(67)))), ((int)(((byte)(24)))));
            this.btnUserProfile.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUserProfile.Font = new System.Drawing.Font("Palatino Linotype", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUserProfile.ForeColor = System.Drawing.Color.Cornsilk;
            this.btnUserProfile.Location = new System.Drawing.Point(-8, 492);
            this.btnUserProfile.Margin = new System.Windows.Forms.Padding(2);
            this.btnUserProfile.Name = "btnUserProfile";
            this.btnUserProfile.Size = new System.Drawing.Size(209, 55);
            this.btnUserProfile.TabIndex = 6;
            this.btnUserProfile.Text = "Edit Profile";
            this.btnUserProfile.UseVisualStyleBackColor = false;
            this.btnUserProfile.Click += new System.EventHandler(this.btnUserProfile_Click);
            // 
            // btnCheckBalance
            // 
            this.btnCheckBalance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(88)))), ((int)(((byte)(67)))), ((int)(((byte)(24)))));
            this.btnCheckBalance.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCheckBalance.Font = new System.Drawing.Font("Palatino Linotype", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCheckBalance.ForeColor = System.Drawing.Color.Cornsilk;
            this.btnCheckBalance.Location = new System.Drawing.Point(-8, 433);
            this.btnCheckBalance.Margin = new System.Windows.Forms.Padding(2);
            this.btnCheckBalance.Name = "btnCheckBalance";
            this.btnCheckBalance.Size = new System.Drawing.Size(209, 55);
            this.btnCheckBalance.TabIndex = 5;
            this.btnCheckBalance.Text = "Top-Up E-Wallet";
            this.btnCheckBalance.UseVisualStyleBackColor = false;
            this.btnCheckBalance.Click += new System.EventHandler(this.btnCheckBalance_Click);
            // 
            // btnrefundstatus
            // 
            this.btnrefundstatus.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(88)))), ((int)(((byte)(67)))), ((int)(((byte)(24)))));
            this.btnrefundstatus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnrefundstatus.Font = new System.Drawing.Font("Palatino Linotype", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnrefundstatus.ForeColor = System.Drawing.Color.Cornsilk;
            this.btnrefundstatus.Location = new System.Drawing.Point(-8, 374);
            this.btnrefundstatus.Margin = new System.Windows.Forms.Padding(2);
            this.btnrefundstatus.Name = "btnrefundstatus";
            this.btnrefundstatus.Size = new System.Drawing.Size(209, 55);
            this.btnrefundstatus.TabIndex = 4;
            this.btnrefundstatus.Text = "Refund Status";
            this.btnrefundstatus.UseVisualStyleBackColor = false;
            this.btnrefundstatus.Click += new System.EventHandler(this.btnrefundstatus_Click);
            // 
            // btnsendfeedback
            // 
            this.btnsendfeedback.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(88)))), ((int)(((byte)(67)))), ((int)(((byte)(24)))));
            this.btnsendfeedback.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnsendfeedback.Font = new System.Drawing.Font("Palatino Linotype", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnsendfeedback.ForeColor = System.Drawing.Color.Cornsilk;
            this.btnsendfeedback.Location = new System.Drawing.Point(-8, 315);
            this.btnsendfeedback.Margin = new System.Windows.Forms.Padding(2);
            this.btnsendfeedback.Name = "btnsendfeedback";
            this.btnsendfeedback.Size = new System.Drawing.Size(209, 55);
            this.btnsendfeedback.TabIndex = 3;
            this.btnsendfeedback.Text = "Feedback";
            this.btnsendfeedback.UseVisualStyleBackColor = false;
            this.btnsendfeedback.Click += new System.EventHandler(this.btnsendfeedback_Click);
            // 
            // btnViewOrders
            // 
            this.btnViewOrders.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(88)))), ((int)(((byte)(67)))), ((int)(((byte)(24)))));
            this.btnViewOrders.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnViewOrders.Font = new System.Drawing.Font("Palatino Linotype", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnViewOrders.ForeColor = System.Drawing.Color.Cornsilk;
            this.btnViewOrders.Location = new System.Drawing.Point(-8, 256);
            this.btnViewOrders.Margin = new System.Windows.Forms.Padding(2);
            this.btnViewOrders.Name = "btnViewOrders";
            this.btnViewOrders.Size = new System.Drawing.Size(209, 55);
            this.btnViewOrders.TabIndex = 2;
            this.btnViewOrders.Text = "Order Status";
            this.btnViewOrders.UseVisualStyleBackColor = false;
            this.btnViewOrders.Click += new System.EventHandler(this.btnViewOrders_Click);
            // 
            // btnshowMenupage
            // 
            this.btnshowMenupage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(88)))), ((int)(((byte)(67)))), ((int)(((byte)(24)))));
            this.btnshowMenupage.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnshowMenupage.Font = new System.Drawing.Font("Palatino Linotype", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnshowMenupage.ForeColor = System.Drawing.Color.Cornsilk;
            this.btnshowMenupage.Location = new System.Drawing.Point(-8, 197);
            this.btnshowMenupage.Margin = new System.Windows.Forms.Padding(2);
            this.btnshowMenupage.Name = "btnshowMenupage";
            this.btnshowMenupage.Size = new System.Drawing.Size(209, 55);
            this.btnshowMenupage.TabIndex = 1;
            this.btnshowMenupage.Text = "Menu";
            this.btnshowMenupage.UseVisualStyleBackColor = false;
            this.btnshowMenupage.Click += new System.EventHandler(this.btnshowMenupage_Click);
            // 
            // mainPanel
            // 
            this.mainPanel.Controls.Add(this.pictureBox1);
            this.mainPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mainPanel.Location = new System.Drawing.Point(201, 0);
            this.mainPanel.Margin = new System.Windows.Forms.Padding(2);
            this.mainPanel.Name = "mainPanel";
            this.mainPanel.Size = new System.Drawing.Size(824, 614);
            this.mainPanel.TabIndex = 3;
            this.mainPanel.Paint += new System.Windows.Forms.PaintEventHandler(this.mainPanel_Paint);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::Asproto.Properties.Resources.bgimage1;
            this.pictureBox1.Location = new System.Drawing.Point(0, 0);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(2);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(824, 614);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // CustomerPage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1025, 614);
            this.Controls.Add(this.mainPanel);
            this.Controls.Add(this.csidepanel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "CustomerPage";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.CustomerPage_FormClosed);
            this.csidepanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.mainPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel csidepanel;
        private System.Windows.Forms.Panel mainPanel;
        private System.Windows.Forms.Button btnshowMenupage;
        private System.Windows.Forms.Button btnViewOrders;
        private System.Windows.Forms.Button btnsendfeedback;
        private System.Windows.Forms.Button btnrefundstatus;
        private System.Windows.Forms.Button btnCheckBalance;
        private System.Windows.Forms.Button btnUserProfile;
        private System.Windows.Forms.Button btnlgout;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.PictureBox pictureBox2;
    }
}