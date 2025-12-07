using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Encaplsulate.Persistance
{
    public class FileCreation
    {
        public static void SaveGame(char[,] myButtons, char currentGameState, string FileName)
        {
            using (FileStream fs = File.Create(FileName))
            {
                for (int i = 0; i < myButtons.GetLength(0); ++i)
                {
                    for (int j = 0; j < myButtons.GetLength(1); ++j)
                    {
                        fs.Write(new UTF8Encoding(true).GetBytes(myButtons[i, j].ToString()));
                    }
                    fs.Write(new UTF8Encoding(true).GetBytes("\n"));
                }
                fs.Write(new UTF8Encoding(true).GetBytes(currentGameState.ToString()));
            }
        }
    }
}
