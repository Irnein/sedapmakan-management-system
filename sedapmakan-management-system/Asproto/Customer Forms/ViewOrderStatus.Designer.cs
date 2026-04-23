namespace Asproto
{
    partial class ViewOrderStatus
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
            this.orderstatdataview = new System.Windows.Forms.DataGridView();
            this.cmborderstat = new System.Windows.Forms.ComboBox();
            this.btnreqrefund = new System.Windows.Forms.Button();
            this.txtReason = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.orderstatdataview)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // orderstatdataview
            // 
            this.orderstatdataview.AllowUserToAddRows = false;
            this.orderstatdataview.AllowUserToResizeColumns = false;
            this.orderstatdataview.AllowUserToResizeRows = false;
            this.orderstatdataview.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.orderstatdataview.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(234)))), ((int)(((byte)(219)))));
            this.orderstatdataview.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.orderstatdataview.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.orderstatdataview.Location = new System.Drawing.Point(0, 124);
            this.orderstatdataview.Margin = new System.Windows.Forms.Padding(2);
            this.orderstatdataview.MultiSelect = false;
            this.orderstatdataview.Name = "orderstatdataview";
            this.orderstatdataview.ReadOnly = true;
            this.orderstatdataview.RowHeadersWidth = 62;
            this.orderstatdataview.RowTemplate.Height = 28;
            this.orderstatdataview.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.orderstatdataview.Size = new System.Drawing.Size(824, 454);
            this.orderstatdataview.TabIndex = 0;
            this.orderstatdataview.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.orderstatdataview_CellContentClick);
            // 
            // cmborderstat
            // 
            this.cmborderstat.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(88)))), ((int)(((byte)(67)))), ((int)(((byte)(24)))));
            this.cmborderstat.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmborderstat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmborderstat.Font = new System.Drawing.Font("Palatino Linotype", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmborderstat.ForeColor = System.Drawing.Color.Cornsilk;
            this.cmborderstat.FormattingEnabled = true;
            this.cmborderstat.Location = new System.Drawing.Point(22, 53);
            this.cmborderstat.Margin = new System.Windows.Forms.Padding(2);
            this.cmborderstat.Name = "cmborderstat";
            this.cmborderstat.Size = new System.Drawing.Size(181, 30);
            this.cmborderstat.TabIndex = 1;
            this.cmborderstat.SelectedIndexChanged += new System.EventHandler(this.cmborderstat_SelectedIndexChanged);
            // 
            // btnreqrefund
            // 
            this.btnreqrefund.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(88)))), ((int)(((byte)(67)))), ((int)(((byte)(24)))));
            this.btnreqrefund.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnreqrefund.Font = new System.Drawing.Font("Palatino Linotype", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnreqrefund.ForeColor = System.Drawing.Color.Cornsilk;
            this.btnreqrefund.Location = new System.Drawing.Point(594, 93);
            this.btnreqrefund.Margin = new System.Windows.Forms.Padding(2);
            this.btnreqrefund.Name = "btnreqrefund";
            this.btnreqrefund.Size = new System.Drawing.Size(181, 36);
            this.btnreqrefund.TabIndex = 2;
            this.btnreqrefund.Text = "Request refund";
            this.btnreqrefund.UseVisualStyleBackColor = false;
            this.btnreqrefund.Click += new System.EventHandler(this.btnreqrefund_Click);
            // 
            // txtReason
            // 
            this.txtReason.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(234)))), ((int)(((byte)(219)))));
            this.txtReason.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtReason.Location = new System.Drawing.Point(545, 11);
            this.txtReason.Margin = new System.Windows.Forms.Padding(2);
            this.txtReason.Multiline = true;
            this.txtReason.Name = "txtReason";
            this.txtReason.Size = new System.Drawing.Size(268, 66);
            this.txtReason.TabIndex = 5;
            this.txtReason.TextChanged += new System.EventHandler(this.txtReason_TextChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(234)))), ((int)(((byte)(219)))));
            this.label2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label2.Font = new System.Drawing.Font("Palatino Linotype", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(88)))), ((int)(((byte)(67)))), ((int)(((byte)(24)))));
            this.label2.Location = new System.Drawing.Point(370, 7);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(171, 22);
            this.label2.TabIndex = 6;
            this.label2.Text = "Reason for cancelling:";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Dock = System.Windows.Forms.DockStyle.Top;
            this.pictureBox1.Image = global::Asproto.Properties.Resources.bgimage1;
            this.pictureBox1.Location = new System.Drawing.Point(0, 0);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(2);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(824, 194);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 10;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // ViewOrderStatus
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(824, 578);
            this.Controls.Add(this.btnreqrefund);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.cmborderstat);
            this.Controls.Add(this.orderstatdataview);
            this.Controls.Add(this.txtReason);
            this.Controls.Add(this.pictureBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "ViewOrderStatus";
            this.Text = "ViewOrderStatus";
            this.Load += new System.EventHandler(this.ViewOrderStatus_Load);
            ((System.ComponentModel.ISupportInitialize)(this.orderstatdataview)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView orderstatdataview;
        private System.Windows.Forms.ComboBox cmborderstat;
        private System.Windows.Forms.Button btnreqrefund;
        private System.Windows.Forms.TextBox txtReason;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}