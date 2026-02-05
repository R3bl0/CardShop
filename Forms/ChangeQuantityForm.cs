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
    public partial class ChangeQuantityForm : Form
    {
        private ProductOrder _productOrder;
        private OrderDetailsForm _orderDetailsForm;
        private OrderForm _orderForm;
        private Order _order;
        private AppDbContext _dbContext;
        public ChangeQuantityForm(AppDbContext dbContext, ProductOrder productOrder, Order order, OrderForm orderForm, OrderDetailsForm orderDetailsForm)
        {
            InitializeComponent();
            _dbContext = dbContext;
            _productOrder = productOrder;
            _order = order;
            _orderDetailsForm = orderDetailsForm;
            _orderForm = orderForm;
            _productOrder = _dbContext.ProductOrders
                .Include(po => po.Product)
                .Include(po => po.Order)
                .FirstOrDefault(po => po.Id == productOrder.Id);

            nudQuantity.Value = productOrder.Quantity;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnChange_Click(object sender, EventArgs e)
        {
            _productOrder.Quantity = ((int)nudQuantity.Value);
            Close();
            _orderDetailsForm.RefreshProductList();
            _order.ChangeStatus(OrderStatus.Edited);
            _orderForm.RefreshOrderList();
            _dbContext.SaveChanges();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
