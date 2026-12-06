
using System;
using System.Drawing;
using System.Windows.Forms;
using System.Data;
using Microsoft.Data.SqlClient;

namespace OnlineShopManagement
{
    public partial class Form1 : Form
    {
        private readonly string connectionString =
    @"Server=localhost\SQLEXPRESS;Database=OnlineShopDB_LR6;Trusted_Connection=True;TrustServerCertificate=True;";
        private TextBox txtCustomer = new TextBox();
        private TextBox txtProduct = new TextBox();
        private DateTimePicker dtpOrderDate = new DateTimePicker();
        private NumericUpDown numPrice = new NumericUpDown();
        private ComboBox cmbStatus = new ComboBox();

        private TextBox txtSearch = new TextBox();
        private ComboBox cmbSearchStatus = new ComboBox();
        private DateTimePicker dtpFrom = new DateTimePicker();
        private DateTimePicker dtpTo = new DateTimePicker();

        private DataGridView dgvOrders = new DataGridView();

        private Button btnAdd = new Button();
        private Button btnUpdate = new Button();
        private Button btnDelete = new Button();
        private Button btnSearch = new Button();
        private Button btnRefresh = new Button();
        private Button btnClear = new Button();
        private Button btnExport = new Button();

        private Label lblStatistics = new Label();

        public Form1()
        {
            InitializeComponent();
            BuildInterface();

            Text = "Облік замовлень — Практична робота №6";

            lblStatistics.Location = new Point(20, 705);
            lblStatistics.Size = new Size(1060, 30);
            lblStatistics.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            lblStatistics.ForeColor = Color.FromArgb(30, 75, 130);

            ClientSize = new Size(1100, 750);
            MinimumSize = new Size(1116, 789);

            Controls.Add(lblStatistics);

            btnAdd.Click += BtnAdd_Click;
            btnUpdate.Click += BtnUpdate_Click;
            btnDelete.Click += BtnDelete_Click;
            btnSearch.Click += BtnSearch_Click;
            btnRefresh.Click += (s, e) => LoadData();
            btnClear.Click += (s, e) => ClearFields();
            btnExport.Click += BtnExport_Click;

            dgvOrders.CellClick += DgvOrders_CellClick;
            
            dgvOrders.CellDoubleClick += DgvOrders_CellDoubleClick;

            dgvOrders.Sorted += (s, e) => ClearFields();

            dgvOrders.DataBindingComplete += (s, e) =>
            {
                UpdateStatistics();
                ClearFields();
            };

            LoadData();
        }

        private void BtnExport_Click(object? sender, EventArgs e)
        {
            if (dgvOrders.Rows.Count == 0)
            {
                MessageBox.Show("Немає даних для експорту!");
                return;
            }

            using SaveFileDialog dialog = new SaveFileDialog();

            dialog.Filter = "CSV файли (*.csv)|*.csv";
            dialog.FileName = "Orders.csv";
            dialog.Title = "Збереження замовлень";

            if (dialog.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                using (var writer = new System.IO.StreamWriter(
                    dialog.FileName, false,
                    new System.Text.UTF8Encoding(true)))
                {
                    writer.WriteLine(
                        "ID;Покупець;Товар;Дата замовлення;Вартість (грн);Статус;Місто");

                    foreach (DataGridViewRow row in dgvOrders.Rows)
                    {
                        if (row.IsNewRow)
                            continue;

                        string[] values = new string[]
                        {
                    Convert.ToString(row.Cells["Id"].Value) ?? "",
                    Convert.ToString(row.Cells["CustomerName"].Value) ?? "",
                    Convert.ToString(row.Cells["ProductName"].Value) ?? "",
                    Convert.ToDateTime(row.Cells["OrderDate"].Value).ToString("dd.MM.yyyy"),
                    Convert.ToDecimal(row.Cells["TotalPrice"].Value).ToString("F2"),
                    Convert.ToString(row.Cells["Status"].Value) ?? "",
                    Convert.ToString(row.Cells["City"].Value) ?? ""
                        };

                        for (int i = 0; i < values.Length; i++)
                        {
                            values[i] = "\"" + values[i].Replace("\"", "\"\"") + "\"";
                        }

                        writer.WriteLine(string.Join(";", values));
                    }
                }

                MessageBox.Show("Замовлення успішно експортовано!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка експорту: " + ex.Message);
            }
        }
        private void DgvOrders_CellDoubleClick(
    object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvOrders.Rows[e.RowIndex];

            using Form details = new Form();

            details.Text = "Детальна інформація про замовлення";
            details.StartPosition = FormStartPosition.CenterParent;
            details.ClientSize = new Size(500, 350);
            details.FormBorderStyle = FormBorderStyle.FixedDialog;
            details.MaximizeBox = false;
            details.MinimizeBox = false;
            details.BackColor = Color.FromArgb(240, 245, 251);
            details.Font = new Font("Segoe UI", 11);

            Label header = new Label
            {
                Text = $"Замовлення №{row.Cells["Id"].Value}",
                Dock = DockStyle.Top,
                Height = 60,
                BackColor = Color.FromArgb(30, 75, 130),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter
            };

            details.Controls.Add(header);

            Label info = new Label
            {
                Location = new Point(25, 80),
                Size = new Size(450, 205),
                Text =
                    $"Покупець: {row.Cells["CustomerName"].Value}\n\n" +
                    $"Товар: {row.Cells["ProductName"].Value}\n\n" +
                    $"Дата: {Convert.ToDateTime(row.Cells["OrderDate"].Value):dd.MM.yyyy}\n\n" +
                    $"Вартість: {Convert.ToDecimal(row.Cells["TotalPrice"].Value):N2} грн\n\n" +
                    $"Статус: {row.Cells["Status"].Value}"
            };

            details.Controls.Add(info);

            Button closeButton = new Button();

            SetupButton(details, closeButton,
                "Закрити", 25, 295, 450,
                Color.FromArgb(30, 75, 130));

            closeButton.Click += (s, args) => details.Close();

            details.ShowDialog(this);
        }
        private void UpdateStatistics()
        {
            int count = 0;
            decimal total = 0;

            foreach (DataGridViewRow row in dgvOrders.Rows)
            {
                if (!row.IsNewRow)
                {
                    count++;

                    total += Convert.ToDecimal(
                        row.Cells["TotalPrice"].Value);
                }
            }

            lblStatistics.Text =
                $"Кількість замовлень: {count}   |   Загальна вартість: {total:N2} грн";
        }

        private void BtnAdd_Click(object? sender, EventArgs e)
        {
            if (!ValidateFields())
                return;

            ExecuteOrderCommand(
    @"IF NOT EXISTS
        (SELECT 1 FROM Customers WHERE FullName = @customer)
    BEGIN
        INSERT INTO Customers (FullName)
        VALUES (@customer);
    END;

    INSERT INTO Orders
    (CustomerName, ProductName, OrderDate,
     TotalPrice, Status, CustomerId)
    VALUES
    (@customer, @product, @date, @price, @status,
    (SELECT CustomerId FROM Customers
     WHERE FullName = @customer))",
    "Замовлення успішно додано!");
        }

        private void BtnUpdate_Click(object? sender, EventArgs e)
        {
            if (!ValidateFields())
                return;

            if (!TryGetSelectedId(out int id))
                return;

            ExecuteOrderCommand(
                @"IF NOT EXISTS
            (SELECT 1 FROM Customers WHERE FullName = @customer)
        BEGIN
            INSERT INTO Customers (FullName)
            VALUES (@customer);
        END;

        UPDATE Orders SET
            CustomerName = @customer,
            ProductName = @product,
            OrderDate = @date,
            TotalPrice = @price,
            Status = @status,
            CustomerId = (SELECT CustomerId
                FROM Customers
                WHERE FullName = @customer)
        WHERE Id = @id",
                "Замовлення успішно оновлено!", id);
        }

        private bool ValidateFields()
        {
            if (string.IsNullOrWhiteSpace(txtCustomer.Text) ||
                string.IsNullOrWhiteSpace(txtProduct.Text))
            {
                MessageBox.Show("Заповніть усі поля!");
                return false;
            }

            if (txtCustomer.Text.Trim().Length > 100 ||
                txtProduct.Text.Trim().Length > 100)
            {
                MessageBox.Show("Максимальна довжина тексту — 100 символів!");
                return false;
            }

            if (numPrice.Value <= 0)
            {
                MessageBox.Show("Вартість повинна бути більшою за нуль!");
                return false;
            }

            return true;
        }

        private bool TryGetSelectedId(out int id)
        {
            id = 0;

            if (dgvOrders.SelectedRows.Count != 1)
            {
                MessageBox.Show("Оберіть одне замовлення в таблиці!");
                return false;
            }

            id = Convert.ToInt32(
                dgvOrders.SelectedRows[0].Cells["Id"].Value);

            return true;
        }

        private void ExecuteOrderCommand(
            string query, string message, int? id = null)
        {
            try
            {
                using (SqlConnection connection =
                    new SqlConnection(connectionString))
                {
                    using (SqlCommand command =
                        new SqlCommand(query, connection))
                    {
                        command.Parameters.Add("@customer",
                            SqlDbType.NVarChar, 100).Value =
                            txtCustomer.Text.Trim();

                        command.Parameters.Add("@product",
                            SqlDbType.NVarChar, 100).Value =
                            txtProduct.Text.Trim();

                        command.Parameters.Add("@date",
                            SqlDbType.Date).Value =
                            dtpOrderDate.Value.Date;

                        SqlParameter price =
                            command.Parameters.Add("@price",
                            SqlDbType.Decimal);

                        price.Precision = 10;
                        price.Scale = 2;
                        price.Value = numPrice.Value;

                        command.Parameters.Add("@status",
                            SqlDbType.NVarChar, 30).Value =
                            cmbStatus.Text;

                        if (id.HasValue)
                        {
                            command.Parameters.Add("@id",
                                SqlDbType.Int).Value = id.Value;
                        }

                        connection.Open();

                        if (command.ExecuteNonQuery() == 0)
                        {
                            MessageBox.Show("Запис не знайдено!");
                            LoadData();
                            return;
                        }
                    }
                }

                LoadData();
                ClearFields();
                MessageBox.Show(message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка: " + ex.Message);
            }
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (!TryGetSelectedId(out int id))
                return;

            DialogResult result = MessageBox.Show(
                "Видалити вибране замовлення?",
                "Підтвердження",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            try
            {
                using (SqlConnection connection =
                    new SqlConnection(connectionString))
                {
                    string query =
                        "DELETE FROM Orders WHERE Id = @id";

                    using (SqlCommand command =
                        new SqlCommand(query, connection))
                    {
                        command.Parameters.Add("@id",
                            SqlDbType.Int).Value = id;

                        connection.Open();

                        if (command.ExecuteNonQuery() == 0)
                        {
                            MessageBox.Show("Запис не знайдено!");
                            LoadData();
                            return;
                        }
                    }
                }

                LoadData();
                ClearFields();

                MessageBox.Show("Замовлення видалено!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка: " + ex.Message);
            }
        }

        private void BtnSearch_Click(object? sender, EventArgs e)
        {
            if (dtpFrom.Value.Date > dtpTo.Value.Date)
            {
                MessageBox.Show("Перевірте діапазон дат!");
                return;
            }

            try
            {
                using (SqlConnection connection =
                    new SqlConnection(connectionString))
                {
                    string query = @"
    SELECT
        o.Id,
        o.CustomerName,
        o.ProductName,
        o.OrderDate,
        o.TotalPrice,
        o.Status,
        ISNULL(c.City, N'Не вказано') AS City
    FROM Orders o
    LEFT JOIN Customers c
        ON o.CustomerId = c.CustomerId
    WHERE o.CustomerName LIKE @search
        AND o.OrderDate BETWEEN @from AND @to
        AND (@status = N'Усі статуси'
        OR o.Status = @status)
    ORDER BY o.Id";

                    using (SqlCommand command =
                        new SqlCommand(query, connection))
                    {
                        command.Parameters.Add("@search",
                            SqlDbType.NVarChar, -1).Value =
                            "%" + txtSearch.Text.Trim() + "%";

                        command.Parameters.Add("@from",
                            SqlDbType.Date).Value =
                            dtpFrom.Value.Date;

                        command.Parameters.Add("@to",
                            SqlDbType.Date).Value =
                            dtpTo.Value.Date;

                        command.Parameters.Add("@status",
                            SqlDbType.NVarChar, 30).Value =
                            cmbSearchStatus.Text;

                        using (SqlDataAdapter adapter =
                            new SqlDataAdapter(command))
                        {
                            DataTable table = new DataTable();
                            adapter.Fill(table);

                            dgvOrders.DataSource = table;
                        }
                    }
                }

                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка: " + ex.Message);
            }
        }

        private void DgvOrders_CellClick(
            object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvOrders.Rows[e.RowIndex];

            txtCustomer.Text =
                Convert.ToString(row.Cells["CustomerName"].Value);

            txtProduct.Text =
                Convert.ToString(row.Cells["ProductName"].Value);

            dtpOrderDate.Value =
                Convert.ToDateTime(row.Cells["OrderDate"].Value);

            numPrice.Value =
                Convert.ToDecimal(row.Cells["TotalPrice"].Value);

            cmbStatus.Text =
                Convert.ToString(row.Cells["Status"].Value);
        }

        private void ClearFields()
        {
            txtCustomer.Clear();
            txtProduct.Clear();
            dtpOrderDate.Value = DateTime.Today;
            numPrice.Value = 0;
            cmbStatus.SelectedIndex = 0;
            dgvOrders.ClearSelection();
            txtCustomer.Focus();
        }


        private void LoadData()
        {
            try
            {
                using (SqlConnection connection =
                    new SqlConnection(connectionString))
                {
                    string query = @"
    SELECT
        o.Id,
        o.CustomerName,
        o.ProductName,
        o.OrderDate,
        o.TotalPrice,
        o.Status,
        ISNULL(c.City, N'Не вказано') AS City
    FROM Orders o
    LEFT JOIN Customers c
        ON o.CustomerId = c.CustomerId
    ORDER BY o.Id";

                    SqlDataAdapter adapter =
                        new SqlDataAdapter(query, connection);

                    DataTable table = new DataTable();
                    adapter.Fill(table);
                    dgvOrders.DataSource = table;

                    foreach (DataGridViewColumn column in dgvOrders.Columns)
                    {
                        column.SortMode = DataGridViewColumnSortMode.Automatic;
                    }

                    dgvOrders.Columns["Id"].HeaderText = "ID";
                    dgvOrders.Columns["CustomerName"].HeaderText = "Ім'я покупця";
                    dgvOrders.Columns["ProductName"].HeaderText = "Назва товару";
                    dgvOrders.Columns["OrderDate"].HeaderText = "Дата замовлення";
                    dgvOrders.Columns["TotalPrice"].HeaderText = "Вартість (грн)";
                    dgvOrders.Columns["Status"].HeaderText = "Статус";
                    dgvOrders.Columns["City"].HeaderText = "Місто";

                    dgvOrders.Columns["OrderDate"]
                        .DefaultCellStyle.Format = "dd.MM.yyyy";

                    dgvOrders.Columns["TotalPrice"]
                        .DefaultCellStyle.Format = "N2";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка: " + ex.Message);
            }
        }
        private void BuildInterface()
        {
            Text = "Облік замовлень інтернет-магазину";
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(1100, 720);
            MinimumSize = new Size(1116, 759);
            BackColor = Color.FromArgb(240, 245, 251);
            Font = new Font("Segoe UI", 10);

            Label title = new Label
            {
                Text = "Облік замовлень інтернет-магазину",
                Font = new Font("Segoe UI", 21, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(30, 75, 130),
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 65
            };

            Controls.Add(title);

            GroupBox searchBox = new GroupBox
            {
                Text = "Пошук замовлень",
                Location = new Point(20, 80),
                Size = new Size(1060, 115)
            };

            AddField(searchBox, "Покупець",
                txtSearch, 15, 25, 220);

            AddField(searchBox, "Дата від",
                dtpFrom, 250, 25, 150);

            AddField(searchBox, "Дата до",
                dtpTo, 415, 25, 150);

            AddField(searchBox, "Статус",
                cmbSearchStatus, 580, 25, 170);

            dtpFrom.Format = DateTimePickerFormat.Short;
            dtpTo.Format = DateTimePickerFormat.Short;
            dtpFrom.Value = DateTime.Today.AddMonths(-1);
            dtpTo.Value = DateTime.Today;

            cmbSearchStatus.DropDownStyle =
                ComboBoxStyle.DropDownList;

            cmbSearchStatus.Items.AddRange(new object[]
            {
                "Усі статуси", "В обробці",
                "Відправлено", "Доставлено", "Скасовано"
            });

            cmbSearchStatus.SelectedIndex = 0;

            SetupButton(searchBox, btnSearch,
                "Знайти", 770, 30, 125,
                Color.RoyalBlue);

            SetupButton(searchBox, btnRefresh,
                "Оновити", 910, 30, 125,
                Color.SlateGray);

            Controls.Add(searchBox);

            dgvOrders.Location = new Point(20, 210);
            dgvOrders.Size = new Size(1060, 250);
            dgvOrders.BackgroundColor = Color.White;
            dgvOrders.ReadOnly = true;
            dgvOrders.AllowUserToAddRows = false;
            dgvOrders.AllowUserToDeleteRows = false;
            dgvOrders.MultiSelect = false;
            dgvOrders.RowHeadersVisible = false;
            dgvOrders.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvOrders.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvOrders.RowTemplate.Height = 30;
            dgvOrders.EnableHeadersVisualStyles = false;

            dgvOrders.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(30, 75, 130);

            dgvOrders.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            dgvOrders.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(235, 242, 250);

            Controls.Add(dgvOrders);

            GroupBox detailsBox = new GroupBox
            {
                Text = "Деталі замовлення",
                Location = new Point(20, 475),
                Size = new Size(1060, 160)
            };

            AddField(detailsBox, "Ім'я покупця",
                txtCustomer, 20, 25, 300);

            AddField(detailsBox, "Назва товару",
                txtProduct, 340, 25, 340);

            AddField(detailsBox, "Дата замовлення",
                dtpOrderDate, 700, 25, 320);

            AddField(detailsBox, "Загальна вартість (грн)",
                numPrice, 20, 90, 300);

            AddField(detailsBox, "Статус замовлення",
                cmbStatus, 340, 90, 340);

            dtpOrderDate.Format = DateTimePickerFormat.Short;

            numPrice.DecimalPlaces = 2;
            numPrice.Maximum = 99999999.99M;
            numPrice.ThousandsSeparator = true;

            cmbStatus.DropDownStyle =
                ComboBoxStyle.DropDownList;

            cmbStatus.Items.AddRange(new object[]
            {
                "В обробці", "Відправлено",
                "Доставлено", "Скасовано"
            });

            cmbStatus.SelectedIndex = 0;

            Controls.Add(detailsBox);

            SetupButton(this, btnAdd,
                "Додати", 20, 655, 170,
                Color.SeaGreen);

            SetupButton(this, btnUpdate,
                "Редагувати", 205, 655, 170,
                Color.RoyalBlue);

            SetupButton(this, btnDelete,
                "Видалити", 390, 655, 170,
                Color.Firebrick);

            SetupButton(this, btnClear,
                "Очистити", 575, 655, 170,
                Color.SlateGray);

            SetupButton(this, btnExport,
    "Експорт CSV", 760, 655, 170,
    Color.DarkCyan);
        }

        private void AddField(
            Control parent, string caption,
            Control field, int x, int y, int width)
        {
            Label label = new Label
            {
                Text = caption,
                Location = new Point(x, y),
                AutoSize = true
            };

            field.Location = new Point(x, y + 25);
            field.Size = new Size(width, 30);

            parent.Controls.Add(label);
            parent.Controls.Add(field);
        }

        private void SetupButton(
            Control parent, Button button,
            string caption, int x, int y,
            int width, Color color)
        {
            button.Text = caption;
            button.Location = new Point(x, y);
            button.Size = new Size(width, 40);
            button.BackColor = color;
            button.ForeColor = Color.White;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.Cursor = Cursors.Hand;

            parent.Controls.Add(button);
        }
    }
}
