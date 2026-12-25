using System.Text.Json;
using System.Xml;
using Microsoft.Data.Sqlite;

namespace RaceLog;

public partial class Form1 : Form
{
    private readonly string storagePath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "RaceLogLab2", "racelog.db");
    private RaceRepository? repository;
    private List<RaceResult> allResults = [];
    private bool rebinding;

    public Form1()
    {
        InitializeComponent();
        cmbCar.Items.AddRange(RaceRules.Cars.ToArray());
        cmbTrack.Items.AddRange(RaceRules.Tracks.ToArray());
        cmbTrackFilter.Items.Add(RaceQuery.AllTracks);
        cmbTrackFilter.Items.AddRange(RaceRules.Tracks.ToArray());
        cmbTrackFilter.SelectedIndex = 0;
        gridResults.AutoGenerateColumns = false;
        gridResults.DataSource = source;
        lblStorage.Text = storagePath;
        ClearInput();
    }

    private void Form1_Load(object? sender, EventArgs e)
    {
        RunOperation(Reload);
    }

    private RaceRepository GetRepository()
    {
        if (repository is not null)
            return repository;

        Directory.CreateDirectory(Path.GetDirectoryName(storagePath)!);
        var storage = new RaceRepository(storagePath);
        storage.Initialize();
        repository = storage;
        return storage;
    }

    private void Reload()
    {
        allResults = GetRepository().GetAll();
        ApplyFilter();
    }

    private void ApplyFilter()
    {
        var visible = RaceQuery.Apply(allResults, txtSearch.Text, cmbTrackFilter.Text);
        rebinding = true;
        try
        {
            source.DataSource = visible;
            ClearGridSelection();
        }
        finally
        {
            rebinding = false;
        }

        ShowStatus($"Показано: {source.Count}. Всего: {allResults.Count}");
    }

    private void ClearGridSelection()
    {
        gridResults.CurrentCell = null;
        gridResults.ClearSelection();
    }

    private void ResetFilter()
    {
        txtSearch.Clear();
        cmbTrackFilter.SelectedIndex = 0;
    }

    private void ClearInput()
    {
        txtDriver.Clear();
        txtSeconds.Clear();
        cmbCar.SelectedIndex = 0;
        cmbTrack.SelectedIndex = 0;
        ClearGridSelection();
        ActiveControl = txtDriver;
    }

    private RaceResult ReadInput(long id)
    {
        if (!int.TryParse(txtSeconds.Text.Trim(), out int seconds))
            throw new ArgumentException("Время должно быть целым числом.");

        var row = new RaceResult
        {
            Id = id,
            Driver = txtDriver.Text.Trim(),
            Car = cmbCar.Text,
            Track = cmbTrack.Text,
            LapSeconds = seconds
        };
        RaceRules.Validate(row);
        return row;
    }

    private RaceResult? SelectedResult()
    {
        return gridResults.SelectedRows.Count == 1
            ? gridResults.SelectedRows[0].DataBoundItem as RaceResult
            : null;
    }

    private void gridResults_SelectionChanged(object? sender, EventArgs e)
    {
        if (rebinding || SelectedResult() is not RaceResult row)
            return;

        txtDriver.Text = row.Driver;
        cmbCar.SelectedItem = row.Car;
        cmbTrack.SelectedItem = row.Track;
        txtSeconds.Text = row.LapSeconds.ToString();
    }

    private void btnAdd_Click(object? sender, EventArgs e)
    {
        RunOperation(() =>
        {
            RaceResult row = ReadInput(0);
            long id = GetRepository().Add(row);
            FinishChange($"Добавлена запись Id {id}.");
        });
    }

    private void btnUpdate_Click(object? sender, EventArgs e)
    {
        RunOperation(() =>
        {
            RaceResult selected = SelectedResult() ?? throw new InvalidOperationException("Сначала выберите строку.");
            GetRepository().Update(ReadInput(selected.Id));
            FinishChange($"Сохранена правка Id {selected.Id}.");
        });
    }

    private void btnDelete_Click(object? sender, EventArgs e)
    {
        RunOperation(() =>
        {
            RaceResult selected = SelectedResult() ?? throw new InvalidOperationException("Сначала выберите строку.");
            if (!Confirm($"Удалить заезд Id {selected.Id}, пилот {selected.Driver}?"))
                return;

            GetRepository().Delete(selected.Id);
            FinishChange($"Удалена запись Id {selected.Id}.");
        });
    }

    private void btnClear_Click(object? sender, EventArgs e)
    {
        ClearInput();
        ShowStatus("Поля и выделение очищены.");
    }

    private void btnReload_Click(object? sender, EventArgs e) => RunOperation(Reload);
    private void btnFilter_Click(object? sender, EventArgs e) => ApplyFilter();
    private void btnResetFilter_Click(object? sender, EventArgs e)
    {
        ResetFilter();
        ApplyFilter();
    }

    private void btnSaveJson_Click(object? sender, EventArgs e) => Export("json", RaceTransfer.SaveJson);
    private void btnSaveXml_Click(object? sender, EventArgs e) => Export("xml", RaceTransfer.SaveXml);
    private void btnLoadJson_Click(object? sender, EventArgs e) => Import("json", RaceTransfer.LoadJson);
    private void btnLoadXml_Click(object? sender, EventArgs e) => Import("xml", RaceTransfer.LoadXml);

    private void Export(string extension, Action<string, List<RaceResult>> save)
    {
        RunOperation(() =>
        {
            using var dialog = new SaveFileDialog
            {
                Title = "Сохранить копию журнала",
                Filter = FormatFilter(extension),
                DefaultExt = extension,
                FileName = "Заезды"
            };
            if (dialog.ShowDialog(this) != DialogResult.OK)
                return;

            if (string.Equals(Path.GetFullPath(dialog.FileName), storagePath, StringComparison.OrdinalIgnoreCase))
                throw new IOException("Выберите отдельный файл для копии. Этот путь занят рабочей базой.");

            List<RaceResult> rows = GetRepository().GetAll();
            save(dialog.FileName, rows);
            ShowStatus($"Сохранено в {extension.ToUpperInvariant()}: {rows.Count} записей.");
        });
    }

    private void Import(string extension, Func<string, List<RaceResult>> load)
    {
        RunOperation(() =>
        {
            using var dialog = new OpenFileDialog
            {
                Title = "Восстановить журнал из копии",
                Filter = FormatFilter(extension)
            };
            if (dialog.ShowDialog(this) != DialogResult.OK)
                return;

            List<RaceResult> rows = load(dialog.FileName);
            RaceRepository storage = GetRepository();
            int currentCount = storage.GetAll().Count;
            if (!Confirm($"Заменить весь журнал? Сейчас записей: {currentCount}. В копии: {rows.Count}."))
                return;

            storage.ReplaceAll(rows);
            ResetFilter();
            FinishChange($"Восстановлено записей: {rows.Count}.");
        });
    }

    private static string FormatFilter(string extension) => $"{extension.ToUpperInvariant()} (*.{extension})|*.{extension}";

    private bool Confirm(string message)
    {
        return MessageBox.Show(this, message, "Подтверждение", MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) == DialogResult.Yes;
    }

    private void FinishChange(string message)
    {
        Reload();
        ClearInput();
        lblStatus.Text = $"{message} {lblStatus.Text}";
    }

    private void RunOperation(Action operation)
    {
        try
        {
            operation();
        }
        catch (Exception ex) when (ex is ArgumentException or IOException or UnauthorizedAccessException
            or SqliteException or JsonException or XmlException or InvalidOperationException)
        {
            ShowStatus(ex.InnerException is null ? ex.Message : ex.GetBaseException().Message, isError: true);
        }
    }

    private void ShowStatus(string message, bool isError = false)
    {
        lblStatus.ForeColor = isError ? Color.Firebrick : SystemColors.ControlText;
        lblStatus.Text = message;
    }
}
