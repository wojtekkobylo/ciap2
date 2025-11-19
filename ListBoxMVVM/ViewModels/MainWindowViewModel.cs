using System;
using System.Collections.ObjectModel;
using System.Reactive;
using System.Reactive.Linq;
using ListBoxMVVM.Models;
using ReactiveUI;

namespace ListBoxMVVM.ViewModels;

public class MainWindowViewModel : ViewModelBase
{
    public ReactiveCommand<Unit, Unit> ShowSummaryCommand { get; }
    public Interaction<MainWindowViewModel, Unit> ShowSummaryWindow { get; }
    public ObservableCollection<BoardGameModel> BoardGames { get; } = new()
    {
        new BoardGameModel
        {
            Title = "Eurobiznes", Genre = "Ekonomiczna", MinPlayers = 2, MaxPlayers = 3, Rating = 7.0
        },
        new BoardGameModel
        {
            Title = "Senet", Genre = "Historyczna", MinPlayers = 2, MaxPlayers = 2, Rating = 2.4
        },
        new BoardGameModel
        {
            Title = "Tryktrak", Genre = "Strategiczna", MinPlayers = 2, MaxPlayers = 2, Rating = 4.0
        },
        new BoardGameModel
        {
            Title = "Grzybobranie", Genre = "Rodzinna", MinPlayers = 2, MaxPlayers = 4, Rating = 9.0
        },
        
    };
    
    private BoardGameModel _selectedBoardGame;

    public BoardGameModel SelectedBoardGame
    {
        get => _selectedBoardGame;
        set => this.RaiseAndSetIfChanged(ref this._selectedBoardGame, value);
    }
    
    public ReactiveCommand<Unit, Unit> ShowDetailsCommand { get; }

    private void ShowDetails()
    {
        if (this.SelectedBoardGame != null)
        {
            Console.WriteLine($"Gra: {SelectedBoardGame.Title}, {SelectedBoardGame.Genre}, {SelectedBoardGame.MinPlayers}, {SelectedBoardGame.MaxPlayers}, {SelectedBoardGame.Rating}");
        }
        
    }
    
    public MainWindowViewModel()
    {
        var canShow = this
            .WhenAnyValue(x => x.SelectedBoardGame)
            .Select(game => game != null);
        
        ShowDetailsCommand = ReactiveCommand.Create(ShowDetails,  canShow);
    }
}