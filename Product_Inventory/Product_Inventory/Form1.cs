using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Product_Inventory.Models;

namespace Product_Inventory
{
    public partial class Form1 : Form
    {
        private List<Product> _products = new();
        private int _nextId = 1;

        public Form1()
        {
            InitializeComponent();
            RefreshGrid();
        }

        private void RefreshGrid()
        {
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = _products;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            var addForm = new AddProductForm();
            if (addForm.ShowDialog() == DialogResult.OK)
            {
                var newProduct = addForm.NewProduct;
                newProduct.Id = _nextId++;
                _products.Add(newProduct);
                RefreshGrid();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
                return;

            var product = (Product)dataGridView1.CurrentRow.DataBoundItem;
            var confirm = MessageBox.Show($"Delete {product.Name}?", "Confirm", MessageBoxButtons.YesNo);

            if (confirm == DialogResult.Yes)
            {
                _products.Remove(product);
                RefreshGrid();
            }
        }
    }
}
