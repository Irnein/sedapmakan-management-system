using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Asproto.Customer_class
{
    public partial class AddOrEditMenuItemForm : Form
    {
        public AddOrEditMenuItemForm(MenuItemModel item = null)
        {
            InitializeComponent();
            existingItem = item;
        }

        private void AddOrEditMenuItemForm_Load(object sender, EventArgs e)
        {
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            if (existingItem != null)
            {
                // Editing mode – fill fields
                txtName.Text = existingItem.Name;
                txtDesc.Text = existingItem.Description;
                txtCat.Text = existingItem.Category;
                txtPrice.Text = existingItem.Price.ToString("0.00");

                if (existingItem.Status == "Available")
                    radioAvailable.Checked = true;
                else
                    radioUnavailable.Checked = true;

                if (!string.IsNullOrEmpty(existingItem.ImagePath) && System.IO.File.Exists(existingItem.ImagePath))
                {
                    selectedImagePath = existingItem.ImagePath;
                    pictureBox1.Image = new Bitmap(existingItem.ImagePath);
                }
            }
        }
        private string selectedImagePath = "";
        private void pictureBox1_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Title = "Select Menu Image";
                dialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    selectedImagePath = dialog.FileName;
                    pictureBox1.Image = Image.FromFile(selectedImagePath);
                }
            }
        }
        private MenuItemModel existingItem;  // store if editing

     
        private void btnSave_Click(object sender, EventArgs e)
        {
            // Basic validation
            if (string.IsNullOrWhiteSpace(txtName.Text) ||
                string.IsNullOrWhiteSpace(txtDesc.Text) ||
                string.IsNullOrWhiteSpace(txtCat.Text) ||
                string.IsNullOrWhiteSpace(txtPrice.Text) ||
                (!radioAvailable.Checked && !radioUnavailable.Checked))
            {
                MessageBox.Show("Please fill in all required fields.");
                return;
            }

            if (!decimal.TryParse(txtPrice.Text, out decimal price))
            {
                MessageBox.Show("Invalid price format.");
                return;
            }

            string status = radioAvailable.Checked ? "Available" : "Unavailable";

            // ✅ Image validation
            if (string.IsNullOrEmpty(selectedImagePath))
            {
                MessageBox.Show("Please select an image for the menu item.");
                return;
            }

            // ✅ Copy image to /images folder (relative to project startup path)
            string fileName = System.IO.Path.GetFileName(selectedImagePath);
            string imageFolder = Path.Combine(Application.StartupPath, "images");

            if (!Directory.Exists(imageFolder))
                Directory.CreateDirectory(imageFolder); // Make sure folder exists

            string destinationPath = Path.Combine(imageFolder, fileName);

            if (!selectedImagePath.Equals(destinationPath, StringComparison.OrdinalIgnoreCase))
            {
                try
                {
                    File.Copy(selectedImagePath, destinationPath, overwrite: true);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Failed to copy image: " + ex.Message);
                    return;
                }
            }

            // ✅ Build MenuItemModel
            MenuItemModel item = new MenuItemModel
            {
                Name = txtName.Text.Trim(),
                Description = txtDesc.Text.Trim(),
                Category = txtCat.Text.Trim(),
                Price = price,
                Status = status,
                ImagePath = destinationPath  // ← Stored path is the copied destination
            };

            MenuManager manager = new MenuManager();
            bool success;

            if (existingItem == null)
            {
                // ADD
                success = manager.AddMenuItem(item);
                MessageBox.Show(success ? "Menu item added successfully." : "Failed to add menu item.");
            }
            else
            {
                // UPDATE
                item.MenuItemID = existingItem.MenuItemID;
                success = manager.UpdateMenuItem(item);
                MessageBox.Show(success ? "Menu item updated successfully." : "Failed to update menu item.");
            }

            if (success)
                this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }
    }
}
