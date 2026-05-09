using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Курсовая_работа
{
    public partial class ReferenceForm : Form
    {
        string connstring = "server=localhost;user=root;password=root123;database=fom;charset=utf8;";
        public string DictionaryType { get; set; }
        public int RecordId { get; set; } = -1;
        private List<TextBox> textBoxes = new List<TextBox>();
        private List<ComboBox> comboBoxes = new List<ComboBox>();

        public ReferenceForm()
        {
            InitializeComponent();
        }

        private void ReferenceForm_Load(object sender, EventArgs e)
        {
            this.Text = RecordId == -1 ? "Добавление: " + DictionaryType : "Редактирование: " + DictionaryType;
            CreateFields();
            if (RecordId != -1) LoadData();
        }

        private void CreateFields()
        {
            panelFields.Controls.Clear();
            textBoxes.Clear();
            comboBoxes.Clear();

            string[] labels = { };
            if (DictionaryType == "Виды отходов") labels = new string[] { "Код ФККО", "Наименование", "Класс опасности", "Агрегатное состояние" };
            else if (DictionaryType == "Места") labels = new string[] { "Номер цеха", "Наименование", "Ответственное лицо", "Тип места" };
            else if (DictionaryType == "Паспорта отходов") labels = new string[] { "Вид отхода", "Место", "Номер паспорта", "Дата (ГГГГ-ММ-ДД)", "Норма образования" };
            else if (DictionaryType == "Лимиты") labels = new string[] { "Вид отхода", "Год", "Утверждённый лимит", "Реквизиты документа" };

            int y = 10;
            foreach (string label in labels)
            {
                Label lbl = new Label();
                lbl.Text = label + ":";
                lbl.Location = new Point(15, y);
                lbl.Size = new Size(150, 20);
                panelFields.Controls.Add(lbl);

                if ((DictionaryType == "Паспорта отходов" && (label == "Вид отхода" || label == "Место")) ||
                    (DictionaryType == "Лимиты" && label == "Вид отхода"))
                {
                    ComboBox cmb = new ComboBox();
                    cmb.Location = new Point(170, y - 3);
                    cmb.Size = new Size(200, 23);
                    cmb.DropDownStyle = ComboBoxStyle.DropDownList;
                    panelFields.Controls.Add(cmb);
                    comboBoxes.Add(cmb);

                    if (label == "Вид отхода")
                        LoadCombo(cmb, "SELECT id_Отхода, Наименование FROM виды_отходов", "Наименование", "id_Отхода");
                    else if (label == "Место")
                        LoadCombo(cmb, "SELECT id_Места, Наименование FROM Места", "Наименование", "id_Места");
                }
                else
                {
                    TextBox txt = new TextBox();
                    txt.Location = new Point(170, y - 3);
                    txt.Size = new Size(200, 23);
                    panelFields.Controls.Add(txt);
                    textBoxes.Add(txt);
                }
                y += 35;
            }
        }

        private void LoadCombo(ComboBox cmb, string query, string display, string value)
        {
            DataTable dt = ExecuteQuery(query);
            cmb.DataSource = dt;
            cmb.DisplayMember = display;
            cmb.ValueMember = value;
        }

        private void LoadData()
        {
            string table = "", idCol = "";
            if (DictionaryType == "Виды отходов") { table = "виды_отходов"; idCol = "id_Отхода"; }
            else if (DictionaryType == "Места") { table = "Места"; idCol = "id_Места"; }
            else if (DictionaryType == "Паспорта отходов") { table = "паспорт_отходов"; idCol = "id_Паспорта"; }
            else if (DictionaryType == "Лимиты") { table = "лимиты"; idCol = "ID_Лимита"; }

            DataTable data = ExecuteQuery("SELECT * FROM " + table + " WHERE " + idCol + " = " + RecordId);
            if (data.Rows.Count == 0) return;

            DataRow row = data.Rows[0];
            int txtIdx = 0, cmbIdx = 0;

            if (DictionaryType == "Виды отходов")
            {
                textBoxes[0].Text = row["Код_фкко"].ToString();
                textBoxes[1].Text = row["Наименование"].ToString();
                textBoxes[2].Text = row["Класс_Опасности"].ToString();
                textBoxes[3].Text = row["Агрегатное_Состояние"].ToString();
            }
            else if (DictionaryType == "Места")
            {
                textBoxes[0].Text = row["Номер_Цеха"].ToString();
                textBoxes[1].Text = row["Наименование"].ToString();
                textBoxes[2].Text = row["Ответственное_Лицо"].ToString();
                textBoxes[3].Text = row["Тип_Места"].ToString();
            }
            else if (DictionaryType == "Паспорта отходов")
            {
                comboBoxes[0].SelectedValue = row["id_отхода"];
                comboBoxes[1].SelectedValue = row["id_места"];
                textBoxes[0].Text = row["Номер_Паспорта"].ToString();
                textBoxes[1].Text = Convert.ToDateTime(row["Дата_Утверждения"]).ToString("yyyy-MM-dd");
                textBoxes[2].Text = row["Норма_Образования"].ToString();
            }
            else if (DictionaryType == "Лимиты")
            {
                comboBoxes[0].SelectedValue = row["ID_Отхода"];
                textBoxes[0].Text = row["Год"].ToString();
                textBoxes[1].Text = row["Утвержденный_Лимит"].ToString();
                textBoxes[2].Text = row["Реквизиты_Документа"].ToString();
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            foreach (TextBox txt in textBoxes)
                if (string.IsNullOrWhiteSpace(txt.Text)) { MessageBox.Show("Заполните все поля!"); return; }
            foreach (ComboBox cmb in comboBoxes)
                if (cmb.SelectedIndex == -1) { MessageBox.Show("Выберите значения в списках!"); return; }

            if (RecordId == -1) InsertRecord();
            else UpdateRecord();

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void InsertRecord()
        {
            string query = "";
            if (DictionaryType == "Виды отходов")
                query = string.Format("INSERT INTO виды_отходов (Код_фкко, Наименование, Класс_Опасности, Агрегатное_Состояние) VALUES ('{0}','{1}',{2},'{3}')", textBoxes[0].Text, textBoxes[1].Text, textBoxes[2].Text, textBoxes[3].Text);
            else if (DictionaryType == "Места")
                query = string.Format("INSERT INTO Места (Номер_Цеха, Наименование, Ответственное_Лицо, Тип_Места) VALUES ('{0}','{1}','{2}','{3}')", textBoxes[0].Text, textBoxes[1].Text, textBoxes[2].Text, textBoxes[3].Text);
            else if (DictionaryType == "Паспорта отходов")
                query = string.Format("INSERT INTO паспорт_отходов (id_отхода, id_места, Номер_Паспорта, Дата_Утверждения, Норма_Образования) VALUES ({0},{1},'{2}','{3}',{4})", comboBoxes[0].SelectedValue, comboBoxes[1].SelectedValue, textBoxes[0].Text, textBoxes[1].Text, textBoxes[2].Text);
            else if (DictionaryType == "Лимиты")
                query = string.Format("INSERT INTO лимиты (ID_Отхода, Год, Утвержденный_Лимит, Реквизиты_Документа) VALUES ({0},{1},{2},'{3}')", comboBoxes[0].SelectedValue, textBoxes[0].Text, textBoxes[1].Text, textBoxes[2].Text);

            ExecuteNonQuery(query);
        }

        private void UpdateRecord()
        {
            string query = "";
            string table = "", idCol = "";
            if (DictionaryType == "Виды отходов")
            {
                table = "виды_отходов"; idCol = "id_Отхода";
                query = string.Format("UPDATE виды_отходов SET Код_фкко='{0}', Наименование='{1}', Класс_Опасности={2}, Агрегатное_Состояние='{3}' WHERE id_Отхода={4}", textBoxes[0].Text, textBoxes[1].Text, textBoxes[2].Text, textBoxes[3].Text, RecordId);
            }
            else if (DictionaryType == "Места")
            {
                table = "Места"; idCol = "id_Места";
                query = string.Format("UPDATE Места SET Номер_Цеха='{0}', Наименование='{1}', Ответственное_Лицо='{2}', Тип_Места='{3}' WHERE id_Места={4}", textBoxes[0].Text, textBoxes[1].Text, textBoxes[2].Text, textBoxes[3].Text, RecordId);
            }
            else if (DictionaryType == "Паспорта отходов")
            {
                table = "паспорт_отходов"; idCol = "id_Паспорта";
                query = string.Format("UPDATE паспорт_отходов SET id_отхода={0}, id_места={1}, Номер_Паспорта='{2}', Дата_Утверждения='{3}', Норма_Образования={4} WHERE id_Паспорта={5}", comboBoxes[0].SelectedValue, comboBoxes[1].SelectedValue, textBoxes[0].Text, textBoxes[1].Text, textBoxes[2].Text, RecordId);
            }
            else if (DictionaryType == "Лимиты")
            {
                table = "лимиты"; idCol = "ID_Лимита";
                query = string.Format("UPDATE лимиты SET ID_Отхода={0}, Год={1}, Утвержденный_Лимит={2}, Реквизиты_Документа='{3}' WHERE ID_Лимита={4}", comboBoxes[0].SelectedValue, textBoxes[0].Text, textBoxes[1].Text, textBoxes[2].Text, RecordId);
            }

            ExecuteNonQuery(query);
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