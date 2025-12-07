using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Encaplsulate.Persistance
{
    public class FileLoadIn
    {
        int rows;
        int cols;
        string[] lines;
        private bool helper = true;
        public bool Helper { get { return helper; } set { helper = value; } }
        public FileLoadIn(string name)
        {
            try
            {
                lines = File.ReadAllLines(name);
                rows = lines.Length - 1;
                cols = lines[0].Length;
            }
            catch (FileNotFoundException)
            {
                lines = new string[2];
                lines![0] = "";
                helper = false;
            }
        }
        public char[,] buttonsReadIn()
        {
            char[,] returnButtons = new char[rows, cols];
            for (int i = 0; i < rows; i++)
            {
                string line = lines[i];
                for (int j = 0; j < cols; j++)
                {
                    char b = line[j];
                    returnButtons[i, j] = b;
                }
            }

            return returnButtons;
        }
        public (int, int) size()
        {
            return (rows, cols);
        }
        public char HoveringColorStateGet()
        {
            if (lines[rows][0] == 'I')
            {
                return 'R';
            }
            return 'B';
        }
        public char ColorStateGet()
        {
            return lines[rows][0];
        }
    }
}
