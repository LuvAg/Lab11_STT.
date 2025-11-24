using System;
using System.Drawing;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    
    public class OrderEventArgs : EventArgs
    {
        public string Customer { get; }
        public string Product { get; }
        public int Quantity { get; }
        public bool Express { get; }
        public OrderEventArgs(string customer, string product, int quantity, bool express)
            => (Customer, Product, Quantity, Express) = (customer, product, quantity, express);
    }

    
    public class ShipEventArgs : EventArgs
    {
        public string Product { get; }
        public bool Express { get; }
        public ShipEventArgs(string product, bool express)
            => (Product, Express) = (product, express);
    }

    public class OrderPipelineForm : Form
    {
        // UI
        private TextBox txtCustomer;
        private ComboBox cmbProduct;
        private NumericUpDown numQuantity;
        private Button btnProcessOrder;
        private Button btnShipOrder;
        private CheckBox chkExpress;
        private Label lblStatus;

        // Events
        public event EventHandler<OrderEventArgs> OrderCreated;
        public event EventHandler<OrderEventArgs> OrderRejected;
        public event EventHandler<OrderEventArgs> OrderConfirmed;
        public event EventHandler<ShipEventArgs> OrderShipped;

        // State tracking
        private bool lastOrderConfirmed = false;
        private OrderEventArgs lastOrder = null;

        public OrderPipelineForm()
        {
            Text = "OrderPipeline";
            ClientSize = new Size(420, 200);
            InitializeControls();
            WireInitialSubscribers();
        }

        private void InitializeControls()
        {
            var lblCustomer = new Label { Text = "Customer:", Location = new Point(10, 14), AutoSize = true };
            txtCustomer = new TextBox { Location = new Point(90, 10), Width = 300 };

            var lblProduct = new Label { Text = "Product:", Location = new Point(10, 44), AutoSize = true };
            cmbProduct = new ComboBox { Location = new Point(90, 40), Width = 180, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbProduct.Items.AddRange(new[] { "Laptop", "Mouse", "Keyboard" });
            cmbProduct.SelectedIndex = 0;

            var lblQty = new Label { Text = "Quantity:", Location = new Point(10, 74), AutoSize = true };
            numQuantity = new NumericUpDown { Location = new Point(90, 70), Width = 80, Minimum = 0, Maximum = 100, Value = 1 };

            chkExpress = new CheckBox { Text = "Express", Location = new Point(190, 72), AutoSize = true };

            btnProcessOrder = new Button { Text = "Process Order", Location = new Point(10, 110), Width = 140 };
            btnProcessOrder.Click += BtnProcessOrder_Click;

            btnShipOrder = new Button { Text = "Ship Order", Location = new Point(160, 110), Width = 140 };
            btnShipOrder.Click += BtnShipOrder_Click;

            lblStatus = new Label { Text = "Ready", Location = new Point(10, 150), Width = 380, AutoSize = false };

            Controls.AddRange(new Control[] {
                lblCustomer, txtCustomer,
                lblProduct, cmbProduct,
                lblQty, numQuantity,
                chkExpress,
                btnProcessOrder, btnShipOrder,
                lblStatus
            });
        }

        private void WireInitialSubscribers()
        {
            OrderCreated += ValidateOrder;
            OrderCreated += DisplayOrderInfo;

            OrderRejected += ShowRejection;

            OrderConfirmed += ShowConfirmation;

            OrderShipped += ShowDispatch;
        }

        private void BtnProcessOrder_Click(object sender, EventArgs e)
        {
            // create args and raise OrderCreated
            var customer = txtCustomer.Text.Trim();
            var product = cmbProduct.SelectedItem?.ToString() ?? string.Empty;
            var quantity = (int)numQuantity.Value;
            var express = chkExpress.Checked;

            var args = new OrderEventArgs(customer, product, quantity, express);
            OnOrderCreated(args);
        }

        protected virtual void OnOrderCreated(OrderEventArgs e)
        {
            OrderCreated?.Invoke(this, e);
        }

        private void ValidateOrder(object sender, OrderEventArgs e)
        {
            if (e.Quantity > 0)
            {
                lblStatus.Text = "Validated";
                OnOrderConfirmed(e);
            }
            else
            {
                OnOrderRejected(e);
            }
        }

        private void DisplayOrderInfo(object sender, OrderEventArgs e)
        {
            var summary = $"Order Summary:\nCustomer: {e.Customer}\nProduct: {e.Product}\nQuantity: {e.Quantity}\nExpress: {e.Express}";
            MessageBox.Show(summary, "Order Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        protected virtual void OnOrderRejected(OrderEventArgs e)
        {
            OrderRejected?.Invoke(this, e);
        }

        private void ShowRejection(object sender, OrderEventArgs e)
        {
            lblStatus.Text = "Order Invalid – Please retry";
            lastOrderConfirmed = false;
            lastOrder = e;
        }

        protected virtual void OnOrderConfirmed(OrderEventArgs e)
        {
            OrderConfirmed?.Invoke(this, e);
        }

        private void ShowConfirmation(object sender, OrderEventArgs e)
        {
            lblStatus.Text = $"Order Processed Successfully for {e.Customer}";
            lastOrderConfirmed = true;
            lastOrder = e;
        }

        private void BtnShipOrder_Click(object sender, EventArgs e)
        {
            if (!lastOrderConfirmed || lastOrder == null)
            {
                MessageBox.Show("No confirmed order to ship. Please process a valid order first.", "Cannot Ship", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var shipArgs = new ShipEventArgs(lastOrder.Product, chkExpress.Checked);

            OrderShipped -= NotifyCourier;
            if (chkExpress.Checked)
            {
                OrderShipped += NotifyCourier;
            }

            OnOrderShipped(shipArgs);
        }

        protected virtual void OnOrderShipped(ShipEventArgs e)
        {
            OrderShipped?.Invoke(this, e);
        }

        private void ShowDispatch(object sender, ShipEventArgs e)
        {
            lblStatus.Text = $"Product dispatched: {e.Product}";
        }

        private void NotifyCourier(object sender, ShipEventArgs e)
        {
            if (e.Express)
            {
                MessageBox.Show("Express delivery initiated!", "Courier Notification",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}