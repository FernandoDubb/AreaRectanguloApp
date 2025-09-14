using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using AreaRectanguloApp.Models;

namespace AreaRectanguloApp.ViewModels;

public partial class MainViewModel : ObservableObject
{
    [ObservableProperty]
    private double baseRect;

    [ObservableProperty]
    private double altura;

    [ObservableProperty]
    private double area;

    [RelayCommand]
    private void CalcularArea()
    {
        var rect = new Rectangulo { Base = BaseRect, Altura = Altura };
        Area = rect.CalcularArea();
    }
}
