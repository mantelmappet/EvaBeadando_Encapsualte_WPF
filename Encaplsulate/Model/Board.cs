using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Encaplsulate.Model
{
    public class Board
    {
        public Tile[,] MakeBoard(int rows, int cols)
        {
            Tile[,] buttons = new Tile[rows, cols];
            for (int row = 0; row < rows; ++row)
            {
                for (int col = 0; col < cols; ++col)
                {
                    Tile b = new Tile();
                    b.BackColor = 'W';
                    b.NotButtonSize = new Size(800/rows, 600/cols);
                    b.Location = new Point(col* 800 / rows, row*600/cols+150);
                    buttons[row, col] = b;
                    b.Tag = (row, col);
                }
            }
            return buttons;
        }
    }
}
