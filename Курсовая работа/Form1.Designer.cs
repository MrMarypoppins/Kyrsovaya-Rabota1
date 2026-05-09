
using System;

namespace Курсовая_работа
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TabControl tabControlMain;
        private System.Windows.Forms.TabPage tabPageReferences;
        private System.Windows.Forms.TabPage tabPageMovements;
        private System.Windows.Forms.TabPage tabPageReports;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel lblStatus;
        private System.Windows.Forms.ToolStripStatusLabel lblDate;
        private System.Windows.Forms.ComboBox cmbDictionaryType;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.DataGridView dgvReferences;
        private System.Windows.Forms.Button btnAddRef;
        private System.Windows.Forms.Button btnEditRef;
        private System.Windows.Forms.Button btnDeleteRef;
        private System.Windows.Forms.GroupBox groupBoxFilters;
        private System.Windows.Forms.DateTimePicker dtpFrom;
        private System.Windows.Forms.DateTimePicker dtpTo;
        private System.Windows.Forms.ComboBox cmbOperationType;
        private System.Windows.Forms.ComboBox cmbWasteType;
        private System.Windows.Forms.Button btnApplyFilter;
        private System.Windows.Forms.DataGridView dgvMovements;
        private System.Windows.Forms.Button btnAddMovement;
        private System.Windows.Forms.Button btnEditMovement;
        private System.Windows.Forms.GroupBox groupBoxDetails;
        private System.Windows.Forms.TextBox txtDocNumber;
        private System.Windows.Forms.TextBox txtNote;
        private System.Windows.Forms.GroupBox groupBoxLimits;
        private System.Windows.Forms.NumericUpDown nudYear;
        private System.Windows.Forms.Button btnShowLimits;
        private System.Windows.Forms.DataGridView dgvLimits;
        private System.Windows.Forms.GroupBox groupBoxPassports;
        private System.Windows.Forms.DataGridView dgvPassports;
        private System.Windows.Forms.Button btnPrintReport;
        private System.Windows.Forms.Button btnExportExcel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.tabControlMain = new System.Windows.Forms.TabControl();
            this.tabPageReferences = new System.Windows.Forms.TabPage();
            this.cmbDictionaryType = new System.Windows.Forms.ComboBox();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.dgvReferences = new System.Windows.Forms.DataGridView();
            this.btnAddRef = new System.Windows.Forms.Button();
            this.btnEditRef = new System.Windows.Forms.Button();
            this.btnDeleteRef = new System.Windows.Forms.Button();
            this.tabPageMovements = new System.Windows.Forms.TabPage();
            this.groupBoxFilters = new System.Windows.Forms.GroupBox();
            this.dtpFrom = new System.Windows.Forms.DateTimePicker();
            this.dtpTo = new System.Windows.Forms.DateTimePicker();
            this.cmbOperationType = new System.Windows.Forms.ComboBox();
            this.cmbWasteType = new System.Windows.Forms.ComboBox();
            this.btnApplyFilter = new System.Windows.Forms.Button();
            this.dgvMovements = new System.Windows.Forms.DataGridView();
            this.btnAddMovement = new System.Windows.Forms.Button();
            this.btnEditMovement = new System.Windows.Forms.Button();
            this.groupBoxDetails = new System.Windows.Forms.GroupBox();
            this.txtDocNumber = new System.Windows.Forms.TextBox();
            this.txtNote = new System.Windows.Forms.TextBox();
            this.tabPageReports = new System.Windows.Forms.TabPage();
            this.groupBoxLimits = new System.Windows.Forms.GroupBox();
            this.nudYear = new System.Windows.Forms.NumericUpDown();
            this.btnShowLimits = new System.Windows.Forms.Button();
            this.dgvLimits = new System.Windows.Forms.DataGridView();
            this.groupBoxPassports = new System.Windows.Forms.GroupBox();
            this.dgvPassports = new System.Windows.Forms.DataGridView();
            this.btnPrintReport = new System.Windows.Forms.Button();
            this.btnExportExcel = new System.Windows.Forms.Button();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.lblStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblDate = new System.Windows.Forms.ToolStripStatusLabel();
            this.lbl1 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.tabControlMain.SuspendLayout();
            this.tabPageReferences.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReferences)).BeginInit();
            this.tabPageMovements.SuspendLayout();
            this.groupBoxFilters.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMovements)).BeginInit();
            this.groupBoxDetails.SuspendLayout();
            this.tabPageReports.SuspendLayout();
            this.groupBoxLimits.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudYear)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLimits)).BeginInit();
            this.groupBoxPassports.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPassports)).BeginInit();
            this.statusStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControlMain
            // 
            this.tabControlMain.Controls.Add(this.tabPageReferences);
            this.tabControlMain.Controls.Add(this.tabPageMovements);
            this.tabControlMain.Controls.Add(this.tabPageReports);
            this.tabControlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControlMain.Location = new System.Drawing.Point(0, 0);
            this.tabControlMain.Name = "tabControlMain";
            this.tabControlMain.SelectedIndex = 0;
            this.tabControlMain.Size = new System.Drawing.Size(900, 552);
            this.tabControlMain.TabIndex = 0;
            // 
            // tabPageReferences
            // 
            this.tabPageReferences.Controls.Add(this.lbl1);
            this.tabPageReferences.Controls.Add(this.cmbDictionaryType);
            this.tabPageReferences.Controls.Add(this.btnRefresh);
            this.tabPageReferences.Controls.Add(this.dgvReferences);
            this.tabPageReferences.Controls.Add(this.btnAddRef);
            this.tabPageReferences.Controls.Add(this.btnEditRef);
            this.tabPageReferences.Controls.Add(this.btnDeleteRef);
            this.tabPageReferences.Location = new System.Drawing.Point(4, 22);
            this.tabPageReferences.Name = "tabPageReferences";
            this.tabPageReferences.Size = new System.Drawing.Size(892, 526);
            this.tabPageReferences.TabIndex = 0;
            this.tabPageReferences.Text = "Справочники";
            // 
            // cmbDictionaryType
            // 
            this.cmbDictionaryType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDictionaryType.Items.AddRange(new object[] {
            "Виды отходов",
            "Места",
            "Паспорта отходов",
            "Лимиты"});
            this.cmbDictionaryType.Location = new System.Drawing.Point(10, 18);
            this.cmbDictionaryType.Name = "cmbDictionaryType";
            this.cmbDictionaryType.Size = new System.Drawing.Size(180, 21);
            this.cmbDictionaryType.TabIndex = 0;
            this.cmbDictionaryType.SelectedIndexChanged += new System.EventHandler(this.cmbDictionaryType_SelectedIndexChanged);
            // 
            // btnRefresh
            // 
            this.btnRefresh.Location = new System.Drawing.Point(196, 18);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(100, 24);
            this.btnRefresh.TabIndex = 1;
            this.btnRefresh.Text = "Обновить";
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // dgvReferences
            // 
            this.dgvReferences.AllowUserToAddRows = false;
            this.dgvReferences.Location = new System.Drawing.Point(10, 45);
            this.dgvReferences.Name = "dgvReferences";
            this.dgvReferences.ReadOnly = true;
            this.dgvReferences.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvReferences.Size = new System.Drawing.Size(860, 420);
            this.dgvReferences.TabIndex = 2;
            // 
            // btnAddRef
            // 
            this.btnAddRef.Location = new System.Drawing.Point(10, 475);
            this.btnAddRef.Name = "btnAddRef";
            this.btnAddRef.Size = new System.Drawing.Size(90, 30);
            this.btnAddRef.TabIndex = 3;
            this.btnAddRef.Text = "Добавить";
            this.btnAddRef.Click += new System.EventHandler(this.btnAddRef_Click);
            // 
            // btnEditRef
            // 
            this.btnEditRef.Location = new System.Drawing.Point(110, 475);
            this.btnEditRef.Name = "btnEditRef";
            this.btnEditRef.Size = new System.Drawing.Size(90, 30);
            this.btnEditRef.TabIndex = 4;
            this.btnEditRef.Text = "Изменить";
            this.btnEditRef.Click += new System.EventHandler(this.btnEditRef_Click);
            // 
            // btnDeleteRef
            // 
            this.btnDeleteRef.Location = new System.Drawing.Point(210, 475);
            this.btnDeleteRef.Name = "btnDeleteRef";
            this.btnDeleteRef.Size = new System.Drawing.Size(90, 30);
            this.btnDeleteRef.TabIndex = 5;
            this.btnDeleteRef.Text = "Удалить";
            this.btnDeleteRef.Click += new System.EventHandler(this.btnDeleteRef_Click);
            // 
            // tabPageMovements
            // 
            this.tabPageMovements.Controls.Add(this.groupBoxFilters);
            this.tabPageMovements.Controls.Add(this.dgvMovements);
            this.tabPageMovements.Controls.Add(this.btnAddMovement);
            this.tabPageMovements.Controls.Add(this.btnEditMovement);
            this.tabPageMovements.Controls.Add(this.groupBoxDetails);
            this.tabPageMovements.Location = new System.Drawing.Point(4, 22);
            this.tabPageMovements.Name = "tabPageMovements";
            this.tabPageMovements.Size = new System.Drawing.Size(892, 526);
            this.tabPageMovements.TabIndex = 1;
            this.tabPageMovements.Text = "Движения";
            // 
            // groupBoxFilters
            // 
            this.groupBoxFilters.Controls.Add(this.label4);
            this.groupBoxFilters.Controls.Add(this.label3);
            this.groupBoxFilters.Controls.Add(this.label2);
            this.groupBoxFilters.Controls.Add(this.label1);
            this.groupBoxFilters.Controls.Add(this.dtpFrom);
            this.groupBoxFilters.Controls.Add(this.dtpTo);
            this.groupBoxFilters.Controls.Add(this.cmbOperationType);
            this.groupBoxFilters.Controls.Add(this.cmbWasteType);
            this.groupBoxFilters.Controls.Add(this.btnApplyFilter);
            this.groupBoxFilters.Location = new System.Drawing.Point(10, 10);
            this.groupBoxFilters.Name = "groupBoxFilters";
            this.groupBoxFilters.Size = new System.Drawing.Size(860, 80);
            this.groupBoxFilters.TabIndex = 0;
            this.groupBoxFilters.TabStop = false;
            this.groupBoxFilters.Text = "Фильтры";
            // 
            // dtpFrom
            // 
            this.dtpFrom.Location = new System.Drawing.Point(81, 24);
            this.dtpFrom.Name = "dtpFrom";
            this.dtpFrom.Size = new System.Drawing.Size(130, 20);
            this.dtpFrom.TabIndex = 0;
            // 
            // dtpTo
            // 
            this.dtpTo.Location = new System.Drawing.Point(303, 25);
            this.dtpTo.Name = "dtpTo";
            this.dtpTo.Size = new System.Drawing.Size(150, 20);
            this.dtpTo.TabIndex = 1;
            // 
            // cmbOperationType
            // 
            this.cmbOperationType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbOperationType.Items.AddRange(new object[] {
            "Все",
            "Образование",
            "Передача",
            "Утилизация",
            "Размещение"});
            this.cmbOperationType.Location = new System.Drawing.Point(81, 50);
            this.cmbOperationType.Name = "cmbOperationType";
            this.cmbOperationType.Size = new System.Drawing.Size(130, 21);
            this.cmbOperationType.TabIndex = 2;
            // 
            // cmbWasteType
            // 
            this.cmbWasteType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbWasteType.Location = new System.Drawing.Point(303, 50);
            this.cmbWasteType.Name = "cmbWasteType";
            this.cmbWasteType.Size = new System.Drawing.Size(150, 21);
            this.cmbWasteType.TabIndex = 3;
            // 
            // btnApplyFilter
            // 
            this.btnApplyFilter.Location = new System.Drawing.Point(750, 25);
            this.btnApplyFilter.Name = "btnApplyFilter";
            this.btnApplyFilter.Size = new System.Drawing.Size(100, 35);
            this.btnApplyFilter.TabIndex = 4;
            this.btnApplyFilter.Text = "Применить";
            this.btnApplyFilter.Click += new System.EventHandler(this.btnApplyFilter_Click);
            // 
            // dgvMovements
            // 
            this.dgvMovements.AllowUserToAddRows = false;
            this.dgvMovements.Location = new System.Drawing.Point(10, 100);
            this.dgvMovements.Name = "dgvMovements";
            this.dgvMovements.ReadOnly = true;
            this.dgvMovements.Size = new System.Drawing.Size(860, 290);
            this.dgvMovements.TabIndex = 1;
            this.dgvMovements.SelectionChanged += new System.EventHandler(this.dgvMovements_SelectionChanged);
            // 
            // btnAddMovement
            // 
            this.btnAddMovement.Location = new System.Drawing.Point(10, 400);
            this.btnAddMovement.Name = "btnAddMovement";
            this.btnAddMovement.Size = new System.Drawing.Size(130, 30);
            this.btnAddMovement.TabIndex = 2;
            this.btnAddMovement.Text = "Новая операция";
            this.btnAddMovement.Click += new System.EventHandler(this.btnAddMovement_Click);
            // 
            // btnEditMovement
            // 
            this.btnEditMovement.Location = new System.Drawing.Point(150, 400);
            this.btnEditMovement.Name = "btnEditMovement";
            this.btnEditMovement.Size = new System.Drawing.Size(130, 30);
            this.btnEditMovement.TabIndex = 3;
            this.btnEditMovement.Text = "Редактировать";
            this.btnEditMovement.Click += new System.EventHandler(this.btnEditMovement_Click);
            // 
            // groupBoxDetails
            // 
            this.groupBoxDetails.Controls.Add(this.txtDocNumber);
            this.groupBoxDetails.Controls.Add(this.txtNote);
            this.groupBoxDetails.Location = new System.Drawing.Point(300, 400);
            this.groupBoxDetails.Name = "groupBoxDetails";
            this.groupBoxDetails.Size = new System.Drawing.Size(570, 100);
            this.groupBoxDetails.TabIndex = 4;
            this.groupBoxDetails.TabStop = false;
            this.groupBoxDetails.Text = "Детали операции";
            // 
            // txtDocNumber
            // 
            this.txtDocNumber.Location = new System.Drawing.Point(100, 20);
            this.txtDocNumber.Name = "txtDocNumber";
            this.txtDocNumber.ReadOnly = true;
            this.txtDocNumber.Size = new System.Drawing.Size(150, 20);
            this.txtDocNumber.TabIndex = 0;
            // 
            // txtNote
            // 
            this.txtNote.Location = new System.Drawing.Point(100, 50);
            this.txtNote.Multiline = true;
            this.txtNote.Name = "txtNote";
            this.txtNote.ReadOnly = true;
            this.txtNote.Size = new System.Drawing.Size(460, 40);
            this.txtNote.TabIndex = 1;
            // 
            // tabPageReports
            // 
            this.tabPageReports.Controls.Add(this.groupBoxLimits);
            this.tabPageReports.Controls.Add(this.groupBoxPassports);
            this.tabPageReports.Controls.Add(this.btnPrintReport);
            this.tabPageReports.Controls.Add(this.btnExportExcel);
            this.tabPageReports.Location = new System.Drawing.Point(4, 22);
            this.tabPageReports.Name = "tabPageReports";
            this.tabPageReports.Size = new System.Drawing.Size(892, 526);
            this.tabPageReports.TabIndex = 2;
            this.tabPageReports.Text = "Отчётность";
            // 
            // groupBoxLimits
            // 
            this.groupBoxLimits.Controls.Add(this.label7);
            this.groupBoxLimits.Controls.Add(this.nudYear);
            this.groupBoxLimits.Controls.Add(this.btnShowLimits);
            this.groupBoxLimits.Controls.Add(this.dgvLimits);
            this.groupBoxLimits.Location = new System.Drawing.Point(10, 10);
            this.groupBoxLimits.Name = "groupBoxLimits";
            this.groupBoxLimits.Size = new System.Drawing.Size(860, 210);
            this.groupBoxLimits.TabIndex = 0;
            this.groupBoxLimits.TabStop = false;
            this.groupBoxLimits.Text = "Лимиты образования отходов";
            // 
            // nudYear
            // 
            this.nudYear.Location = new System.Drawing.Point(50, 22);
            this.nudYear.Maximum = new decimal(new int[] {
            2030,
            0,
            0,
            0});
            this.nudYear.Minimum = new decimal(new int[] {
            2020,
            0,
            0,
            0});
            this.nudYear.Name = "nudYear";
            this.nudYear.Size = new System.Drawing.Size(80, 20);
            this.nudYear.TabIndex = 0;
            this.nudYear.Value = new decimal(new int[] {
            2026,
            0,
            0,
            0});
            // 
            // btnShowLimits
            // 
            this.btnShowLimits.Location = new System.Drawing.Point(140, 20);
            this.btnShowLimits.Name = "btnShowLimits";
            this.btnShowLimits.Size = new System.Drawing.Size(130, 26);
            this.btnShowLimits.TabIndex = 1;
            this.btnShowLimits.Text = "Показать лимиты";
            this.btnShowLimits.Click += new System.EventHandler(this.btnShowLimits_Click);
            // 
            // dgvLimits
            // 
            this.dgvLimits.AllowUserToAddRows = false;
            this.dgvLimits.Location = new System.Drawing.Point(10, 50);
            this.dgvLimits.Name = "dgvLimits";
            this.dgvLimits.ReadOnly = true;
            this.dgvLimits.Size = new System.Drawing.Size(840, 150);
            this.dgvLimits.TabIndex = 2;
            // 
            // groupBoxPassports
            // 
            this.groupBoxPassports.Controls.Add(this.dgvPassports);
            this.groupBoxPassports.Location = new System.Drawing.Point(10, 230);
            this.groupBoxPassports.Name = "groupBoxPassports";
            this.groupBoxPassports.Size = new System.Drawing.Size(860, 180);
            this.groupBoxPassports.TabIndex = 1;
            this.groupBoxPassports.TabStop = false;
            this.groupBoxPassports.Text = "Паспорта отходов";
            // 
            // dgvPassports
            // 
            this.dgvPassports.AllowUserToAddRows = false;
            this.dgvPassports.Location = new System.Drawing.Point(10, 20);
            this.dgvPassports.Name = "dgvPassports";
            this.dgvPassports.ReadOnly = true;
            this.dgvPassports.Size = new System.Drawing.Size(840, 150);
            this.dgvPassports.TabIndex = 0;
            // 
            // btnPrintReport
            // 
            this.btnPrintReport.Location = new System.Drawing.Point(10, 420);
            this.btnPrintReport.Name = "btnPrintReport";
            this.btnPrintReport.Size = new System.Drawing.Size(130, 35);
            this.btnPrintReport.TabIndex = 2;
            this.btnPrintReport.Text = "Печать отчёта";
            this.btnPrintReport.Click += new System.EventHandler(this.btnPrintReport_Click);
            // 
            // btnExportExcel
            // 
            this.btnExportExcel.Location = new System.Drawing.Point(150, 420);
            this.btnExportExcel.Name = "btnExportExcel";
            this.btnExportExcel.Size = new System.Drawing.Size(130, 35);
            this.btnExportExcel.TabIndex = 3;
            this.btnExportExcel.Text = "Экспорт в Excel";
            this.btnExportExcel.Click += new System.EventHandler(this.btnExportExcel_Click);
            // 
            // statusStrip1
            // 
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblStatus,
            this.lblDate});
            this.statusStrip1.Location = new System.Drawing.Point(0, 552);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(900, 22);
            this.statusStrip1.TabIndex = 1;
            // 
            // lblStatus
            // 
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(824, 17);
            this.lblStatus.Spring = true;
            this.lblStatus.Text = "Готово";
            // 
            // lblDate
            // 
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(61, 17);
            this.lblDate.Text = "01.01.2026";
            // 
            // lbl1
            // 
            this.lbl1.AutoSize = true;
            this.lbl1.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lbl1.Location = new System.Drawing.Point(8, 0);
            this.lbl1.Name = "lbl1";
            this.lbl1.Size = new System.Drawing.Size(132, 15);
            this.lbl1.TabIndex = 2;
            this.lbl1.Text = "Выберите справочник:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.Location = new System.Drawing.Point(6, 28);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(72, 15);
            this.label1.TabIndex = 5;
            this.label1.Text = "Период с:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label2.Location = new System.Drawing.Point(256, 29);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(27, 15);
            this.label2.TabIndex = 6;
            this.label2.Text = "по:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(231, 58);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(66, 13);
            this.label4.TabIndex = 8;
            this.label4.Text = "Вид отхода:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(-5, 58);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(80, 13);
            this.label3.TabIndex = 7;
            this.label3.Text = "Тип операции:";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(16, 24);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(28, 13);
            this.label7.TabIndex = 3;
            this.label7.Text = "Год:";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(900, 574);
            this.Controls.Add(this.tabControlMain);
            this.Controls.Add(this.statusStrip1);
            this.Name = "Form1";
            this.Text = "Учёт отходов предприятия";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.tabControlMain.ResumeLayout(false);
            this.tabPageReferences.ResumeLayout(false);
            this.tabPageReferences.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReferences)).EndInit();
            this.tabPageMovements.ResumeLayout(false);
            this.groupBoxFilters.ResumeLayout(false);
            this.groupBoxFilters.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMovements)).EndInit();
            this.groupBoxDetails.ResumeLayout(false);
            this.groupBoxDetails.PerformLayout();
            this.tabPageReports.ResumeLayout(false);
            this.groupBoxLimits.ResumeLayout(false);
            this.groupBoxLimits.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudYear)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLimits)).EndInit();
            this.groupBoxPassports.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPassports)).EndInit();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.Label lbl1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label7;
    }
}

