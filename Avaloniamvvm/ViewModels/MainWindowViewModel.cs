using System.Threading.Tasks;
using System.Windows.Input;
using Avaloniamvvm.Models;
using Avaloniamvvm.Services;
using CommunityToolkit.Mvvm.Input;

namespace Avaloniamvvm.ViewModels;

public class MainWindowViewModel : ViewModelBase
{
    public MainWindowViewModel()
    {
        SayHelloCommand = new RelayCommand(SayHello);
        InsertCommand = new AsyncRelayCommand(InsertAsync);
        QueryCommand = new AsyncRelayCommand(QueryAsync);
    }

    private string _message = "Hello World";

    public string Message
    {
        get => _message;
        set => SetProperty(ref _message, value);
    }

    public ICommand SayHelloCommand { get; }

    private void SayHello()
    {
        Message = "Hello!";
    }

    public ICommand InsertCommand { get; }

    private IPoetryStorage _poetryStorage = new PoetryStorage();

    private async Task InsertAsync()
    {
        await _poetryStorage.CreateTableAsync();
        await _poetryStorage.InsertAsync(new Poetry
        {
            Name = "Poetry",
            Id = 0
        });
    }

    public ICommand QueryCommand { get; }

    private async Task QueryAsync()
    {
        Message = (await _poetryStorage.ListAsync())[0].Name;
    }
}