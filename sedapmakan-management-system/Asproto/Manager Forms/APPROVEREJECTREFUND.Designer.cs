namespace Asproto
{
    partial class APPROVEREJECTREFUND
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            this.dgvRefunds = new System.Windows.Forms.DataGridView();
            this.btnApproveSelected = new System.Windows.Forms.Button();
            this.btnRejectSelected = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRefunds)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvRefunds
            // 
            this.dgvRefunds.AllowUserToAddRows = false;
            this.dgvRefunds.AllowUserToResizeColumns = false;
            this.dgvRefunds.AllowUserToResizeRows = false;
            this.dgvRefunds.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRefunds.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(234)))), ((int)(((byte)(219)))));
            this.dgvRefunds.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(234)))), ((int)(((byte)(219)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvRefunds.DefaultCellStyle = dataGridViewCellStyle1;
            this.dgvRefunds.Dock = System.Windows.Forms.DockStyle.Top;
            this.dgvRefunds.Location = new System.Drawing.Point(0, 0);
            this.dgvRefunds.MultiSelect = false;
            this.dgvRefunds.Name = "dgvRefunds";
            this.dgvRefunds.ReadOnly = true;
            this.dgvRefunds.RowHeadersWidth = 62;
            this.dgvRefunds.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRefunds.Size = new System.Drawing.Size(824, 455);
            this.dgvRefunds.TabIndex = 2;
            this.dgvRefunds.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvRefunds_CellContentClick);
            // 
            // btnApproveSelected
            // 
            this.btnApproveSelected.BackColor = System.Drawing.Color.Green;
            this.btnApproveSelected.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnApproveSelected.Font = new System.Drawing.Font("Palatino Linotype", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnApproveSelected.ForeColor = System.Drawing.Color.Cornsilk;
            this.btnApproveSelected.Location = new System.Drawing.Point(105, 493);
            this.btnApproveSelected.Name = "btnApproveSelected";
            this.btnApproveSelected.Size = new System.Drawing.Size(236, 47);
            this.btnApproveSelected.TabIndex = 3;
            this.btnApproveSelected.Text = "Approve Selected";
            this.btnApproveSelected.UseVisualStyleBackColor = false;
            this.btnApproveSelected.Click += new System.EventHandler(this.btnApproveSelected_Click);
            // 
            // btnRejectSelected
            // 
            this.btnRejectSelected.BackColor = System.Drawing.Color.Maroon;
            this.btnRejectSelected.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRejectSelected.Font = new System.Drawing.Font("Palatino Linotype", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRejectSelected.ForeColor = System.Drawing.Color.Cornsilk;
            this.btnRejectSelected.Location = new System.Drawing.Point(469, 493);
            this.btnRejectSelected.Name = "btnRejectSelected";
            this.btnRejectSelected.Size = new System.Drawing.Size(236, 47);
            this.btnRejectSelected.TabIndex = 4;
            this.btnRejectSelected.Text = "Reject Selected";
            this.btnRejectSelected.UseVisualStyleBackColor = false;
            this.btnRejectSelected.Click += new System.EventHandler(this.btnRejectSelected_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pictureBox1.Image = global::Asproto.Properties.Resources.bgimage1;
            this.pictureBox1.Location = new System.Drawing.Point(0, 0);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(2);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(824, 578);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 16;
            this.pictureBox1.TabStop = false;
            // 
            // APPROVEREJECTREFUND
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(824, 578);
            this.Controls.Add(this.btnRejectSelected);
            this.Controls.Add(this.btnApproveSelected);
            this.Controls.Add(this.dgvRefunds);
            this.Controls.Add(this.pictureBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "APPROVEREJECTREFUND";
            this.Text = "APPROVEREJECTREFUND";
            this.Load += new System.EventHandler(this.APPROVEREJECTREFUND_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvRefunds)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.DataGridView dgvRefunds;
        private System.Windows.Forms.Button btnApproveSelected;
        private System.Windows.Forms.Button btnRejectSelected;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}