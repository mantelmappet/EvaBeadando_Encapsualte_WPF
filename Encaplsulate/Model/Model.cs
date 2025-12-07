using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using Encaplsulate.Persistance;


namespace Encaplsulate.Model
{
    public class Model
    {
        private int RedPlayerScore = 0;
        private int BluePlayerScore = 0;
        private readonly Board _board = new Board();
        private GameSize _gameSize = GameSize.Small;
        private Tile[,] _tiles = null!;
        private readonly List<(int, int)> _visited = [] ;
        private readonly List<Tile> _surrounding = [];
        private bool isAllWhiteGone = true;
        public GameSize GameSize { get { return _gameSize; } set { _gameSize = value; } }

        public event EventHandler<Tile[,]>? BoardGenerated;
        public event EventHandler<Tile[,]>? TilesUpdated;
        public event EventHandler<(int, int)>? ScoreBoardUpdated;
        public event EventHandler<(char, char)>? ButtonColoringChanged;
        public event EventHandler<string>? GameEnded;
        public void NewGame()
        {
            switch (_gameSize)
            {
                case GameSize.Small:
                    _tiles = _board.MakeBoard(6, 6);
                    break;
                case GameSize.Medium:
                    _tiles = _board.MakeBoard(8, 8);
                    break;
                case GameSize.Big:
                    _tiles = _board.MakeBoard(10, 10);
                    break;
                    default:
                    _tiles = _board.MakeBoard(6, 6);
                    break;
            }

            BoardGenerated?.Invoke(this, _tiles);
            ScoreBoardUpdate();
        }
        public void SaveGame(char ButtonColorState, string fileName)
        {
            FileCreation.SaveGame(TilesToChar(), ButtonColorState, fileName);
        }
        public void LoadGame(string fileName)
        {
            FileLoadIn fileLoad = new FileLoadIn(fileName);
            _tiles = CharToTiles(fileLoad.buttonsReadIn()); 
            BoardGenerated?.Invoke(this, _tiles);
            char nextClickColor = fileLoad.ColorStateGet();
            char nextHoverColor = (nextClickColor == 'I') ? 'R' : 'B';
            ButtonColoringChanged?.Invoke(this, (nextClickColor, nextHoverColor));
            ScoreBoardUpdate();
        }
        public void ScoreBoardUpdate()
        {
            RedPlayerScore = 0;
            BluePlayerScore = 0;
            isAllWhiteGone = true;
            if (_tiles == null)
                return;
            for (int i = 0; i<_tiles.GetLength(0); ++i)
            {
                for (int j = 0; j<_tiles.GetLength(1);++j)
                {
                    if (_tiles[i, j].BackColor == 'L')
                        BluePlayerScore++;
                    if (_tiles[i, j].BackColor == 'P')
                        RedPlayerScore++;
                    if (_tiles[i, j].BackColor == 'W')
                    {
                        isAllWhiteGone = false;
                    }
                }
            }
            ScoreBoardUpdated?.Invoke(this, (RedPlayerScore, BluePlayerScore));
        }
        public void Clicked(int state, (int, int) TileCoord, char ButtonColorState, char ButtonHoveringColorState)
        {
            int clickedRow = TileCoord.Item1;
            int clickedCol = TileCoord.Item2;
            Tile primaryTile = _tiles[clickedRow, clickedCol];
            if (ButtonCheckColor(primaryTile) || primaryTile.BackColor == ButtonHoveringColorState)
            {
                primaryTile.BackColor = ButtonColorState;
            }
            if (state == 0 && clickedRow + 1 < _tiles.GetLength(0))
            {
                Tile downNeighbor = _tiles[clickedRow + 1, clickedCol];
                if (ButtonCheckColor(downNeighbor) || downNeighbor.BackColor == ButtonHoveringColorState)
                {
                    downNeighbor.BackColor = ButtonColorState;
                }
            }
            else if (state == 1 && clickedCol + 1 < _tiles.GetLength(1))
            {
                Tile rightNeighbor = _tiles[clickedRow, clickedCol + 1];
                if (ButtonCheckColor(rightNeighbor) || rightNeighbor.BackColor == ButtonHoveringColorState)
                {
                    rightNeighbor.BackColor = ButtonColorState;
                }
            }

            for (int i = 0; i < _tiles.GetLength(0); ++i)
            {
                for (int j = 0; j < _tiles.GetLength(1); ++j)
                {
                    _visited.Clear();
                    _surrounding.Clear();
                    if (_tiles[i, j].BackColor != ButtonColorState && FloodFill(_tiles[i, j], ButtonColorState))
                    {
                        foreach (Tile a in _tiles)
                        {
                            if (_visited.Contains(((int, int))a.Tag!) && a.BackColor != ButtonColorState)
                            {
                                if (ButtonColorState == 'I')
                                {
                                    a.BackColor = 'P';
                                }
                                else
                                {
                                    a.BackColor = 'L';
                                }
                            }
                        }
                    }
                }
            }
            if (ButtonColorState == 'I')
                ButtonColorState = 'C';
            else
                ButtonColorState = 'I';
            if (ButtonHoveringColorState == 'R')
                ButtonHoveringColorState = 'B';
            else
                ButtonHoveringColorState = 'R';
            ButtonColoringChanged?.Invoke(this, (ButtonColorState,ButtonHoveringColorState));
            TilesUpdated?.Invoke(this, _tiles);
            ScoreBoardUpdate();
            CheckIfGameEnded();
        }

        private void CheckIfGameEnded()
        {
            if (isAllWhiteGone)
            {
                ShowWinningMsg();
            }
        }
        public int TableSizeGet()
        {
            return _tiles.Length;
        }
        private void ShowWinningMsg()
        {
            string winnerChickenDinner = "GAME ENDED IN A DRAW";
            if (BluePlayerScore> RedPlayerScore)
            {
                winnerChickenDinner = "Blue Player WON!";
            }
            else if (BluePlayerScore < RedPlayerScore)
            {
                winnerChickenDinner = "Red Player WON!";
            }
            
            GameEnded?.Invoke(this, winnerChickenDinner);
        }
        public void Highlight((int, int) TileCoord, int State, char ButtonHoveringColorState)
        {
            int row = TileCoord.Item1;
            int col = TileCoord.Item2;
            
            Tile b = _tiles[row, col];
            
            if (ButtonCheckColor(b!))
            {
                
                b.BackColor = ButtonHoveringColorState;
            }

            
            if (row + 1 < _tiles.GetLength(0) && State == 0 && ButtonCheckColor(_tiles[row + 1, col]))
            {
            
                _tiles[row + 1, col].BackColor = ButtonHoveringColorState;
            }
            if (col + 1 < _tiles.GetLength(1) && State == 1 && ButtonCheckColor(_tiles[row, col + 1]))
            {
             
                _tiles[row, col + 1].BackColor = ButtonHoveringColorState;
            }
            TilesUpdated?.Invoke(this, _tiles);
        }
        public char[,] TilesToChar()
        {
            char[,] returnValue = new char[_tiles.GetLength(0), _tiles.GetLength(1)];
            for (int i = 0; i<_tiles.GetLength(0); ++i)
            {
                for (int j = 0; j<_tiles.GetLength(1);++j)
                {
                    returnValue[i, j] = _tiles[i, j].BackColor;
                }
            }
            return returnValue;
        }
        public Tile[,] CharToTiles(char[,] C)
        {
            Tile[,] returnValue = _board.MakeBoard(C.GetLength(0), C.GetLength(1));
            for (int i = 0;i<C.GetLength(0); ++i)
            {
                for (int j = 0; j<C.GetLength(1); ++j)
                {
                    returnValue[i, j].BackColor = C[i, j];
                }
            }
            return returnValue;
        }
        public void Dehighlight((int, int) TileCoord)
        {
            int row = TileCoord.Item1;
            int col = TileCoord.Item2;
            
            Tile b = _tiles[row, col];
            
            if (b!.BackColor == 'R' || b.BackColor == 'B')
            {
                b.BackColor = 'W';
            }


            if (row + 1 < _tiles.GetLength(0) && (_tiles[row + 1, col].BackColor == 'R' || _tiles[row + 1, col].BackColor == 'B'))
            {
                _tiles[row + 1, col].BackColor = 'W';
            }

            if (col + 1 < _tiles.GetLength(1) && (_tiles[row, col + 1].BackColor == 'R' || _tiles[row, col + 1].BackColor == 'B'))
            {
                _tiles[row, col + 1].BackColor = 'W';
            }

            TilesUpdated?.Invoke(this, _tiles);
        }
        public void DehighlightForStateChange((int, int) TileCoord, int State)
        {
            (int row, int col) = (TileCoord.Item1, TileCoord.Item2);
            if (row + 1 < _tiles.GetLength(0) && State == 1 && ButtonCheckColor(_tiles[row + 1, col]))
            {
                _tiles[row + 1, col].BackColor = 'W';
            }
            if (col + 1 < _tiles.GetLength(1) && State == 0 && ButtonCheckColor(_tiles[row, col + 1]))
            {
                _tiles[row, col + 1].BackColor = 'W';
            }
            TilesUpdated?.Invoke(this, _tiles);
        }
        public bool ButtonCheckColor(Tile b)
        {
            if (b.BackColor != 'I' && b.BackColor != 'C' && b.BackColor != 'P' && b.BackColor != 'L')
            {
                return true;
            }
            return false;
        }
        public void SetTilesForTest(Tile[,] tiles)
        {
            _tiles = tiles;
        }
        #region FloodFill
        
        public bool FloodFill(Tile begin, char targetColor)
        {
            if (_visited.Contains(((int, int))begin.Tag!))
            {
                return true;
            }

            (int row, int col) = ((int, int))begin.Tag!;
            _visited.Add(((int, int))begin.Tag!);

            
            if ((row == 0 || col == 0 || row == _tiles.GetLength(1) - 1) || col == _tiles.GetLength(0) - 1 &&
                _tiles[row, col].BackColor != targetColor)
            {
                return false;
            }

            int[] directions1 = { 0, 1, -1, 0 };
            int[] directions2 = { 1, 0, 0, -1 };

            for (int i = 0; i < 4; ++i)
            {
                int newRow = row + directions1[i];
                int newCol = col + directions2[i];

                if (BoundaryCheck(newRow, newCol))
                {
                    if (_tiles[newRow, newCol].BackColor == targetColor)
                    {
                        _surrounding.Add(_tiles[newRow, newCol]);
                    }
                    else if (!_visited.Contains((newRow, newCol)))
                    {
                        if (!FloodFill(_tiles[newRow, newCol], targetColor))
                        {
                            return false;
                        }
                    }
                }
            }
            return true;
        }
        bool BoundaryCheck(int row, int col)
        {
            return row >= 0 && col >= 0 && col < _tiles.GetLength(0) && row < _tiles.GetLength(1);
        }
        #endregion
    }
}
