using Microsoft.EntityFrameworkCore;
using ShoesProject.Models;

namespace ShoesProject
{
    public partial class FormOrders : Form
    {
        private User _currentUser;

        public FormOrders(User user)
        {
            InitializeComponent();
            _currentUser = user;

            LoadOrders();
        }

        private void LoadOrders()
        {
            try
            {
                using (var db = new ShopDbContext())
                {
                    var orders = db.Orders
                        .Include(o => o.Status)
                        .Select(o => new
                        {
                            o.Id,
                            Дата_заказа = o.OrderDate.ToString("dd.MM.yyyy"),
                            Дата_доставки = o.DeliveryDate.ToString("dd.MM.yyyy"),
                            Статус = o.Status.StatusName,
                            Код = o.Code
                        })
                        .ToList();

                    dgvOrders.DataSource = orders;

                    dgvOrders.Columns["Id"].Visible = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}