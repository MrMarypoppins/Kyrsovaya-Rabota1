using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Курсовая_работа
{
    public partial class Form1 : Form
    {
        string connstring = "server=localhost;user=root;password=root123;database=fom;charset=utf8;";

        public Form1()
        {
            InitializeComponent();
        }

        private DataTable ExecuteQuery(string query)
        {
            DataTable table = new DataTable();
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connstring))
                {
                    conn.Open();
                    using (MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn))
                    {
                        adapter.Fill(table);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка БД: " + ex.Message);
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

        // ==================== ЗАГРУЗКА ФОРМЫ ====================
        private void Form1_Load(object sender, EventArgs e)
        {
            lblDate.Text = DateTime.Now.ToString("dd.MM.yyyy");
            cmbDictionaryType.SelectedIndex = 0;
            cmbOperationType.SelectedIndex = 0;
            LoadWasteTypes();
            LoadMovements();
            LoadPassports();
        }

        // ==================== СПРАВОЧНИКИ ====================
        private void cmbDictionaryType_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadDictionary();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadDictionary();
        }

        private void LoadDictionary()
        {
            if (cmbDictionaryType.SelectedIndex == -1) return;
            string selected = cmbDictionaryType.SelectedItem.ToString();
            string query = "";

            if (selected == "Виды отходов")
                query = "SELECT id_Отхода, Код_фкко AS 'Код ФККО', Наименование, Класс_Опасности AS 'Класс', Агрегатное_Состояние AS 'Состояние' FROM виды_отходов";
            else if (selected == "Места")
                query = "SELECT id_Места, Номер_Цеха AS 'Цех', Наименование, Ответственное_Лицо AS 'Ответственный', Тип_Места AS 'Тип' FROM Места";
            else if (selected == "Паспорта отходов")
                query = "SELECT п.id_Паспорта, п.Номер_Паспорта AS 'Номер', во.Наименование AS 'Отход', п.Дата_Утверждения AS 'Дата', п.Норма_Образования AS 'Норма' FROM паспорт_отходов п JOIN виды_отходов во ON п.id_отхода = во.id_Отхода";
            else if (selected == "Лимиты")
                query = "SELECT л.ID_Лимита, во.Наименование AS 'Отход', л.Год, л.Утвержденный_Лимит AS 'Лимит', л.Реквизиты_Документа AS 'Документ' FROM лимиты л JOIN виды_отходов во ON л.ID_Отхода = во.id_Отхода";
            else return;

            dgvReferences.DataSource = null;
            DataTable data = ExecuteQuery(query);
            dgvReferences.DataSource = data;
            if (dgvReferences.Columns.Count > 0) dgvReferences.Columns[0].Visible = false;
            lblStatus.Text = "Записей: " + data.Rows.Count;
        }

        private void btnAddRef_Click(object sender, EventArgs e)
        {
            if (cmbDictionaryType.SelectedIndex == -1) return;
            ReferenceForm form = new ReferenceForm();
            form.DictionaryType = cmbDictionaryType.SelectedItem.ToString();
            if (form.ShowDialog() == DialogResult.OK) LoadDictionary();
        }

        private void btnEditRef_Click(object sender, EventArgs e)
        {
            if (dgvReferences.SelectedRows.Count == 0) { MessageBox.Show("Выберите запись!"); return; }
            int id = Convert.ToInt32(dgvReferences.SelectedRows[0].Cells[0].Value);
            ReferenceForm form = new ReferenceForm();
            form.DictionaryType = cmbDictionaryType.SelectedItem.ToString();
            form.RecordId = id;
            if (form.ShowDialog() == DialogResult.OK) LoadDictionary();
        }

        private void btnDeleteRef_Click(object sender, EventArgs e)
        {
            if (dgvReferences.SelectedRows.Count == 0) { MessageBox.Show("Выберите запись!"); return; }
            int id = Convert.ToInt32(dgvReferences.SelectedRows[0].Cells[0].Value);
            string name = dgvReferences.SelectedRows[0].Cells[1].Value.ToString();
            if (MessageBox.Show("Удалить " + name + "?", "Удаление", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                string table = "", col = "";
                string sel = cmbDictionaryType.SelectedItem.ToString();
                if (sel == "Виды отходов") { table = "виды_отходов"; col = "id_Отхода"; }
                else if (sel == "Места") { table = "Места"; col = "id_Места"; }
                else if (sel == "Паспорта отходов") { table = "паспорт_отходов"; col = "id_Паспорта"; }
                else if (sel == "Лимиты") { table = "лимиты"; col = "ID_Лимита"; }
                ExecuteNonQuery("DELETE FROM " + table + " WHERE " + col + " = " + id);
                LoadDictionary();
                lblStatus.Text = "Удалено";
            }
        }

        // ==================== ДВИЖЕНИЯ ====================
        private void LoadWasteTypes()
        {
            DataTable wastes = ExecuteQuery("SELECT Наименование FROM виды_отходов");
            cmbWasteType.Items.Clear();
            cmbWasteType.Items.Add("Все");
            foreach (DataRow row in wastes.Rows) cmbWasteType.Items.Add(row[0].ToString());
            cmbWasteType.SelectedIndex = 0;
        }

        private void LoadMovements()
        {
            string query = @"SELECT д.id_записи, д.Дата_Операции AS 'Дата', во.Наименование AS 'Отход', д.Тип_Операции AS 'Тип', д.Количество AS 'Кол-во', д.Единица_Измерения AS 'Ед.', м1.Наименование AS 'Откуда', м2.Наименование AS 'Куда', COALESCE(к.Наименование,'-') AS 'Контрагент', COALESCE(д.Номер_Документа,'-') AS 'Документ', COALESCE(д.Примечание,'') AS 'Примечание' FROM движение_отходов д JOIN виды_отходов во ON д.id_Отхода=во.id_Отхода JOIN места м1 ON д.id_Места_Источника=м1.id_Места JOIN места м2 ON д.id_Места_Назначения=м2.id_Места LEFT JOIN контрагенты к ON д.id_Контрагента=к.id_Контрагента";

            List<string> cond = new List<string>();
            cond.Add("д.Дата_Операции >= '" + dtpFrom.Value.ToString("yyyy-MM-dd") + "'");
            cond.Add("д.Дата_Операции <= '" + dtpTo.Value.ToString("yyyy-MM-dd") + "'");
            if (cmbOperationType.SelectedIndex > 0) cond.Add("д.Тип_Операции = '" + cmbOperationType.SelectedItem + "'");
            if (cmbWasteType.SelectedIndex > 0) cond.Add("во.Наименование = '" + cmbWasteType.SelectedItem + "'");

            query += " WHERE " + string.Join(" AND ", cond) + " ORDER BY д.Дата_Операции DESC";

            DataTable data = ExecuteQuery(query);
            dgvMovements.DataSource = data;
            if (dgvMovements.Columns.Count > 0) dgvMovements.Columns["id_записи"].Visible = false;
            lblStatus.Text = "Операций: " + data.Rows.Count;
        }

        private void btnApplyFilter_Click(object sender, EventArgs e)
        {
            LoadMovements();
        }

        private void btnAddMovement_Click(object sender, EventArgs e)
        {
            MovementForm form = new MovementForm();
            if (form.ShowDialog() == DialogResult.OK) LoadMovements();
        }

        private void btnEditMovement_Click(object sender, EventArgs e)
        {
            if (dgvMovements.SelectedRows.Count == 0) { MessageBox.Show("Выберите операцию!"); return; }
            int id = Convert.ToInt32(dgvMovements.SelectedRows[0].Cells["id_записи"].Value);
            MovementForm form = new MovementForm();
            form.RecordId = id;
            if (form.ShowDialog() == DialogResult.OK) LoadMovements();
        }

        private void dgvMovements_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvMovements.SelectedRows.Count > 0)
            {
                txtDocNumber.Text = dgvMovements.SelectedRows[0].Cells["Документ"].Value?.ToString() ?? "";
                txtNote.Text = dgvMovements.SelectedRows[0].Cells["Примечание"].Value?.ToString() ?? "";
            }
        }

        // ==================== ОТЧЁТНОСТЬ ====================
        private void LoadPassports()
        {
            string query = @"SELECT п.Номер_Паспорта AS 'Номер паспорта', во.Наименование AS 'Вид отхода', п.Дата_Утверждения AS 'Дата утв.', п.Норма_Образования AS 'Норма обр.' FROM паспорт_отходов п JOIN виды_отходов во ON п.id_отхода=во.id_Отхода ORDER BY п.Дата_Утверждения DESC";
            dgvPassports.DataSource = ExecuteQuery(query);
        }

        private void btnShowLimits_Click(object sender, EventArgs e)
        {
            string query = @"SELECT во.Наименование AS 'Вид отхода', л.Утвержденный_Лимит AS 'Лимит', во.Агрегатное_Состояние AS 'Ед.', л.Реквизиты_Документа AS 'Документ' FROM лимиты л JOIN виды_отходов во ON л.ID_Отхода=во.id_Отхода WHERE л.Год=" + nudYear.Value;
            dgvLimits.DataSource = ExecuteQuery(query);
            lblStatus.Text = "Лимиты за " + nudYear.Value + " год";
        }

        private void btnPrintReport_Click(object sender, EventArgs e)
        {
            try
            {
                // Определяем, какую таблицу печатать
                string title = "";
                DataGridView dgv = null;

                if (dgvLimits.Rows.Count > 0)
                {
                    dgv = dgvLimits;
                    title = $"Лимиты образования отходов за {nudYear.Value} год";
                }
                else if (dgvPassports.Rows.Count > 0)
                {
                    dgv = dgvPassports;
                    title = "Паспорта отходов";
                }

                if (dgv == null || dgv.Rows.Count == 0)
                {
                    MessageBox.Show("Нет данных для печати!", "Предупреждение");
                    return;
                }

                PrintDataGridView(dgv, title);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка печати: " + ex.Message);
            }
        }

        private void PrintDataGridView(DataGridView dgv, string title)
        {
            if (dgv == null || dgv.Rows.Count == 0)
            {
                MessageBox.Show("Нет данных для печати!", "Предупреждение");
                return;
            }

            // Создаём документ для печати
            System.Drawing.Printing.PrintDocument doc = new System.Drawing.Printing.PrintDocument();
            doc.DocumentName = title;

            doc.PrintPage += (sender, e) =>
            {
                // Настройки шрифтов
                Font titleFont = new Font("Arial", 14, FontStyle.Bold);
                Font headerFont = new Font("Arial", 10, FontStyle.Bold);
                Font cellFont = new Font("Arial", 9);

                float y = 50;  // Отступ сверху
                float x = 50;  // Отступ слева
                float rowHeight = 25;

                // Заголовок отчёта
                e.Graphics.DrawString(title, titleFont, Brushes.Black, x, y);
                y += 40;

                // Дата печати
                e.Graphics.DrawString("Дата: " + DateTime.Now.ToString("dd.MM.yyyy"), cellFont, Brushes.Gray, x, y);
                y += 30;

                // Ширина колонок (равномерно)
                int visibleCols = 0;
                foreach (DataGridViewColumn col in dgv.Columns)
                    if (col.Visible) visibleCols++;

                float pageWidth = e.PageBounds.Width - 100;  // Поля по 50 с каждой стороны
                float colWidth = pageWidth / visibleCols;

                // Шапка таблицы (фон)
                e.Graphics.FillRectangle(Brushes.LightGray, x, y, pageWidth, rowHeight);

                // Заголовки колонок
                float colX = x;
                foreach (DataGridViewColumn col in dgv.Columns)
                {
                    if (col.Visible)
                    {
                        e.Graphics.DrawString(col.HeaderText, headerFont, Brushes.Black, colX + 3, y + 5);
                        colX += colWidth;
                    }
                }
                y += rowHeight;

                // Строки данных
                foreach (DataGridViewRow row in dgv.Rows)
                {
                    if (!row.IsNewRow)
                    {
                        colX = x;

                        foreach (DataGridViewCell cell in row.Cells)
                        {
                            if (cell.Visible)
                            {
                                string text = cell.Value?.ToString() ?? "";
                                e.Graphics.DrawString(text, cellFont, Brushes.Black, colX + 3, y + 5);
                                colX += colWidth;
                            }
                        }

                        // Линия под строкой
                        e.Graphics.DrawLine(Pens.Gray, x, y + rowHeight, x + pageWidth, y + rowHeight);
                        y += rowHeight;

                        // Если не помещается — новая страница
                        if (y > e.PageBounds.Height - 100)
                        {
                            e.HasMorePages = true;
                            return;
                        }
                    }
                }
            };

            // Показываем окно печати
            PrintDialog printDialog = new PrintDialog();
            printDialog.Document = doc;
            printDialog.AllowSomePages = true;

            if (printDialog.ShowDialog() == DialogResult.OK)
            {
                doc.Print();
                lblStatus.Text = "Документ отправлен на печать";
            }
        }

        private void btnExportExcel_Click(object sender, EventArgs e)
        {
            DataGridView dgv = null;
            if (dgvLimits.Rows.Count > 0) dgv = dgvLimits;
            else if (dgvPassports.Rows.Count > 0) dgv = dgvPassports;

            if (dgv == null) { MessageBox.Show("Нет данных!"); return; }

            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "CSV|*.csv";
            sfd.FileName = "Отчёт_" + DateTime.Now.ToString("yyyy-MM-dd") + ".csv";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                using (System.IO.StreamWriter w = new System.IO.StreamWriter(sfd.FileName, false, Encoding.UTF8))
                {
                    List<string> h = new List<string>();
                    foreach (DataGridViewColumn c in dgv.Columns) if (c.Visible) h.Add(c.HeaderText);
                    w.WriteLine(string.Join(";", h));
                    foreach (DataGridViewRow r in dgv.Rows)
                    {
                        if (!r.IsNewRow)
                        {
                            List<string> cells = new List<string>();
                            foreach (DataGridViewCell c in r.Cells) if (c.Visible) cells.Add(c.Value?.ToString() ?? "");
                            w.WriteLine(string.Join(";", cells));
                        }
                    }
                }
                lblStatus.Text = "Экспортировано в " + sfd.FileName;
            }
        }
    }
}