namespace ComputerClub;

public partial class Form1 : Form
{
    private readonly string?[] seats = new string?[5];
    private int completedSessions;
    private int totalRevenue;

    public Form1()
    {
        InitializeComponent();
        UpdateHall(0);
    }

    private void UpdateHall(int selectedIndex = -1)
    {
        gridHall.Rows.Clear();
        for (int i = 0; i < seats.Length; i++)
        {
            gridHall.Rows.Add(i + 1, seats[i] ?? "Свободно");
        }

        if (selectedIndex >= 0 && selectedIndex < gridHall.Rows.Count)
        {
            gridHall.Rows[selectedIndex].Selected = true;
            gridHall.CurrentCell = gridHall.Rows[selectedIndex].Cells[0];
        }
    }

    private int GetSelectedSeatIndex()
    {
        if (gridHall.SelectedRows.Count == 0)
        {
            return -1;
        }

        return gridHall.SelectedRows[0].Index;
    }

    private int CalculateCost(int minutes)
    {
        return ((minutes + 14) / 15) * 30;
    }

    private void btnStart_Click(object? sender, EventArgs e)
    {
        int index = GetSelectedSeatIndex();
        if (index < 0)
        {
            MessageBox.Show("Выберите место в зале.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (seats[index] != null)
        {
            MessageBox.Show($"Место № {index + 1} уже занято.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        string nick = txtNick.Text.Trim();
        if (string.IsNullOrEmpty(nick))
        {
            MessageBox.Show("Введите непустой ник игрока.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        for (int i = 0; i < seats.Length; i++)
        {
            if (seats[i] != null && string.Equals(seats[i], nick, StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show($"Игрок {nick} уже занимает место № {i + 1}.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
        }

        seats[index] = nick;
        txtNick.Clear();
        UpdateHall(index);
    }

    private void btnFinish_Click(object? sender, EventArgs e)
    {
        int index = GetSelectedSeatIndex();
        if (index < 0)
        {
            MessageBox.Show("Выберите место в зале.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (seats[index] == null)
        {
            MessageBox.Show($"Место № {index + 1} свободно. Нельзя завершить несуществующий сеанс.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        int minutes = (int)numMinutes.Value;
        if (minutes <= 0)
        {
            MessageBox.Show("Длительность сеанса должна быть больше нуля.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        int cost = CalculateCost(minutes);
        completedSessions++;
        totalRevenue += cost;
        seats[index] = null;
        lblPayment.Text = $"{minutes} минут — {cost} ₽";
        UpdateHall(index);
    }

    private void btnReport_Click(object? sender, EventArgs e)
    {
        int occupied = 0;
        for (int i = 0; i < seats.Length; i++)
        {
            if (seats[i] != null)
            {
                occupied++;
            }
        }

        int free = seats.Length - occupied;
        string message = $"Свободных мест: {free}\nЗанятых мест: {occupied}\nЗавершённых сеансов: {completedSessions}\nВыручка: {totalRevenue} ₽";
        MessageBox.Show(message, "Отчёт за смену", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}
