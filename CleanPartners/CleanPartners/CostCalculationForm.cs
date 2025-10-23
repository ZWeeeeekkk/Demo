using System;
using System.Drawing;
using System.Reflection.Emit;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace CleanPartners
{
    public partial class CostCalculationForm : Form
    {
        private Database database;
        private CostCalculator costCalculator;

        public CostCalculationForm()
        {
            InitializeComponent();
            InitializeForm();
        }

        private void InitializeForm()
        {
            database = new Database();
            costCalculator = new CostCalculator();

            this.Text = "Расчет себестоимости услуг";
            this.BackColor = Color.White;
            this.Font = new Font("Franklin Gothic Medium", 9);
            this.Size = new Size(500, 300);
            this.StartPosition = FormStartPosition.CenterScreen;

            LoadServices();
        }

        private void LoadServices()
        {
            try
            {
                var services = database.GetServices();
                comboBox1.DisplayMember = "Наименование услуги";
                comboBox1.ValueMember = "ID_услуги";
                comboBox1.DataSource = services;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки услуг: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedValue != null)
            {
                int serviceId = (int)comboBox1.SelectedValue;
                decimal cost = costCalculator.CalculateServiceCost(serviceId);

                if (cost >= 0)
                {
                    string serviceName = costCalculator.GetServiceName(serviceId);
                    label3.Text = $"Себестоимость услуги '{serviceName}': {cost:C2}";
                    label3.ForeColor = Color.Green;
                }
                else
                {
                    label3.Text = "Ошибка расчета себестоимости";
                    label3.ForeColor = Color.Red;
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}