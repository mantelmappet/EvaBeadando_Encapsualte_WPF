using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Encaplsulate.Model;
using ELTE.Sudoku.ViewModel;
using System.Windows;
using Encapsulate.WinForms.View;
using System.Windows.Controls;
using System.Windows.Input;

namespace EncapsulateWPFREAL.ViewModel
{
    public class EncapsulateViewModel : ViewModelBase
    {
        #region Fields

        private Model _model;
        private int _state = 0;
        private char _buttonColorState = 'I';
        private char _buttonHoveringColorState = 'R';
        private (int, int)? _currentButton = null;

        #endregion

        #region Properties

        public DelegateCommand ToggleStateCommand { get; private set; }
        public DelegateCommand NewGameCommand { get; private set; }
        public DelegateCommand LoadGameCommand { get; private set; }
        public DelegateCommand SaveGameCommand { get; private set; }
        public DelegateCommand ExitCommand { get; private set; }

        public ObservableCollection<EncapsulateField> Fields { get; set; } = new ObservableCollection<EncapsulateField>();

        private int _redPlayerScore = 0;
        public int RedPlayerScore { get { return _redPlayerScore; } private set { _redPlayerScore = value; OnPropertyChanged(); } }
        private int _gridSize = 10;
        public int GridSize { get { return _gridSize; } private set { _gridSize = value; OnPropertyChanged(); } }
        private int _bluePlayerScore = 0;
        public int BluePlayerScore{ get { return _bluePlayerScore; } private set { _bluePlayerScore = value; OnPropertyChanged(); } }

        public Boolean IsGameSmall
        {
            get { return _model.GameSize == GameSize.Small; }
            set
            {
                if (_model.GameSize == GameSize.Small) return;
                _model.GameSize = GameSize.Small;
                UpdateGridSize();
                OnPropertyChanged(nameof(IsGameSmall));
                OnPropertyChanged(nameof(IsGameMedium));
                OnPropertyChanged(nameof(IsGameBig));
            }
        }
        public Boolean IsGameMedium
        {
            get { return _model.GameSize == GameSize.Medium; }
            set
            {
                if (_model.GameSize == GameSize.Medium) return;
                _model.GameSize = GameSize.Medium;
                UpdateGridSize();
                OnPropertyChanged(nameof(IsGameSmall));
                OnPropertyChanged(nameof(IsGameMedium));
                OnPropertyChanged(nameof(IsGameBig));
            }
        }
        public Boolean IsGameBig
        {
            get { return _model.GameSize == GameSize.Big; }
            set
            {
                if (_model.GameSize == GameSize.Big) return;
                _model.GameSize = GameSize.Big;
                UpdateGridSize();
                OnPropertyChanged(nameof(IsGameSmall));
                OnPropertyChanged(nameof(IsGameMedium));
                OnPropertyChanged(nameof(IsGameBig));
            }
        }
        #endregion

        #region Events

        public event EventHandler? NewGame;
        public event EventHandler? LoadGame;
        public event EventHandler? SaveGame;
        public event EventHandler? ExitGame;

        #endregion

        #region Constructors

        public EncapsulateViewModel(Model model)
        {
            _model = model;
            _model.BoardGenerated += Model_BoardGenerated;
            _model.TilesUpdated += Model_TilesUpdated;
            _model.ButtonColoringChanged += Model_ButtonColoringChanged;
            _model.ScoreBoardUpdated += Model_ScoreBoardUpdate;
            _model.GameEnded += Model_GameOver;

            NewGameCommand = new DelegateCommand(param => OnNewGame());
            LoadGameCommand = new DelegateCommand(param => OnLoadGame());
            SaveGameCommand = new DelegateCommand(param => OnSaveGame());
            ExitCommand = new DelegateCommand(param => OnExitGame());
            ToggleStateCommand = new DelegateCommand(param => OnToggleState());
            UpdateGridSize();
            _model.NewGame();
        }

        #endregion

        #region Model Event Handlers

        private void Model_BoardGenerated(object? sender, Tile[,] tiles)
        {
            Fields.Clear();
            int rows = tiles.GetLength(0);
            int cols = tiles.GetLength(1);

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    Fields.Add(new EncapsulateField
                    {
                        Tag = tiles[i, j].Tag,
                        BackColor = tiles[i, j].BackColor,
                        StepCommand = new DelegateCommand(param => OnStepGame(param)),

                        MouseEnterCommand = new DelegateCommand(param => OnMouseEnter(param)),
                        MouseLeaveCommand = new DelegateCommand(param => OnMouseLeave(param))
                    });
                }
            }
        }

        private void Model_TilesUpdated(object? sender, Tile[,] tiles)
        {
            foreach (var field in Fields)
            {
                (int row, int col) = field.Tag;
                field.BackColor = tiles[row, col].BackColor;
            }
        }

        private void Model_ButtonColoringChanged(object? sender, (char, char) colors)
        {
            _buttonColorState = colors.Item1;
            _buttonHoveringColorState = colors.Item2;
        }

        private void Model_ScoreBoardUpdate(object? sender, (int, int) scores)
        {
            RedPlayerScore = scores.Item1;
            BluePlayerScore = scores.Item2;
        }
        private void Model_GameOver(object? sender, string winnerMessage)
        {
            MessageBox.Show(winnerMessage, "Game Over", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        #endregion

        #region Command Implementations

        private void OnStepGame(object? param)
        {
            if (param is (int row, int col))
            {
                _model.Clicked(_state, (row, col), _buttonColorState, _buttonHoveringColorState);

            }
        }
        private void OnToggleState()
        {
            _state = (_state + 1) % 2;
            if (_currentButton is not null)
            {
                _model.Highlight(((int, int))_currentButton, _state, _buttonHoveringColorState);
                _model.DehighlightForStateChange(((int, int))_currentButton, _state);
            }
        }
        private void OnNewGame()
        {
            NewGame?.Invoke(this, EventArgs.Empty);
        }

        private void OnLoadGame()
        {
            LoadGame?.Invoke(this, EventArgs.Empty);
        }

        private void OnSaveGame()
        {
            SaveGame?.Invoke(this, EventArgs.Empty);
        }

        private void OnExitGame()
        {
            ExitGame?.Invoke(this, EventArgs.Empty);
        }
        private void OnMouseEnter(object? param)
        {
            if (param is (int row, int col))
            {
                _model.Highlight((row, col), _state, _buttonHoveringColorState);
                _currentButton = (row, col);
            }
        }

        private void OnMouseLeave(object? param)
        {
            if (param is (int row, int col))
            {
                _model.Dehighlight((row, col));
            }
            _currentButton = null;
        }
        public char ButtonColorStateGet()
        {
            return _buttonColorState;
        }
        private void UpdateGridSize()
        {
            GridSize = _model.GameSize switch
            {
                GameSize.Small => 6,
                GameSize.Medium => 8,
                GameSize.Big => 10,
                _ => 10,
            };
        }
        #endregion
    }
}