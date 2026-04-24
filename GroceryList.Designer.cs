namespace WinFormsApp1
{
    partial class GroceryList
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GroceryList));
            label9 = new Label();
            panel1 = new Panel();
            label3 = new Label();
            comboBoxCategoryItem = new ComboBox();
            button2 = new Button();
            listBoxItems = new ListBox();
            label17 = new Label();
            panel3 = new Panel();
            comboBoxCategory = new ComboBox();
            addButton = new Button();
            label13 = new Label();
            label12 = new Label();
            txtPrice = new TextBox();
            label11 = new Label();
            txtItemName = new TextBox();
            label10 = new Label();
            editButton = new Button();
            label1 = new Label();
            panel2 = new Panel();
            comboBoxEdit = new ComboBox();
            label2 = new Label();
            label4 = new Label();
            txtPriceEdit = new TextBox();
            label5 = new Label();
            txtItemNameEdit = new TextBox();
            panel1.SuspendLayout();
            panel3.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.BackColor = Color.Transparent;
            label9.Font = new Font("Verdana", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.Location = new Point(352, 9);
            label9.Name = "label9";
            label9.Size = new Size(264, 36);
            label9.TabIndex = 1;
            label9.Text = "Market Central";
            // 
            // panel1
            // 
            panel1.BackColor = Color.Ivory;
            panel1.BackgroundImageLayout = ImageLayout.Center;
            panel1.Controls.Add(label3);
            panel1.Controls.Add(comboBoxCategoryItem);
            panel1.Controls.Add(button2);
            panel1.Controls.Add(listBoxItems);
            panel1.Controls.Add(label17);
            panel1.Location = new Point(334, 68);
            panel1.Name = "panel1";
            panel1.Size = new Size(351, 424);
            panel1.TabIndex = 2;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Verdana", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(57, 78);
            label3.Name = "label3";
            label3.Size = new Size(83, 18);
            label3.TabIndex = 18;
            label3.Text = "Category";
            label3.Click += label3_Click;
            // 
            // comboBoxCategoryItem
            // 
            comboBoxCategoryItem.FormattingEnabled = true;
            comboBoxCategoryItem.Location = new Point(157, 73);
            comboBoxCategoryItem.Name = "comboBoxCategoryItem";
            comboBoxCategoryItem.Size = new Size(151, 28);
            comboBoxCategoryItem.TabIndex = 16;
            comboBoxCategoryItem.SelectedIndexChanged += comboBoxCategoryItem_SelectedIndexChanged;
            // 
            // button2
            // 
            button2.BackColor = Color.Gold;
            button2.Location = new Point(95, 365);
            button2.Name = "button2";
            button2.Size = new Size(146, 37);
            button2.TabIndex = 23;
            button2.Text = "Remove an Item";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // listBoxItems
            // 
            listBoxItems.FormattingEnabled = true;
            listBoxItems.Location = new Point(43, 120);
            listBoxItems.Name = "listBoxItems";
            listBoxItems.Size = new Size(265, 224);
            listBoxItems.TabIndex = 15;
            listBoxItems.SelectedIndexChanged += listBox1_SelectedIndexChanged_1;
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.Font = new Font("Verdana", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label17.Location = new Point(23, 23);
            label17.Name = "label17";
            label17.Size = new Size(203, 34);
            label17.TabIndex = 0;
            label17.Text = "Current List";
            // 
            // panel3
            // 
            panel3.BackColor = Color.Ivory;
            panel3.Controls.Add(comboBoxCategory);
            panel3.Controls.Add(addButton);
            panel3.Controls.Add(label13);
            panel3.Controls.Add(label12);
            panel3.Controls.Add(txtPrice);
            panel3.Controls.Add(label11);
            panel3.Controls.Add(txtItemName);
            panel3.Controls.Add(label10);
            panel3.Location = new Point(12, 68);
            panel3.Name = "panel3";
            panel3.Size = new Size(293, 424);
            panel3.TabIndex = 3;
            // 
            // comboBoxCategory
            // 
            comboBoxCategory.FormattingEnabled = true;
            comboBoxCategory.Location = new Point(33, 283);
            comboBoxCategory.Name = "comboBoxCategory";
            comboBoxCategory.Size = new Size(219, 28);
            comboBoxCategory.TabIndex = 24;
            comboBoxCategory.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // addButton
            // 
            addButton.BackColor = Color.Yellow;
            addButton.Location = new Point(68, 342);
            addButton.Name = "addButton";
            addButton.Size = new Size(146, 37);
            addButton.TabIndex = 22;
            addButton.Text = "Add";
            addButton.UseVisualStyleBackColor = false;
            addButton.Click += button1_Click;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Verdana", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label13.Location = new Point(33, 251);
            label13.Name = "label13";
            label13.Size = new Size(83, 18);
            label13.TabIndex = 21;
            label13.Text = "Category";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Verdana", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label12.Location = new Point(33, 166);
            label12.Name = "label12";
            label12.Size = new Size(48, 18);
            label12.TabIndex = 19;
            label12.Text = "Price";
            // 
            // txtPrice
            // 
            txtPrice.BorderStyle = BorderStyle.FixedSingle;
            txtPrice.Location = new Point(33, 191);
            txtPrice.Multiline = true;
            txtPrice.Name = "txtPrice";
            txtPrice.Size = new Size(219, 37);
            txtPrice.TabIndex = 18;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Verdana", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label11.Location = new Point(33, 83);
            label11.Name = "label11";
            label11.Size = new Size(102, 18);
            label11.TabIndex = 17;
            label11.Text = "Item Name";
            // 
            // txtItemName
            // 
            txtItemName.BorderStyle = BorderStyle.FixedSingle;
            txtItemName.Location = new Point(33, 108);
            txtItemName.Multiline = true;
            txtItemName.Name = "txtItemName";
            txtItemName.Size = new Size(219, 37);
            txtItemName.TabIndex = 16;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Verdana", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.Location = new Point(33, 24);
            label10.Name = "label10";
            label10.Size = new Size(181, 34);
            label10.TabIndex = 15;
            label10.Text = "Add Items";
            label10.Click += label10_Click;
            // 
            // editButton
            // 
            editButton.BackColor = Color.Gold;
            editButton.Location = new Point(57, 342);
            editButton.Name = "editButton";
            editButton.Size = new Size(146, 37);
            editButton.TabIndex = 25;
            editButton.Text = "Edit";
            editButton.UseVisualStyleBackColor = false;
            editButton.Click += editButton_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Verdana", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(16, 29);
            label1.Name = "label1";
            label1.Size = new Size(171, 28);
            label1.TabIndex = 0;
            label1.Text = "Edit an Item";
            label1.Click += label1_Click;
            // 
            // panel2
            // 
            panel2.BackColor = Color.Ivory;
            panel2.BackgroundImageLayout = ImageLayout.Center;
            panel2.Controls.Add(editButton);
            panel2.Controls.Add(comboBoxEdit);
            panel2.Controls.Add(label2);
            panel2.Controls.Add(label4);
            panel2.Controls.Add(txtPriceEdit);
            panel2.Controls.Add(label5);
            panel2.Controls.Add(txtItemNameEdit);
            panel2.Controls.Add(label1);
            panel2.Location = new Point(713, 68);
            panel2.Name = "panel2";
            panel2.Size = new Size(253, 424);
            panel2.TabIndex = 0;
            panel2.Paint += panel2_Paint;
            // 
            // comboBoxEdit
            // 
            comboBoxEdit.FormattingEnabled = true;
            comboBoxEdit.Location = new Point(17, 289);
            comboBoxEdit.Name = "comboBoxEdit";
            comboBoxEdit.Size = new Size(219, 28);
            comboBoxEdit.TabIndex = 30;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Verdana", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(17, 257);
            label2.Name = "label2";
            label2.Size = new Size(83, 18);
            label2.TabIndex = 29;
            label2.Text = "Category";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Verdana", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(17, 172);
            label4.Name = "label4";
            label4.Size = new Size(48, 18);
            label4.TabIndex = 28;
            label4.Text = "Price";
            // 
            // txtPriceEdit
            // 
            txtPriceEdit.BorderStyle = BorderStyle.FixedSingle;
            txtPriceEdit.Location = new Point(17, 197);
            txtPriceEdit.Multiline = true;
            txtPriceEdit.Name = "txtPriceEdit";
            txtPriceEdit.Size = new Size(219, 37);
            txtPriceEdit.TabIndex = 27;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Verdana", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(17, 89);
            label5.Name = "label5";
            label5.Size = new Size(102, 18);
            label5.TabIndex = 26;
            label5.Text = "Item Name";
            // 
            // txtItemNameEdit
            // 
            txtItemNameEdit.BorderStyle = BorderStyle.FixedSingle;
            txtItemNameEdit.Location = new Point(17, 114);
            txtItemNameEdit.Multiline = true;
            txtItemNameEdit.Name = "txtItemNameEdit";
            txtItemNameEdit.Size = new Size(219, 37);
            txtItemNameEdit.TabIndex = 25;
            // 
            // GroceryList
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(978, 501);
            Controls.Add(panel3);
            Controls.Add(panel1);
            Controls.Add(panel2);
            Controls.Add(label9);
            Name = "GroceryList";
            Text = "Grocery List";
            Load += GroceryList_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label label9;
        private Panel panel1;
        private Label label17;
        private Panel panel3;
        private Label label12;
        private TextBox txtPrice;
        private Label label11;
        private TextBox txtItemName;
        private Label label10;
        private Label label13;
        private Button button2;
        private Button addButton;
        private Label label1;
        private Panel panel2;
        private ComboBox comboBoxCategory;
        private ComboBox comboBoxCategoryItem;
        private ListBox listBoxItems;
        private Label label3;
        private Button editButton;
        private ComboBox comboBoxEdit;
        private Label label2;
        private Label label4;
        private TextBox txtPriceEdit;
        private Label label5;
        private TextBox txtItemNameEdit;
    }
}