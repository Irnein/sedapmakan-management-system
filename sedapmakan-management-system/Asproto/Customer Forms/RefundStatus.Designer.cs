namespace Asproto.ManagerXCustomer
{
    partial class RefundStatus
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
            this.refunddataview = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.cmbrefundstatus = new System.Windows.Forms.ComboBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.refunddataview)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // refunddataview
            // 
            this.refunddataview.AllowUserToAddRows = false;
            this.refunddataview.AllowUserToResizeColumns = false;
            this.refunddataview.AllowUserToResizeRows = false;
            this.refunddataview.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.refunddataview.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(234)))), ((int)(((byte)(219)))));
            this.refunddataview.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.refunddataview.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.refunddataview.Location = new System.Drawing.Point(0, 51);
            this.refunddataview.Margin = new System.Windows.Forms.Padding(2);
            this.refunddataview.MultiSelect = false;
            this.refunddataview.Name = "refunddataview";
            this.refunddataview.ReadOnly = true;
            this.refunddataview.RowHeadersWidth = 62;
            this.refunddataview.RowTemplate.Height = 28;
            this.refunddataview.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.refunddataview.Size = new System.Drawing.Size(809, 490);
            this.refunddataview.TabIndex = 0;
            this.refunddataview.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.refunddataview_CellContentClick);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Palatino Linotype", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(88)))), ((int)(((byte)(67)))), ((int)(((byte)(24)))));
            this.label1.Location = new System.Drawing.Point(302, 9);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(171, 32);
            this.label1.TabIndex = 2;
            this.label1.Text = "Refund Status";
            // 
            // cmbrefundstatus
            // 
            this.cmbrefundstatus.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(88)))), ((int)(((byte)(67)))), ((int)(((byte)(24)))));
            this.cmbrefundstatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbrefundstatus.Font = new System.Drawing.Font("Palatino Linotype", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbrefundstatus.ForeColor = System.Drawing.Color.Cornsilk;
            this.cmbrefundstatus.FormattingEnabled = true;
            this.cmbrefundstatus.Location = new System.Drawing.Point(11, 11);
            this.cmbrefundstatus.Margin = new System.Windows.Forms.Padding(2);
            this.cmbrefundstatus.Name = "cmbrefundstatus";
            this.cmbrefundstatus.Size = new System.Drawing.Size(181, 30);
            this.cmbrefundstatus.TabIndex = 3;
            this.cmbrefundstatus.SelectedIndexChanged += new System.EventHandler(this.cmbrefundstatus_SelectedIndexChanged_1);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Dock = System.Windows.Forms.DockStyle.Top;
            this.pictureBox1.Image = global::Asproto.Properties.Resources.bgimage1;
            this.pictureBox1.Location = new System.Drawing.Point(0, 0);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(2);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(809, 194);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 11;
            this.pictureBox1.TabStop = false;
            // 
            // RefundStatus
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(234)))), ((int)(((byte)(219)))));
            this.ClientSize = new System.Drawing.Size(809, 541);
            this.Controls.Add(this.cmbrefundstatus);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.refunddataview);
            this.Controls.Add(this.pictureBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "RefundStatus";
            this.Text = "RefundStatus";
            this.Load += new System.EventHandler(this.RefundStatus_Load);
            ((System.ComponentModel.ISupportInitialize)(this.refunddataview)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView refunddataview;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cmbrefundstatus;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}