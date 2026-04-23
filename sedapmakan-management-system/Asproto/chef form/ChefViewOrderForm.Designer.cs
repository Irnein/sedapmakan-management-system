namespace Asproto.chef
{
    partial class ChefViewOrderForm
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
            this.dgvChefOrders = new System.Windows.Forms.DataGridView();
            this.btnInprog = new System.Windows.Forms.Button();
            this.btnCompleted = new System.Windows.Forms.Button();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvChefOrders)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvChefOrders
            // 
            this.dgvChefOrders.AllowUserToAddRows = false;
            this.dgvChefOrders.AllowUserToResizeColumns = false;
            this.dgvChefOrders.AllowUserToResizeRows = false;
            this.dgvChefOrders.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvChefOrders.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(234)))), ((int)(((byte)(219)))));
            this.dgvChefOrders.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvChefOrders.Dock = System.Windows.Forms.DockStyle.Top;
            this.dgvChefOrders.Location = new System.Drawing.Point(0, 0);
            this.dgvChefOrders.MultiSelect = false;
            this.dgvChefOrders.Name = "dgvChefOrders";
            this.dgvChefOrders.ReadOnly = true;
            this.dgvChefOrders.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvChefOrders.Size = new System.Drawing.Size(824, 480);
            this.dgvChefOrders.TabIndex = 0;
            // 
            // btnInprog
            // 
            this.btnInprog.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(88)))), ((int)(((byte)(67)))), ((int)(((byte)(24)))));
            this.btnInprog.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnInprog.Font = new System.Drawing.Font("Palatino Linotype", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnInprog.ForeColor = System.Drawing.Color.Cornsilk;
            this.btnInprog.Location = new System.Drawing.Point(133, 503);
            this.btnInprog.Name = "btnInprog";
            this.btnInprog.Size = new System.Drawing.Size(204, 45);
            this.btnInprog.TabIndex = 1;
            this.btnInprog.Text = "Mark in progress";
            this.btnInprog.UseVisualStyleBackColor = false;
            this.btnInprog.Click += new System.EventHandler(this.btnInprog_Click);
            // 
            // btnCompleted
            // 
            this.btnCompleted.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(88)))), ((int)(((byte)(67)))), ((int)(((byte)(24)))));
            this.btnCompleted.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCompleted.Font = new System.Drawing.Font("Palatino Linotype", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCompleted.ForeColor = System.Drawing.Color.Cornsilk;
            this.btnCompleted.Location = new System.Drawing.Point(481, 503);
            this.btnCompleted.Name = "btnCompleted";
            this.btnCompleted.Size = new System.Drawing.Size(204, 45);
            this.btnCompleted.TabIndex = 2;
            this.btnCompleted.Text = "Mark completed";
            this.btnCompleted.UseVisualStyleBackColor = false;
            this.btnCompleted.Click += new System.EventHandler(this.btnCompleted_Click);
            // 
            // pictureBox2
            // 
            this.pictureBox2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(234)))), ((int)(((byte)(219)))));
            this.pictureBox2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pictureBox2.Image = global::Asproto.Properties.Resources.bgimage1;
            this.pictureBox2.Location = new System.Drawing.Point(0, 0);
            this.pictureBox2.Margin = new System.Windows.Forms.Padding(2);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(824, 578);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox2.TabIndex = 16;
            this.pictureBox2.TabStop = false;
            // 
            // ChefViewOrderForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(824, 578);
            this.Controls.Add(this.btnCompleted);
            this.Controls.Add(this.btnInprog);
            this.Controls.Add(this.dgvChefOrders);
            this.Controls.Add(this.pictureBox2);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "ChefViewOrderForm";
            this.Text = "ChefViewOrderForm";
            this.Load += new System.EventHandler(this.ChefViewOrderForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvChefOrders)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvChefOrders;
        private System.Windows.Forms.Button btnInprog;
        private System.Windows.Forms.Button btnCompleted;
        private System.Windows.Forms.PictureBox pictureBox2;
    }
}