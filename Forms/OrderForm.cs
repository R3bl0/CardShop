using MAS_32_Laskowski_Michał_s27642.Forms;
using Microsoft.EntityFrameworkCore;

namespace MAS_32_Laskowski_Michał_s27642
{
    public partial class OrderForm : Form
    {
        AppDbContext _dbContext;
        public OrderForm(AppDbContext dbContext)
        {
            InitializeComponent();
            _dbContext = dbContext;
            OrderList.Columns.Add("Nazwisko pracownika", 250);
            OrderList.Columns.Add("Data", 170);
            OrderList.Columns.Add("Status", 170);
            OrderList.OwnerDraw = true;
            OrderList.DrawItem += (s, e) => e.DrawDefault = true;
            OrderList.DrawSubItem += (s, e) => e.DrawDefault = true;

            OrderList.DrawColumnHeader += (s, e) =>
            {
                using (var headerFont = new Font("Segoe UI", 12, FontStyle.Bold))
                {
                    e.Graphics.FillRectangle(Brushes.LightGray, e.Bounds);
                    TextRenderer.DrawText(e.Graphics, e.Header.Text, headerFont, e.Bounds, Color.Black);
                }
            };

            RefreshOrderList();
        }

        public void RefreshOrderList()
        {
            OrderList.Items.Clear();
            var orders = _dbContext.Orders
                    .Include(o => o.User)
                    .Include(o => o.ProductOrders)
                        .ThenInclude(po => po.Product)
                    .ToList();
            foreach (var order in _dbContext.Orders.ToList())
            {
                var row = new ListViewItem(order.User.Surname);
                row.SubItems.Add(order.OrderDate.ToString("yyyy-MM-dd"));
                row.SubItems.Add(order.Status.ToString());
                row.Tag = order;
                if (order.Status.Equals(OrderStatus.Registered) || order.Status.Equals(OrderStatus.Edited))
                    OrderList.Items.Add(row);
            }
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnNext_Click_1(object sender, EventArgs e)
        {
            if (OrderList.SelectedItems.Count == 0)
            {
                MessageBox.Show("Wybierz zamówienie z listy.", "Brak wyboru", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var selectedItem = OrderList.SelectedItems[0];
            var selectedOrder = (Order)selectedItem.Tag;

            var detailsForm = new OrderDetailsForm(_dbContext, selectedOrder, this);
            detailsForm.ShowDialog();
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            if (OrderList.SelectedItems.Count == 0)
            {
                MessageBox.Show("Wybierz zamówienie z listy.", "Brak wyboru", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var selectedItem = OrderList.SelectedItems[0];
            var selectedOrder = (Order)selectedItem.Tag;
            selectedOrder.ChangeStatus(OrderStatus.Canceled);
            RefreshOrderList();
            _dbContext.SaveChanges();
        }

        private void btnAccept_Click(object sender, EventArgs e)
        {
            if (OrderList.SelectedItems.Count == 0)
            {
                MessageBox.Show("Wybierz zamówienie z listy.", "Brak wyboru", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var selectedItem = OrderList.SelectedItems[0];
            var selectedOrder = (Order)selectedItem.Tag;
            selectedOrder.ChangeStatus(OrderStatus.Accepted);
            RefreshOrderList();
            _dbContext.SaveChanges();
        }
    }
}
