#nullable disable

namespace RaceLog;

partial class Form1
{
    private System.ComponentModel.IContainer components;
    private BindingSource source;
    private TextBox txtDriver;
    private ComboBox cmbCar;
    private ComboBox cmbTrack;
    private TextBox txtSeconds;
    private TextBox txtSearch;
    private ComboBox cmbTrackFilter;
    private Button btnFilter;
    private Button btnResetFilter;
    private DataGridView gridResults;
    private Button btnAdd;
    private Button btnUpdate;
    private Button btnDelete;
    private Button btnClear;
    private Button btnReload;
    private Button btnSaveJson;
    private Button btnLoadJson;
    private Button btnSaveXml;
    private Button btnLoadXml;
    private Label lblStatus;
    private Label lblStorage;

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            components?.Dispose();

        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        source = new BindingSource(components);
        var lblDriver = new Label();
        txtDriver = new TextBox();
        var lblCar = new Label();
        cmbCar = new ComboBox();
        var lblTrack = new Label();
        cmbTrack = new ComboBox();
        var lblSeconds = new Label();
        txtSeconds = new TextBox();
        var lblSearch = new Label();
        txtSearch = new TextBox();
        var lblTrackFilter = new Label();
        cmbTrackFilter = new ComboBox();
        btnFilter = new Button();
        btnResetFilter = new Button();
        gridResults = new DataGridView();
        btnAdd = new Button();
        btnUpdate = new Button();
        btnDelete = new Button();
        btnClear = new Button();
        btnReload = new Button();
        btnSaveJson = new Button();
        btnLoadJson = new Button();
        btnSaveXml = new Button();
        btnLoadXml = new Button();
        lblStatus = new Label();
        lblStorage = new Label();
        var colId = new DataGridViewTextBoxColumn();
        var colDriver = new DataGridViewTextBoxColumn();
        var colCar = new DataGridViewTextBoxColumn();
        var colTrack = new DataGridViewTextBoxColumn();
        var colLapSeconds = new DataGridViewTextBoxColumn();
        ((System.ComponentModel.ISupportInitialize)source).BeginInit();
        ((System.ComponentModel.ISupportInitialize)gridResults).BeginInit();
        SuspendLayout();

        lblDriver.AutoSize = true;
        lblDriver.Location = new Point(24, 20);
        lblDriver.Name = "lblDriver";
        lblDriver.Text = "Пилот";

        txtDriver.Location = new Point(24, 43);
        txtDriver.Name = "txtDriver";
        txtDriver.Size = new Size(220, 25);
        txtDriver.TabIndex = 0;

        lblCar.AutoSize = true;
        lblCar.Location = new Point(260, 20);
        lblCar.Name = "lblCar";
        lblCar.Text = "Автомобиль";

        cmbCar.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbCar.Location = new Point(260, 43);
        cmbCar.Name = "cmbCar";
        cmbCar.Size = new Size(153, 25);
        cmbCar.TabIndex = 1;

        lblTrack.AutoSize = true;
        lblTrack.Location = new Point(429, 20);
        lblTrack.Name = "lblTrack";
        lblTrack.Text = "Трасса";

        cmbTrack.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbTrack.Location = new Point(429, 43);
        cmbTrack.Name = "cmbTrack";
        cmbTrack.Size = new Size(205, 25);
        cmbTrack.TabIndex = 2;

        lblSeconds.AutoSize = true;
        lblSeconds.Location = new Point(650, 20);
        lblSeconds.Name = "lblSeconds";
        lblSeconds.Text = "Время круга, с";

        txtSeconds.Location = new Point(650, 43);
        txtSeconds.Name = "txtSeconds";
        txtSeconds.Size = new Size(112, 25);
        txtSeconds.TabIndex = 3;

        lblSearch.AutoSize = true;
        lblSearch.Location = new Point(24, 84);
        lblSearch.Name = "lblSearch";
        lblSearch.Text = "Поиск по пилоту";

        txtSearch.Location = new Point(24, 107);
        txtSearch.Name = "txtSearch";
        txtSearch.Size = new Size(220, 25);
        txtSearch.TabIndex = 4;

        lblTrackFilter.AutoSize = true;
        lblTrackFilter.Location = new Point(260, 84);
        lblTrackFilter.Name = "lblTrackFilter";
        lblTrackFilter.Text = "Трасса для поиска";

        cmbTrackFilter.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbTrackFilter.Location = new Point(260, 107);
        cmbTrackFilter.Name = "cmbTrackFilter";
        cmbTrackFilter.Size = new Size(205, 25);
        cmbTrackFilter.TabIndex = 5;

        btnFilter.Location = new Point(481, 103);
        btnFilter.Name = "btnFilter";
        btnFilter.Size = new Size(105, 34);
        btnFilter.TabIndex = 6;
        btnFilter.Text = "Найти";
        btnFilter.Click += btnFilter_Click;

        btnResetFilter.Location = new Point(596, 103);
        btnResetFilter.Name = "btnResetFilter";
        btnResetFilter.Size = new Size(134, 34);
        btnResetFilter.TabIndex = 7;
        btnResetFilter.Text = "Сброс поиска";
        btnResetFilter.Click += btnResetFilter_Click;

        gridResults.AllowUserToAddRows = false;
        gridResults.AllowUserToDeleteRows = false;
        gridResults.AllowUserToResizeRows = false;
        gridResults.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        gridResults.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        gridResults.BackgroundColor = SystemColors.Window;
        gridResults.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        gridResults.Columns.AddRange(new DataGridViewColumn[] { colId, colDriver, colCar, colTrack, colLapSeconds });
        gridResults.MultiSelect = false;
        gridResults.ReadOnly = true;
        gridResults.RowHeadersVisible = false;
        gridResults.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        gridResults.Location = new Point(24, 151);
        gridResults.Name = "gridResults";
        gridResults.Size = new Size(800, 254);
        gridResults.TabIndex = 8;
        gridResults.SelectionChanged += gridResults_SelectionChanged;

        btnAdd.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnAdd.Location = new Point(24, 422);
        btnAdd.Name = "btnAdd";
        btnAdd.Size = new Size(114, 34);
        btnAdd.TabIndex = 9;
        btnAdd.Text = "Добавить";
        btnAdd.Click += btnAdd_Click;

        btnUpdate.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnUpdate.Location = new Point(148, 422);
        btnUpdate.Name = "btnUpdate";
        btnUpdate.Size = new Size(157, 34);
        btnUpdate.TabIndex = 10;
        btnUpdate.Text = "Сохранить правку";
        btnUpdate.Click += btnUpdate_Click;

        btnDelete.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnDelete.Location = new Point(315, 422);
        btnDelete.Name = "btnDelete";
        btnDelete.Size = new Size(159, 34);
        btnDelete.TabIndex = 11;
        btnDelete.Text = "Удалить выбранную";
        btnDelete.Click += btnDelete_Click;

        btnClear.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnClear.Location = new Point(484, 422);
        btnClear.Name = "btnClear";
        btnClear.Size = new Size(132, 34);
        btnClear.TabIndex = 12;
        btnClear.Text = "Очистить поля";
        btnClear.Click += btnClear_Click;

        btnReload.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnReload.Location = new Point(626, 422);
        btnReload.Name = "btnReload";
        btnReload.Size = new Size(111, 34);
        btnReload.TabIndex = 13;
        btnReload.Text = "Обновить";
        btnReload.Click += btnReload_Click;

        btnSaveJson.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnSaveJson.Location = new Point(24, 465);
        btnSaveJson.Name = "btnSaveJson";
        btnSaveJson.Size = new Size(113, 34);
        btnSaveJson.TabIndex = 14;
        btnSaveJson.Text = "В JSON";
        btnSaveJson.Click += btnSaveJson_Click;

        btnLoadJson.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnLoadJson.Location = new Point(147, 465);
        btnLoadJson.Name = "btnLoadJson";
        btnLoadJson.Size = new Size(113, 34);
        btnLoadJson.TabIndex = 15;
        btnLoadJson.Text = "Из JSON";
        btnLoadJson.Click += btnLoadJson_Click;

        btnSaveXml.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnSaveXml.Location = new Point(270, 465);
        btnSaveXml.Name = "btnSaveXml";
        btnSaveXml.Size = new Size(113, 34);
        btnSaveXml.TabIndex = 16;
        btnSaveXml.Text = "В XML";
        btnSaveXml.Click += btnSaveXml_Click;

        btnLoadXml.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnLoadXml.Location = new Point(393, 465);
        btnLoadXml.Name = "btnLoadXml";
        btnLoadXml.Size = new Size(113, 34);
        btnLoadXml.TabIndex = 17;
        btnLoadXml.Text = "Из XML";
        btnLoadXml.Click += btnLoadXml_Click;

        lblStatus.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        lblStatus.Location = new Point(24, 511);
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new Size(800, 25);

        lblStorage.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        lblStorage.Location = new Point(24, 539);
        lblStorage.Name = "lblStorage";
        lblStorage.Size = new Size(800, 25);
        lblStorage.ForeColor = SystemColors.GrayText;

        colId.DataPropertyName = "Id";
        colId.FillWeight = 35;
        colId.HeaderText = "Id";
        colId.Name = "colId";
        colId.SortMode = DataGridViewColumnSortMode.NotSortable;

        colDriver.DataPropertyName = "Driver";
        colDriver.FillWeight = 95;
        colDriver.HeaderText = "Пилот";
        colDriver.Name = "colDriver";
        colDriver.SortMode = DataGridViewColumnSortMode.NotSortable;

        colCar.DataPropertyName = "Car";
        colCar.FillWeight = 72;
        colCar.HeaderText = "Автомобиль";
        colCar.Name = "colCar";
        colCar.SortMode = DataGridViewColumnSortMode.NotSortable;

        colTrack.DataPropertyName = "Track";
        colTrack.FillWeight = 105;
        colTrack.HeaderText = "Трасса";
        colTrack.Name = "colTrack";
        colTrack.SortMode = DataGridViewColumnSortMode.NotSortable;

        colLapSeconds.DataPropertyName = "LapSeconds";
        colLapSeconds.FillWeight = 45;
        colLapSeconds.HeaderText = "Время, с";
        colLapSeconds.Name = "colLapSeconds";
        colLapSeconds.SortMode = DataGridViewColumnSortMode.NotSortable;

        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(848, 578);
        Controls.AddRange(new Control[]
        {
            lblDriver, txtDriver, lblCar, cmbCar, lblTrack, cmbTrack, lblSeconds, txtSeconds,
            lblSearch, txtSearch, lblTrackFilter, cmbTrackFilter, btnFilter, btnResetFilter, gridResults,
            btnAdd, btnUpdate, btnDelete, btnClear, btnReload, btnSaveJson, btnLoadJson, btnSaveXml,
            btnLoadXml, lblStatus, lblStorage
        });
        Font = new Font("Segoe UI", 10F);
        MinimumSize = new Size(800, 530);
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "RaceLog | Каталог заездов";
        Load += Form1_Load;
        ((System.ComponentModel.ISupportInitialize)source).EndInit();
        ((System.ComponentModel.ISupportInitialize)gridResults).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}
