using System;
using System.IO;
using System.Windows.Forms;
using System.Drawing;

namespace WardrobeApp
{
    public class Clothing
    {
        public int Id { get; set; }
        public string Type { get; set; }
        public string Color { get; set; }
        public string Description { get; set; }
        public Clothing Next { get; set; }

        public Clothing(int id, string type, string color, string description)
        {
            Id = id;
            Type = type;
            Color = color;
            Description = description;
            Next = null;
        }

        public virtual void Show()
        {
            MessageBox.Show("ID: " + Id + "\nType: " + Type + "\nColor: " + Color +
                "\nDescription: " + Description);
        }
    }

    public class Shirt : Clothing
    {
        public string Size { get; set; }

        public Shirt(int id, string color, string description, string size)
            : base(id, "Shirt", color, description)
        {
            Size = size;
        }

        public override void Show()
        {
            base.Show();
            MessageBox.Show("Size: " + Size);
        }
    }

    public class Pants : Clothing
    {
        public string Waist { get; set; }

        public Pants(int id, string color, string description, string waist)
            : base(id, "Pants", color, description)
        {
            Waist = waist;
        }

        public override void Show()
        {
            base.Show();
            MessageBox.Show("Waist: " + Waist);
        }
    }

    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new WardrobeForm());
        }
    }

    public class WardrobeForm : Form
    {
        private readonly string filePath =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "wardrobe.txt");

        private Clothing first = null;
        private int nextId = 1;
        private Random random = new Random();

        private DataGridView grid;
        private ComboBox cmbType;
        private ComboBox cmbHoliday;
        private TextBox txtColor, txtDescription, txtExtra, txtSearch;
        private Label lblExtra;
        private Label lblHoliday;
        private Button btnSuggestToday, btnHoliday;

        public WardrobeForm()
        {
            Text = "Wardrobe Management";
            Width = 950;
            Height = 680;
            StartPosition = FormStartPosition.CenterScreen;

            // Wire up form events
            this.Load += new EventHandler(WardrobeForm_Load);
            this.FormClosing += new FormClosingEventHandler(WardrobeForm_FormClosing);

            BuildGUI();
        }

        private void WardrobeForm_Load(object sender, EventArgs e)
        {
            LoadData();
            DisplayClothes();
            MessageBox.Show("Wardrobe loaded. Ready to use.");
        }

        private void WardrobeForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            SaveData();
        }

        private void BuildGUI()
        {
            Label title = new Label();
            title.Text = "MY WARDROBE";
            title.Font = new Font("Arial", 18, FontStyle.Bold);
            title.Location = new Point(20, 20);
            title.AutoSize = true;
            Controls.Add(title);

            Label lblType = new Label();
            lblType.Text = "Item Type";
            lblType.Location = new Point(20, 70);
            lblType.AutoSize = true;
            Controls.Add(lblType);

            cmbType = new ComboBox();
            cmbType.Location = new Point(20, 95);
            cmbType.Width = 150;
            cmbType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbType.Items.Add("Shirt");
            cmbType.Items.Add("Pants");
            cmbType.SelectedIndex = 0;
            cmbType.SelectedIndexChanged += new EventHandler(CmbType_SelectedIndexChanged);
            Controls.Add(cmbType);

            Label lblColor = new Label();
            lblColor.Text = "Color";
            lblColor.Location = new Point(200, 70);
            lblColor.AutoSize = true;
            Controls.Add(lblColor);

            txtColor = new TextBox();
            txtColor.Location = new Point(200, 95);
            txtColor.Width = 150;
            txtColor.KeyDown += new KeyEventHandler(TxtColor_KeyDown);
            Controls.Add(txtColor);

            Label lblDesc = new Label();
            lblDesc.Text = "Description";
            lblDesc.Location = new Point(380, 70);
            lblDesc.AutoSize = true;
            Controls.Add(lblDesc);

            txtDescription = new TextBox();
            txtDescription.Location = new Point(380, 95);
            txtDescription.Width = 150;
            txtDescription.KeyDown += new KeyEventHandler(TxtDescription_KeyDown);
            Controls.Add(txtDescription);

            lblExtra = new Label();
            lblExtra.Text = "Size";
            lblExtra.Location = new Point(560, 70);
            lblExtra.AutoSize = true;
            Controls.Add(lblExtra);

            txtExtra = new TextBox();
            txtExtra.Location = new Point(560, 95);
            txtExtra.Width = 120;
            txtExtra.KeyDown += new KeyEventHandler(TxtExtra_KeyDown);
            Controls.Add(txtExtra);

            Button btnAdd = CreateButton("Add", 20, 140);
            btnAdd.Click += new EventHandler(BtnAdd_Click);
            Controls.Add(btnAdd);

            Button btnUpdate = CreateButton("Update", 110, 140);
            btnUpdate.Click += new EventHandler(BtnUpdate_Click);
            Controls.Add(btnUpdate);

            Button btnDelete = CreateButton("Delete", 200, 140);
            btnDelete.Click += new EventHandler(BtnDelete_Click);
            Controls.Add(btnDelete);

            Button btnClear = CreateButton("Clear", 290, 140);
            btnClear.Click += new EventHandler(BtnClear_Click);
            Controls.Add(btnClear);

            Label lblSearch = new Label();
            lblSearch.Text = "Search by color:";
            lblSearch.Location = new Point(20, 190);
            lblSearch.AutoSize = true;
            Controls.Add(lblSearch);

            txtSearch = new TextBox();
            txtSearch.Location = new Point(110, 185);
            txtSearch.Width = 200;
            txtSearch.KeyDown += new KeyEventHandler(TxtSearch_KeyDown);
            Controls.Add(txtSearch);

            Button btnSearch = CreateButton("Search", 320, 180);
            btnSearch.Click += new EventHandler(BtnSearch_Click);
            Controls.Add(btnSearch);

            Button btnShowAll = CreateButton("Show All", 390, 180);
            btnShowAll.Click += new EventHandler(BtnShowAll_Click);
            Controls.Add(btnShowAll);

            grid = new DataGridView();
            grid.Location = new Point(20, 230);
            grid.Width = 890;
            grid.Height = 300;
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.Columns.Add("Id", "ID");
            grid.Columns.Add("Type", "Type");
            grid.Columns.Add("Color", "Color");
            grid.Columns.Add("Description", "Description");
            grid.Columns.Add("Extra", "Extra");
            grid.CellClick += new DataGridViewCellEventHandler(Grid_CellClick);
            Controls.Add(grid);

            btnSuggestToday = CreateButton("Suggest Today", 20, 550);
            btnSuggestToday.Width = 120;
            btnSuggestToday.Click += new EventHandler(BtnSuggestToday_Click);
            Controls.Add(btnSuggestToday);

            lblHoliday = new Label();
            lblHoliday.Text = "Holiday:";
            lblHoliday.Location = new Point(160, 555);
            lblHoliday.AutoSize = true;
            Controls.Add(lblHoliday);

            cmbHoliday = new ComboBox();
            cmbHoliday.Location = new Point(200, 550);
            cmbHoliday.Width = 140;
            cmbHoliday.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbHoliday.Items.Add("New Year");
            cmbHoliday.Items.Add("Valentine's Day");
            cmbHoliday.Items.Add("Easter");
            cmbHoliday.Items.Add("Halloween");
            cmbHoliday.Items.Add("Christmas");
            cmbHoliday.SelectedIndex = 0;
            Controls.Add(cmbHoliday);

            btnHoliday = CreateButton("Holiday Idea", 350, 550);
            btnHoliday.Width = 110;
            btnHoliday.Click += new EventHandler(BtnHoliday_Click);
            Controls.Add(btnHoliday);
        }

        private Button CreateButton(string text, int x, int y)
        {
            Button b = new Button();
            b.Text = text;
            b.Location = new Point(x, y);
            b.Width = 85;
            b.Height = 30;
            return b;
        }

        private void CmbType_SelectedIndexChanged(object sender, EventArgs e)
        {
            string type = cmbType.SelectedItem.ToString();
            switch (type)
            {
                case "Shirt":
                    lblExtra.Text = "Size";
                    break;
                case "Pants":
                    lblExtra.Text = "Waist";
                    break;
                default:
                    lblExtra.Text = "Extra";
                    break;
            }
        }

        private void TxtColor_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                BtnAdd_Click(sender, e);
            }
        }

        private void TxtDescription_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                BtnAdd_Click(sender, e);
            }
        }

        private void TxtExtra_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                BtnAdd_Click(sender, e);
            }
        }

        private void TxtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                BtnSearch_Click(sender, e);
            }
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtColor.Text) ||
                    string.IsNullOrWhiteSpace(txtDescription.Text) ||
                    string.IsNullOrWhiteSpace(txtExtra.Text))
                {
                    MessageBox.Show("Please fill all fields.");
                    return;
                }

                Clothing item;
                if (cmbType.SelectedItem.ToString() == "Shirt")
                {
                    item = new Shirt(nextId++, txtColor.Text.Trim(),
                        txtDescription.Text.Trim(), txtExtra.Text.Trim());
                }
                else
                {
                    item = new Pants(nextId++, txtColor.Text.Trim(),
                        txtDescription.Text.Trim(), txtExtra.Text.Trim());
                }

                if (first == null)
                {
                    first = item;
                }
                else
                {
                    Clothing cur = first;
                    while (cur.Next != null)
                    {
                        cur = cur.Next;
                    }
                    cur.Next = item;
                }

                SaveData();
                DisplayClothes();
                ClearFields();
                MessageBox.Show("Item added.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (grid.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Select a row to update.");
                    return;
                }

                int id = int.Parse(grid.SelectedRows[0].Cells[0].Value.ToString());
                Clothing cur = FindById(id);
                if (cur == null) return;

                if (string.IsNullOrWhiteSpace(txtColor.Text) ||
                    string.IsNullOrWhiteSpace(txtDescription.Text) ||
                    string.IsNullOrWhiteSpace(txtExtra.Text))
                {
                    MessageBox.Show("Please fill all fields.");
                    return;
                }

                cur.Color = txtColor.Text.Trim();
                cur.Description = txtDescription.Text.Trim();

                if (cur is Shirt)
                {
                    Shirt s = (Shirt)cur;
                    s.Size = txtExtra.Text.Trim();
                }
                else if (cur is Pants)
                {
                    Pants p = (Pants)cur;
                    p.Waist = txtExtra.Text.Trim();
                }

                SaveData();
                DisplayClothes();
                ClearFields();
                MessageBox.Show("Item updated.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (grid.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Select a row to delete.");
                    return;
                }

                int id = int.Parse(grid.SelectedRows[0].Cells[0].Value.ToString());
                if (MessageBox.Show("Delete this item?", "Confirm",
                    MessageBoxButtons.YesNo) != DialogResult.Yes)
                    return;

                if (first != null && first.Id == id)
                {
                    first = first.Next;
                }
                else
                {
                    Clothing cur = first;
                    Clothing prev = null;
                    while (cur != null)
                    {
                        if (cur.Id == id)
                        {
                            prev.Next = cur.Next;
                            break;
                        }
                        prev = cur;
                        cur = cur.Next;
                    }
                }

                SaveData();
                DisplayClothes();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void BtnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                string keyword = txtSearch.Text.Trim();
                grid.Rows.Clear();

                Clothing cur = first;
                while (cur != null)
                {
                    if (cur.Color.ToLower().Contains(keyword.ToLower()))
                    {
                        grid.Rows.Add(cur.Id, cur.Type, cur.Color,
                            cur.Description, GetExtra(cur));
                    }
                    cur = cur.Next;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void Grid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex < 0) return;
                int id = int.Parse(grid.Rows[e.RowIndex].Cells[0].Value.ToString());
                Clothing cur = FindById(id);
                if (cur == null) return;

                cmbType.SelectedItem = cur.Type;
                txtColor.Text = cur.Color;
                txtDescription.Text = cur.Description;
                txtExtra.Text = GetExtra(cur);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private string GetExtra(Clothing c)
        {
            if (c is Shirt)
            {
                Shirt s = (Shirt)c;
                return s.Size;
            }
            if (c is Pants)
            {
                Pants p = (Pants)c;
                return p.Waist;
            }
            return "";
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            txtColor.Clear();
            txtDescription.Clear();
            txtExtra.Clear();
            txtSearch.Clear();
            cmbType.SelectedIndex = 0;
            grid.ClearSelection();
        }

        private void BtnShowAll_Click(object sender, EventArgs e)
        {
            DisplayClothes();
        }

        private Clothing FindById(int id)
        {
            Clothing cur = first;
            while (cur != null)
            {
                if (cur.Id == id) return cur;
                cur = cur.Next;
            }
            return null;
        }

        private int CountItems()
        {
            int count = 0;
            Clothing cur = first;
            while (cur != null)
            {
                count++;
                cur = cur.Next;
            }
            return count;
        }

        private Clothing GetItemAt(int index)
        {
            int i = 0;
            Clothing cur = first;
            while (cur != null)
            {
                if (i == index) return cur;
                i++;
                cur = cur.Next;
            }
            return null;
        }

        private Clothing GetRandomItem()
        {
            int count = CountItems();
            if (count == 0) return null;
            int idx = random.Next(count);
            return GetItemAt(idx);
        }

        private void BtnSuggestToday_Click(object sender, EventArgs e)
        {
            try
            {
                if (first == null)
                {
                    MessageBox.Show("Wardrobe is empty.");
                    return;
                }

                Clothing top = null;
                Clothing bottom = null;

                Clothing cur = first;
                while (cur != null)
                {
                    if (cur is Shirt && top == null)
                        top = cur;
                    if (cur is Pants && bottom == null)
                        bottom = cur;
                    cur = cur.Next;
                }

                if (top == null) top = GetRandomItem();
                if (bottom == null || bottom == top)
                {
                    Clothing r = GetRandomItem();
                    if (r != null && r != top)
                        bottom = r;
                }

                string msg = "Today's Outfit Suggestion:\n\n";
                if (top != null)
                    msg += "Top: " + top.Type + " (" + top.Color + ")\n";
                if (bottom != null)
                    msg += "Bottom: " + bottom.Type + " (" + bottom.Color + ")\n";
                if (top == null && bottom == null)
                    msg += "No items found.";

                MessageBox.Show(msg);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void BtnHoliday_Click(object sender, EventArgs e)
        {
            try
            {
                string holiday = cmbHoliday.SelectedItem.ToString();
                string suggestion = GetHolidaySuggestion(holiday);
                MessageBox.Show(holiday + " Outfit Suggestion:\n\n" + suggestion);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private string GetHolidaySuggestion(string holiday)
        {
            switch (holiday)
            {
                case "New Year":
                    return "Wear something shiny or formal. Red or gold colors bring good luck.";
                case "Valentine's Day":
                    return "Red, pink, or white outfit. A nice shirt works well.";
                case "Easter":
                    return "Pastel colors like yellow, light blue, or pink. Comfortable shoes.";
                case "Halloween":
                    return "Costume or orange/black colors. Be creative!";
                case "Christmas":
                    return "Red, green, or white. Sweaters and holiday-themed clothes are perfect.";
                default:
                    return "Wear something comfortable and cheerful!";
            }
        }

        private void DisplayClothes()
        {
            grid.Rows.Clear();
            Clothing cur = first;
            while (cur != null)
            {
                grid.Rows.Add(cur.Id, cur.Type, cur.Color,
                    cur.Description, GetExtra(cur));
                cur = cur.Next;
            }
        }

        private void SaveData()
        {
            try
            {
                using (StreamWriter w = new StreamWriter(filePath))
                {
                    Clothing cur = first;
                    while (cur != null)
                    {
                        if (cur is Shirt)
                        {
                            Shirt s = (Shirt)cur;
                            w.WriteLine("Shirt|" + cur.Id + "|" + cur.Color +
                                "|" + cur.Description + "|" + s.Size);
                        }
                        else if (cur is Pants)
                        {
                            Pants p = (Pants)cur;
                            w.WriteLine("Pants|" + cur.Id + "|" + cur.Color +
                                "|" + cur.Description + "|" + p.Waist);
                        }
                        cur = cur.Next;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Save error: " + ex.Message);
            }
        }

        private void LoadData()
        {
            try
            {
                if (!File.Exists(filePath)) return;

                string[] lines = File.ReadAllLines(filePath);
                foreach (string line in lines)
                {
                    string[] d = line.Split('|');
                    if (d.Length < 5) continue;

                    int id = int.Parse(d[1]);
                    string color = d[2];
                    string desc = d[3];
                    string extra = d[4];

                    Clothing item;
                    if (d[0] == "Shirt")
                    {
                        item = new Shirt(id, color, desc, extra);
                    }
                    else if (d[0] == "Pants")
                    {
                        item = new Pants(id, color, desc, extra);
                    }
                    else
                    {
                        continue;
                    }

                    if (first == null)
                    {
                        first = item;
                    }
                    else
                    {
                        Clothing cur = first;
                        while (cur.Next != null)
                        {
                            cur = cur.Next;
                        }
                        cur.Next = item;
                    }

                    if (id >= nextId)
                    {
                        nextId = id + 1;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Load error: " + ex.Message);
            }
        }
    }
}