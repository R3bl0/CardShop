using MAS_32_Laskowski_Michał_s27642.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MAS_32_Laskowski_Michał_s27642.Forms
{
    public partial class OrderDetailsForm : Form
    {
        private Order _order;
        private AppDbContext _dbContext;
        private OrderForm _orderForm;
        public OrderDetailsForm(AppDbContext dbContext, Order order, OrderForm orderForm)
        {
            InitializeComponent();
            _order = order;
            _dbContext = dbContext;
            _orderForm = orderForm;
            _order = _dbContext.Orders
                .Include(o => o.ProductOrders)
                    .ThenInclude(po => po.Product)
                .FirstOrDefault(o => o.Id == order.Id);
            OrderDetailsList.Columns.Add("Produkt", 260);
            OrderDetailsList.Columns.Add("Ilość", 210);
            OrderDetailsList.OwnerDraw = true;
            OrderDetailsList.DrawItem += (s, e) => e.DrawDefault = true;
            OrderDetailsList.DrawSubItem += (s, e) => e.DrawDefault = true;

            OrderDetailsList.DrawColumnHeader += (s, e) =>
            {
                using (var headerFont = new Font("Segoe UI", 12, FontStyle.Bold))
                {
                    e.Graphics.FillRectangle(Brushes.LightGray, e.Bounds);
                    TextRenderer.DrawText(e.Graphics, e.Header.Text, headerFont, e.Bounds, Color.Black);
                }
            };
            foreach (var productOrder in order.GetProductOrders())
            {
                var item = new ListViewItem(productOrder.GetProduct().Name);
                item.SubItems.Add(productOrder.Quantity.ToString());
                item.Tag = productOrder;
                OrderDetailsList.Items.Add(item);
            }
        }
        public void RefreshProductList()
        {
            OrderDetailsList.Items.Clear();
            foreach (var productOrder in _order.GetProductOrders())
            {
                var item = new ListViewItem(productOrder.GetProduct().Name);
                item.SubItems.Add(productOrder.Quantity.ToString());
                item.Tag = productOrder;
                OrderDetailsList.Items.Add(item);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void OrderDetailsList_MouseDoubleClick(object sender, MouseEventArgs e)
        {

        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (OrderDetailsList.SelectedItems.Count == 0)
            {
                MessageBox.Show("Wybierz produkt z listy.", "Brak wyboru", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var selectedItem = OrderDetailsList.SelectedItems[0];
            var selectedProduct = (ProductOrder)selectedItem.Tag;

            var quantityForm = new ChangeQuantityForm(_dbContext, selectedProduct,_order,_orderForm, this);
            quantityForm.ShowDialog();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (OrderDetailsList.SelectedItems.Count == 0)
            {
                MessageBox.Show("Wybierz produkt z listy.", "Brak wyboru", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var selectedItem = OrderDetailsList.SelectedItems[0];
            var selectedProduct = (ProductOrder)selectedItem.Tag;
            selectedProduct.Remove();
            _order.ChangeStatus(OrderStatus.Edited);
            RefreshProductList();
            _orderForm.RefreshOrderList();
            _dbContext.SaveChanges();
        }
    }
}
