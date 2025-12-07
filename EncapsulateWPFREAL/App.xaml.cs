using System.Configuration;
using System.Data;
using System.Windows;
using Encaplsulate.Model;
using EncapsulateWPFREAL.ViewModel;
using Microsoft.Win32;

namespace EncapsulateWPFREAL;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App : Application
{
    Model _model = new Model();
    EncapsulateViewModel _viewModel = null!;
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        _viewModel = new EncapsulateViewModel(_model);
        _viewModel.LoadGame += new EventHandler(ViewModel_LoadGame);
        _viewModel.SaveGame += new EventHandler(ViewModel_SaveGame);
        _viewModel.NewGame += new EventHandler(ViewModel_NewGame);
        var window = new MainWindow
        {
            DataContext = _viewModel
        };

        window.Show();
    }
    private void ViewModel_LoadGame(object? sender, System.EventArgs e)
    {
        try
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Title = "bekerites tábla betöltése";
            openFileDialog.Filter = "bekerites tábla|*.txt";
            if (openFileDialog.ShowDialog() == true)
            {
                _model.LoadGame(openFileDialog.FileName);
            }
        }
        catch (Exception)
        {
            MessageBox.Show("A fájl betöltése sikertelen!", "Sudoku", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
    private void ViewModel_SaveGame(object? sender, EventArgs e)
    {
        try
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Title = "bekerites tábla betöltése";
            saveFileDialog.Filter = "bekerites tábla|*.txt";
            if (saveFileDialog.ShowDialog() == true)
            {
                try
                {
                    _model.SaveGame(_viewModel.ButtonColorStateGet(), saveFileDialog.FileName);
                }
                catch (Exception)
                {
                    MessageBox.Show("Játék mentése sikertelen!" + Environment.NewLine + "Hibás az elérési út, vagy a könyvtár nem írható.", "Hiba!", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
        catch
        {
            MessageBox.Show("A fájl mentése sikertelen!", "Encapsulate", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
    private void ViewModel_NewGame(object? sender, EventArgs e)
    {
        _model.NewGame();
    }
}

