using BudgetTrack.Data;
using BudgetTrack.Models;
using BudgetTrack.Services;
using System.Globalization;

namespace BudgetTrack;

public partial class Form1 : Form
{
    private readonly DatabaseService _databaseService = new DatabaseService();
    private readonly BudgetService _budgetService = new BudgetService();

    private List<BudgetTransaction> _transactions = new List<BudgetTransaction>();

    private ComboBox cmbOperationType = new ComboBox();
    private ComboBox cmbCategory = new ComboBox();
    private TextBox txtAmount = new TextBox();
    private DateTimePicker dtpDate = new DateTimePicker();
    private TextBox txtDescription = new TextBox();
    private Button btnAdd = new Button();
    private Button btnDelete = new Button();
    private Button btnClearAll = new Button();

    private ComboBox cmbFilterType = new ComboBox();
    private TextBox txtSearch = new TextBox();
    private Button btnSearch = new Button();
    private Button btnReset = new Button();

    private DataGridView dgvTransactions = new DataGridView();

    private Label lblIncome = new Label();
    private Label lblExpense = new Label();
    private Label lblBalance = new Label();

    public Form1()
    {
        InitializeComponent();
        BuildInterface();
        LoadTransactions();
    }

    private void BuildInterface()
    {
        Text = "BudgetTrack - облік особистих фінансів";
        StartPosition = FormStartPosition.CenterScreen;
        Width = 1100;
        Height = 720;
        MinimumSize = new Size(1000, 650);

        Font mainFont = new Font("Segoe UI", 10);

        Label title = new Label
        {
            Text = "BudgetTrack",
            Font = new Font("Segoe UI", 22, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(20, 15)
        };

        Label subtitle = new Label
        {
            Text = "Інформаційна система обліку особистих фінансів",
            Font = new Font("Segoe UI", 10),
            AutoSize = true,
            Location = new Point(24, 58)
        };

        GroupBox inputGroup = new GroupBox
        {
            Text = "Додавання операції",
            Location = new Point(20, 90),
            Size = new Size(1040, 135),
            Font = mainFont
        };

        Label lblType = CreateLabel("Тип:", 20, 30);
        cmbOperationType = CreateComboBox(20, 55, 140);
        cmbOperationType.Items.AddRange(new object[] { "Дохід", "Витрата" });
        cmbOperationType.SelectedIndex = 0;

        Label lblCategory = CreateLabel("Категорія:", 180, 30);
        cmbCategory = CreateComboBox(180, 55, 160);
        cmbCategory.Items.AddRange(new object[]
        {
            "Зарплата",
            "Стипендія",
            "Їжа",
            "Транспорт",
            "Навчання",
            "Комунальні",
            "Розваги",
            "Інше"
        });
        cmbCategory.SelectedIndex = 0;

        Label lblAmount = CreateLabel("Сума:", 360, 30);
        txtAmount = new TextBox
        {
            Location = new Point(360, 55),
            Width = 120,
            Font = mainFont
        };

        Label lblDate = CreateLabel("Дата:", 500, 30);
        dtpDate = new DateTimePicker
        {
            Location = new Point(500, 55),
            Width = 140,
            Format = DateTimePickerFormat.Short,
            Font = mainFont
        };

        Label lblDescription = CreateLabel("Опис:", 660, 30);
        txtDescription = new TextBox
        {
            Location = new Point(660, 55),
            Width = 190,
            Font = mainFont
        };

        btnAdd = new Button
        {
            Text = "Додати",
            Location = new Point(870, 53),
            Size = new Size(130, 34),
            Font = mainFont
        };
        btnAdd.Click += BtnAdd_Click;

        inputGroup.Controls.AddRange(new Control[]
        {
            lblType, cmbOperationType,
            lblCategory, cmbCategory,
            lblAmount, txtAmount,
            lblDate, dtpDate,
            lblDescription, txtDescription,
            btnAdd
        });

        GroupBox filterGroup = new GroupBox
        {
            Text = "Пошук і фільтрація",
            Location = new Point(20, 240),
            Size = new Size(1040, 80),
            Font = mainFont
        };

        Label lblFilter = CreateLabel("Тип операції:", 20, 25);
        cmbFilterType = CreateComboBox(120, 22, 130);
        cmbFilterType.Items.AddRange(new object[] { "Усі", "Дохід", "Витрата" });
        cmbFilterType.SelectedIndex = 0;

        Label lblSearch = CreateLabel("Пошук:", 280, 25);
        txtSearch = new TextBox
        {
            Location = new Point(340, 22),
            Width = 260,
            Font = mainFont
        };

        btnSearch = new Button
        {
            Text = "Застосувати",
            Location = new Point(620, 20),
            Size = new Size(130, 32),
            Font = mainFont
        };
        btnSearch.Click += BtnSearch_Click;

        btnReset = new Button
        {
            Text = "Скинути",
            Location = new Point(765, 20),
            Size = new Size(110, 32),
            Font = mainFont
        };
        btnReset.Click += BtnReset_Click;

        btnDelete = new Button
        {
            Text = "Видалити вибране",
            Location = new Point(890, 20),
            Size = new Size(135, 32),
            Font = mainFont
        };
        btnDelete.Click += BtnDelete_Click;

        filterGroup.Controls.AddRange(new Control[]
        {
            lblFilter, cmbFilterType,
            lblSearch, txtSearch,
            btnSearch, btnReset, btnDelete
        });

        dgvTransactions = new DataGridView
        {
            Location = new Point(20, 335),
            Size = new Size(1040, 245),
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            MultiSelect = false,
            AutoGenerateColumns = false,
            Font = mainFont
        };

        dgvTransactions.Columns.Add(new DataGridViewTextBoxColumn
        {
            HeaderText = "ID",
            DataPropertyName = "Id",
            Width = 60
        });

        dgvTransactions.Columns.Add(new DataGridViewTextBoxColumn
        {
            HeaderText = "Тип",
            DataPropertyName = "OperationType",
            Width = 100
        });

        dgvTransactions.Columns.Add(new DataGridViewTextBoxColumn
        {
            HeaderText = "Категорія",
            DataPropertyName = "Category",
            Width = 150
        });

        dgvTransactions.Columns.Add(new DataGridViewTextBoxColumn
        {
            HeaderText = "Сума",
            DataPropertyName = "Amount",
            Width = 120,
            DefaultCellStyle = new DataGridViewCellStyle { Format = "N2" }
        });

        dgvTransactions.Columns.Add(new DataGridViewTextBoxColumn
        {
            HeaderText = "Дата",
            DataPropertyName = "OperationDate",
            Width = 130,
            DefaultCellStyle = new DataGridViewCellStyle { Format = "dd.MM.yyyy" }
        });

        dgvTransactions.Columns.Add(new DataGridViewTextBoxColumn
        {
            HeaderText = "Опис",
            DataPropertyName = "Description",
            AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        });

        GroupBox summaryGroup = new GroupBox
        {
            Text = "Фінансова статистика",
            Location = new Point(20, 595),
            Size = new Size(840, 70),
            Font = mainFont
        };

        lblIncome = new Label
        {
            Location = new Point(20, 30),
            Width = 240,
            Font = new Font("Segoe UI", 11, FontStyle.Bold)
        };

        lblExpense = new Label
        {
            Location = new Point(290, 30),
            Width = 240,
            Font = new Font("Segoe UI", 11, FontStyle.Bold)
        };

        lblBalance = new Label
        {
            Location = new Point(560, 30),
            Width = 240,
            Font = new Font("Segoe UI", 11, FontStyle.Bold)
        };

        summaryGroup.Controls.AddRange(new Control[] { lblIncome, lblExpense, lblBalance });

        btnClearAll = new Button
        {
            Text = "Очистити всі дані",
            Location = new Point(885, 615),
            Size = new Size(175, 38),
            Font = mainFont
        };
        btnClearAll.Click += BtnClearAll_Click;

        Controls.Clear();
        Controls.AddRange(new Control[]
        {
            title,
            subtitle,
            inputGroup,
            filterGroup,
            dgvTransactions,
            summaryGroup,
            btnClearAll
        });
    }

    private Label CreateLabel(string text, int x, int y)
    {
        return new Label
        {
            Text = text,
            Location = new Point(x, y),
            AutoSize = true,
            Font = new Font("Segoe UI", 10)
        };
    }

    private ComboBox CreateComboBox(int x, int y, int width)
    {
        return new ComboBox
        {
            Location = new Point(x, y),
            Width = width,
            DropDownStyle = ComboBoxStyle.DropDownList,
            Font = new Font("Segoe UI", 10)
        };
    }

    private void LoadTransactions()
    {
        _transactions = _databaseService.GetAll();
        ApplyFilter();
        UpdateStatistics(_transactions);
    }

    private void ApplyFilter()
    {
        string filterType = cmbFilterType.SelectedItem?.ToString() ?? "Усі";
        string searchText = txtSearch.Text.Trim();

        List<BudgetTransaction> filteredTransactions =
            _budgetService.FilterTransactions(_transactions, filterType, searchText);

        dgvTransactions.DataSource = null;
        dgvTransactions.DataSource = filteredTransactions;

        UpdateStatistics(filteredTransactions);
    }

    private void UpdateStatistics(List<BudgetTransaction> transactions)
    {
        decimal income = _budgetService.CalculateIncome(transactions);
        decimal expense = _budgetService.CalculateExpense(transactions);
        decimal balance = _budgetService.CalculateBalance(transactions);

        lblIncome.Text = $"Доходи: {income:N2} грн";
        lblExpense.Text = $"Витрати: {expense:N2} грн";
        lblBalance.Text = $"Баланс: {balance:N2} грн";
    }

    private void BtnAdd_Click(object? sender, EventArgs e)
    {
        if (!TryParseAmount(txtAmount.Text, out decimal amount))
        {
            MessageBox.Show("Введіть коректну суму операції.", "Помилка",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (amount <= 0)
        {
            MessageBox.Show("Сума повинна бути більшою за нуль.", "Помилка",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        BudgetTransaction transaction = new BudgetTransaction
        {
            OperationType = cmbOperationType.SelectedItem?.ToString() ?? "Витрата",
            Category = cmbCategory.SelectedItem?.ToString() ?? "Інше",
            Amount = amount,
            OperationDate = dtpDate.Value.Date,
            Description = txtDescription.Text.Trim()
        };

        _databaseService.Add(transaction);

        txtAmount.Clear();
        txtDescription.Clear();
        cmbOperationType.SelectedIndex = 0;
        cmbCategory.SelectedIndex = 0;
        dtpDate.Value = DateTime.Today;

        LoadTransactions();
    }

    private bool TryParseAmount(string text, out decimal amount)
    {
        text = text.Trim();

        if (decimal.TryParse(text, NumberStyles.Number, CultureInfo.CurrentCulture, out amount))
        {
            return true;
        }

        text = text.Replace(',', '.');

        return decimal.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out amount);
    }

    private void BtnDelete_Click(object? sender, EventArgs e)
    {
        if (dgvTransactions.CurrentRow == null)
        {
            MessageBox.Show("Оберіть операцію для видалення.", "Повідомлення",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        BudgetTransaction? selectedTransaction = dgvTransactions.CurrentRow.DataBoundItem as BudgetTransaction;

        if (selectedTransaction == null)
        {
            return;
        }

        DialogResult result = MessageBox.Show(
            "Ви дійсно хочете видалити вибрану операцію?",
            "Підтвердження",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (result == DialogResult.Yes)
        {
            _databaseService.Delete(selectedTransaction.Id);
            LoadTransactions();
        }
    }

    private void BtnClearAll_Click(object? sender, EventArgs e)
    {
        DialogResult result = MessageBox.Show(
            "Ви дійсно хочете видалити всі фінансові операції?",
            "Підтвердження",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning);

        if (result == DialogResult.Yes)
        {
            _databaseService.DeleteAll();
            LoadTransactions();
        }
    }

    private void BtnSearch_Click(object? sender, EventArgs e)
    {
        ApplyFilter();
    }

    private void BtnReset_Click(object? sender, EventArgs e)
    {
        cmbFilterType.SelectedIndex = 0;
        txtSearch.Clear();
        ApplyFilter();
    }
}