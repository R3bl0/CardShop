using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MAS_32_Laskowski_Michał_s27642.Models
{
    public class ProductOrder
    {
        [Key]
        public int Id { get; set; }
        public int ProductId { get; set; }
        public Product Product { get; set; }
        public int OrderId { get; set; }
        public Order Order { get; set; }
        public int Quantity { get; set; } = 1;

        public ProductOrder()
        {
            
        }
        public ProductOrder(Product product, Order order, int quantity)
        {
            this.Quantity = quantity;
            SetOrder(order);
            SetProduct(product);
        }

        public Product GetProduct()
        {
            return Product;
        }
        public void SetProduct(Product product)
        {
            if (Product != null)
            {
                Product.RemoveProductOrder(this);
            }
            Product = product;
            Product.AddProductOrder(this);
        }
        public Order GetOrder()
        {
            return Order;
        }
        public void SetOrder(Order order)
        {
            if (Order != null)
            {
                Order.RemoveProductOrder(this);
            }
            Order = order;
            Order.AddProductOrder(this);
        }
        public void Remove()
        {
            Order.RemoveProductOrder(this);
            Product.RemoveProductOrder(this);
        }
    }
}
