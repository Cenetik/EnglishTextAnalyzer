using EnglishTextAnalyzer.Models;
using System;

namespace EnglishTextAnalyzer.ViewModels;

/// <summary>
/// ViewModel для отображения записи слова в словаре
/// </summary>
public class WordEntryViewModel : BaseViewModel
{
    private readonly WordEntry _model;
    private bool _isSelected;

    public WordEntryViewModel(WordEntry model)
    {
        _model = model ?? throw new ArgumentNullException(nameof(model));
    }

    public WordEntry Model => _model;

    public int Id => _model.Id;

    public string Word => _model.Word;

    public int Frequency
    {
        get => _model.Frequency;
        set
        {
            if (_model.Frequency != value)
            {
                _model.Frequency = value;
                _model.UpdatedDate = DateTime.UtcNow;
                OnPropertyChanged();
            }
        }
    }

    public string? Translation
    {
        get => _model.Translation;
        set
        {
            if (_model.Translation != value)
            {
                _model.Translation = value;
                _model.UpdatedDate = DateTime.UtcNow;
                OnPropertyChanged();
            }
        }
    }

    public string WordForms => _model.WordForms;

    public DateTime CreatedDate => _model.CreatedDate;

    public DateTime UpdatedDate => _model.UpdatedDate;

    public bool IsSelected
    {
        get => _isSelected;
        set => SetProperty(ref _isSelected, value);
    }

    public string DisplayText => $"{Word} ({Frequency})";

    public string WordFormsDisplay => string.IsNullOrEmpty(WordForms) ? Word :
        string.Join(", ", WordForms.Split(',', StringSplitOptions.RemoveEmptyEntries));
}
