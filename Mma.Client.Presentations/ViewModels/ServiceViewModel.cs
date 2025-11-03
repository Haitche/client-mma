using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Mma.Client.Presentations.ViewModels;

public sealed class ServiceViewModel
{
    public string NomDeService { get; init; } = null!;

    private bool _isChecked;

    public bool IsChecked
    {
        get => _isChecked;
        set
        {
            _isChecked = value;
            OnPropertyChanged();
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}
