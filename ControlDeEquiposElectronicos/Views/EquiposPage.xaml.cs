using ControlDeEquiposElectronicos.Services;
using ControlDeEquiposElectronicos.ViewModels;

namespace ControlDeEquiposElectronicos.Views;

public partial class EquiposPage : ContentPage
{
    public EquiposPage()
    {
        InitializeComponent();

        var sessionService = Application.Current?
            .Handler?
            .MauiContext?
            .Services?
            .GetService<SessionService>();

        if (sessionService is not null)
        {
            BindingContext = new EquiposViewModel(sessionService);
        }
    }
}