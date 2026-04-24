using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using WinFormsApp1.Models;

namespace WinFormsApp1
{
    public partial class GroceryList : Form
    {
        public GroceryList()
        {
            InitializeComponent();
        }

        private void GroceryList_Load(object sender, EventArgs e)
        {
            LoadCategoriesComboBox();
            LoadCategoriesItemComboBox();
            LoadCategoriesEdit();

            if (comboBoxCategoryItem.SelectedItem != null)
            {
                var firstCategory = (CategoryT)comboBoxCategoryItem.SelectedItem;
                LoadGroceryItems(firstCategory.CategoryId);
            }
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void DataGridViewCategories_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

            using (var db = new AppDbContext())
            {
                var newItem = new GroceryItemT
                {
                    ProdName = txtItemName.Text,
                    Price = Math.Round(double.Parse(txtPrice.Text), 2),
                    CategoryId = (int)comboBoxCategory.SelectedValue
                };

                db.GroceryItemT.Add(newItem);
                db.SaveChanges();
                MessageBox.Show("Item added successfully!");
                LoadGroceryItems(newItem.CategoryId);
            }

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private void LoadCategoriesComboBox()
        {
            using (var db = new AppDbContext())
            {
                var categories = db.CategoryT.ToList();

                comboBoxCategory.DataSource = categories;
                comboBoxCategory.DisplayMember = "CategoryName";  
                comboBoxCategory.ValueMember = "CategoryId";     
            }
        }

        private void LoadCategoriesItemComboBox()
        {
            using (var db = new AppDbContext())
            {
                var categories = db.CategoryT.ToList();

                comboBoxCategoryItem.DataSource = categories;
                comboBoxCategoryItem.DisplayMember = "CategoryName"; 
                comboBoxCategoryItem.ValueMember = "CategoryId";      
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void listBox1_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            if (listBoxItems.SelectedItem == null) return;

            string selectedProdName = listBoxItems.SelectedItem.ToString();

            using (var db = new AppDbContext())
            {
                var item = db.GroceryItemT
                    .FirstOrDefault(g => g.ProdName == selectedProdName);

                if (item != null)
                {
                    txtItemNameEdit.Text = item.ProdName;
                    txtPriceEdit.Text = item.Price.ToString();
                    comboBoxEdit.SelectedValue = item.CategoryId;
                }
            }
        }

        private void LoadGroceryItems(int categoryId)
        {
            using (var db = new AppDbContext())
            {
                var groceryItems = db.GroceryItemT
                    .Where(g => g.CategoryId == categoryId)
                    .Select(g => g.ProdName)
                    .ToList();

                listBoxItems.DataSource = groceryItems;
            }
        }

        private void comboBoxCategoryItem_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBoxCategoryItem.SelectedItem == null) return;

            var selectedCategory = (CategoryT)comboBoxCategoryItem.SelectedItem;
            LoadGroceryItems(selectedCategory.CategoryId);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (listBoxItems.SelectedItem == null)
            {
                MessageBox.Show("Please select an item to remove.");
                return;
            }

            string selectedItem = listBoxItems.SelectedItem.ToString();

            var confirm = MessageBox.Show($"Are you sure you want to remove {selectedItem}?",
                "Confirm Delete", MessageBoxButtons.YesNo);

            if (confirm == DialogResult.Yes)
            {
                using (var db = new AppDbContext())
                {
                    var item = db.GroceryItemT
                        .FirstOrDefault(g => g.ProdName == selectedItem);

                    if (item != null)
                    {
                        db.GroceryItemT.Remove(item);
                        db.SaveChanges();
                        MessageBox.Show("Item removed successfully!");

                        var selectedCategory = (CategoryT)comboBoxCategoryItem.SelectedItem;
                        LoadGroceryItems(selectedCategory.CategoryId);
                    }
                }
            }
        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void editButton_Click(object sender, EventArgs e)
        {
            if (listBoxItems.SelectedItem == null)
            {
                MessageBox.Show("Please select an item to edit.");
                return;
            }

            if (string.IsNullOrEmpty(txtItemNameEdit.Text) || string.IsNullOrEmpty(txtPriceEdit.Text))
            {
                MessageBox.Show("Please fill in all fields.");
                return;
            }

            if (!double.TryParse(txtPriceEdit.Text, out double quantity))
            {
                MessageBox.Show("Quantity must be a valid number.");
                return;
            }

            string selectedProdName = listBoxItems.SelectedItem.ToString();

            using (var db = new AppDbContext())
            {
                var item = db.GroceryItemT
                    .FirstOrDefault(g => g.ProdName == selectedProdName);

                if (item != null)
                {
                    item.ProdName = txtItemNameEdit.Text;
                    item.Price = quantity;
                    item.CategoryId = (int)comboBoxEdit.SelectedValue;

                    db.SaveChanges();
                    MessageBox.Show("Item updated successfully!");

                    comboBoxCategoryItem.SelectedValue = item.CategoryId;

                    var selectedCategory = (CategoryT)comboBoxEdit.SelectedItem;
                    LoadGroceryItems(selectedCategory.CategoryId);
                }
            }
        }

        private void LoadCategoriesEdit()
        {
            using (var db = new AppDbContext())
            {
                var categories = db.CategoryT.ToList();

                comboBoxEdit.DataSource = categories;
                comboBoxEdit.DisplayMember = "CategoryName";
                comboBoxEdit.ValueMember = "CategoryId"; 
            }
        }
    }
}
