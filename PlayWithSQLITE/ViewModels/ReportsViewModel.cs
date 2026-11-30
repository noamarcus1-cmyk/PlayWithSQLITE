using System.Collections.ObjectModel;
using System.Windows.Input;
using Microsoft.Maui.Controls;
using PlayWithSQLITE.Models.DTOs;
using PlayWithSQLITE.Services;

namespace PlayWithSQLITE.ViewModels;

public class ReportsViewModel : BaseViewModel
{
    private readonly IDatabaseService _databaseService;
    private string _statusMessage = string.Empty;

    public ObservableCollection<CourseGradeSummary> CourseSummaries { get; } = new();
    public ObservableCollection<GradeLevelCount> GradeDistributions { get; } = new();

    public string StatusMessage
    {
        get => _statusMessage;
        set
        {
            if (_statusMessage == value) return;
            _statusMessage = value;
            OnPropertyChanged();
        }
    }

    public ICommand? LoadReportsCommand { get; }
    public ICommand? SeedDataCommand { get; }
    public ICommand? ClearDataCommand { get; }

    public ReportsViewModel(IDatabaseService databaseService)
    {
        _databaseService = databaseService;
        Title = "דוחות ושאילתות מתקדמות (JOIN & GROUP BY)";

        LoadReportsCommand = new Command(async () => await LoadReportsAsync());
        SeedDataCommand = new Command(async () => await SeedDataAsync());
        ClearDataCommand = new Command(async () => await ClearDataAsync());
    }

    public async Task LoadReportsAsync()
    {
        if (IsLoading) return;
        try
        {
            IsLoading = true;
            var summaries = await _databaseService.GetCourseGradeSummariesAsync();
            CourseSummaries.Clear();
            foreach (var item in summaries)
            {
                CourseSummaries.Add(item);
            }

            var distributions = await _databaseService.GetStudentDistributionByGradeLevelAsync();
            GradeDistributions.Clear();
            foreach (var item in distributions)
            {
                GradeDistributions.Add(item);
            }

            StatusMessage = $"נטענו {CourseSummaries.Count} דוחות קורסים ו-{GradeDistributions.Count} שכבות.";
        }
        catch (Exception ex)
        {
            StatusMessage = $"שגיאה בטעינת הדוחות: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }

    private async Task SeedDataAsync()
    {
        if (IsLoading) return;
        try
        {
            IsLoading = true;
            await _databaseService.SeedSampleDataAsync();
        }
        finally
        {
            IsLoading = false;
        }

        await LoadReportsAsync();
    }

    private async Task ClearDataAsync()
    {
        if (IsLoading) return;
        try
        {
            IsLoading = true;
            await _databaseService.ClearAllDataAsync();
            CourseSummaries.Clear();
            GradeDistributions.Clear();
            StatusMessage = "כל הנתונים נוקו בהצלחה.";
        }
        finally
        {
            IsLoading = false;
        }
    }
}