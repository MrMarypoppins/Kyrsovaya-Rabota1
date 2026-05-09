using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Курсовая_работа
{
    public partial class MovementForm : Form
    {
        string connstring = "server=localhost;user=root;password=root123;database=fom;charset=utf8;";
        public int RecordId { get; set; } = -1;

        public MovementForm()
        {
            InitializeComponent();
        }

        private void MovementForm_Load(object sender, EventArgs e)
        {
            LoadComboBoxes();
            cmbOperationType.SelectedIndex = 0;
            cmbUnit.SelectedIndex = 0;

            if (RecordId == -1)
                this.Text = "Новая операция";
            else
            {
                this.Text = "Редактирование операции";
                LoadData();
            }
        }

        private void LoadComboBoxes()
        {
            DataTable wastes = ExecuteQuery("SELECT id_Отхода, Наименование FROM виды_отходов");
            cmbWaste.DataSource = wastes;
            cmbWaste.DisplayMember = "Наименование";
            cmbWaste.ValueMember = "id_Отхода";

            DataTable places = ExecuteQuery("SELECT id_Места, Наименование FROM Места");
            cmbSourcePlace.DataSource = places.Copy();
            cmbSourcePlace.DisplayMember = "Наименование";
            cmbSourcePlace.ValueMember = "id_Места";
            cmbDestPlace.DataSource = places;
            cmbDestPlace.DisplayMember = "Наименование";
            cmbDestPlace.ValueMember = "id_Места";

            try
            {
                DataTable cont = ExecuteQuery("SELECT id_Контрагента, Наименование FROM контрагенты");
                cmbContractor.DataSource = cont;
                cmbContractor.DisplayMember = "Наименование";
                cmbContractor.ValueMember = "id_Контрагента";
            }
            catch { }
        }

        private void LoadData()
        {
            DataTable data = ExecuteQuery("SELECT * FROM движение_отходов WHERE id_записи = " + RecordId);
            if (data.Rows.Count == 0) return;
            DataRow row = data.Rows[0];

            cmbWaste.SelectedValue = row["id_Отхода"];
            dtpDate.Value = Convert.ToDateTime(row["Дата_Операции"]);
            cmbOperationType.Text = row["Тип_Операции"].ToString();
            txtQuantity.Text = row["Количество"].ToString();
            cmbUnit.Text = row["Единица_Измерения"].ToString();
            cmbSourcePlace.SelectedValue = row["id_Места_Источника"];
            cmbDestPlace.SelectedValue = row["id_Места_Назначения"];
            try { cmbContractor.SelectedValue = row["id_Контрагента"]; } catch { }
            txtDocumentNumber.Text = row["Номер_Документа"]?.ToString() ?? "";
            txtNote.Text = row["Примечание"]?.ToString() ?? "";
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (cmbWaste.SelectedIndex == -1) { MessageBox.Show("Выберите отход!"); return; }
            if (string.IsNullOrWhiteSpace(txtQuantity.Text)) { MessageBox.Show("Введите количество!"); return; }
            if (cmbSourcePlace.SelectedIndex == -1) { MessageBox.Show("Выберите источник!"); return; }
            if (cmbDestPlace.SelectedIndex == -1) { MessageBox.Show("Выберите назначение!"); return; }

            string query;
            if (RecordId == -1)
                query = string.Format("INSERT INTO движение_отходов (id_Отхода, Дата_Операции, Тип_Операции, Количество, Единица_Измерения, id_Места_Источника, id_Места_Назначения, id_Контрагента, Номер_Документа, Примечание) VALUES ({0},'{1}','{2}',{3},'{4}',{5},{6},{7},'{8}','{9}')",
                    cmbWaste.SelectedValue, dtpDate.Value.ToString("yyyy-MM-dd"), cmbOperationType.Text, txtQuantity.Text, cmbUnit.Text,
                    cmbSourcePlace.SelectedValue, cmbDestPlace.SelectedValue, cmbContractor.SelectedValue ?? (object)"NULL", txtDocumentNumber.Text, txtNote.Text);
            else
                query = string.Format("UPDATE движение_отходов SET id_Отхода={0}, Дата_Операции='{1}', Тип_Операции='{2}', Количество={3}, Единица_Измерения='{4}', id_Места_Источника={5}, id_Места_Назначения={6}, id_Контрагента={7}, Номер_Документа='{8}', Примечание='{9}' WHERE id_записи={10}",
                    cmbWaste.SelectedValue, dtpDate.Value.ToString("yyyy-MM-dd"), cmbOperationType.Text, txtQuantity.Text, cmbUnit.Text,
                    cmbSourcePlace.SelectedValue, cmbDestPlace.SelectedValue, cmbContractor.SelectedValue ?? (object)"NULL", txtDocumentNumber.Text, txtNote.Text, RecordId);

            ExecuteNonQuery(query);
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private DataTable ExecuteQuery(string query)
        {
            DataTable table = new DataTable();
            using (MySqlConnection conn = new MySqlConnection(connstring))
            {
                conn.Open();
                new MySqlDataAdapter(query, conn).Fill(table);
            }
            return table;
        }

        private void ExecuteNonQuery(string query)
        {
            using (MySqlConnection conn = new MySqlConnection(connstring))
            {
                conn.Open();
                new MySqlCommand(query, conn).ExecuteNonQuery();
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}