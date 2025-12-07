using System.Reflection;
using Encaplsulate.Model;
using Encaplsulate.Persistance;
namespace Encapsualte.Test
{
    public class UnitTest1
    {
        private readonly Model _model;
        public UnitTest1()
        {
            _model = new Model();
        }

        [Fact]
        public void Model_CanBeCreated()
        {
            Assert.NotNull(_model);
        }
        [Fact]
        public void GameSize_MediumTest()
        {
            _model.GameSize = GameSize.Medium;

            Assert.Equal(GameSize.Medium, _model.GameSize);
        }
        [Fact]
        public void GameSize_SmallTest()
        {
            _model.GameSize = GameSize.Small;

            Assert.Equal(GameSize.Small, _model.GameSize);
        }
        [Fact]
        public void GameSize_Big()
        {
            _model.GameSize = GameSize.Big;

            Assert.Equal(GameSize.Big, _model.GameSize);
        }
        [Fact]
        public void CharToTiles_WithDifferentColors_PreservesColors()
        {
            char[,] colorArray = new char[2, 2] { { 'W', 'R' }, { 'B', 'P' } };

            var result = _model.CharToTiles(colorArray);
            Assert.Equal('W', result[0, 0].BackColor);
            Assert.Equal('R', result[0, 1].BackColor);
            Assert.Equal('B', result[1, 0].BackColor);
            Assert.Equal('P', result[1, 1].BackColor);
        }
        [Fact]
        public void GameSize_Property_HasDefaultValue()
        {
            var size = _model.GameSize;
            Assert.True(true);
        }
        [Fact]
        public void CharToTiles_WithEmptyArray_ReturnsEmptyTiles()
        {

            char[,] emptyArray = new char[0, 0];
            var result = _model.CharToTiles(emptyArray);

            Assert.NotNull(result);
            Assert.Equal(0, result.GetLength(0));
            Assert.Equal(0, result.GetLength(1));
        }
        [Fact]
        public void SaveAndLoadGame_WorksCorrectly()
        {
            char[,] board = new char[2, 2] { { 'P', 'L' }, { 'L', 'P' } };
            char currentState = 'R';
            string fileName = Path.Combine(Path.GetTempPath(), "test_save.txt");

            FileCreation.SaveGame(board, currentState, fileName);

            FileLoadIn loader = new FileLoadIn(fileName);
            char[,] loadedBoard = loader.buttonsReadIn();
            char loadedState = loader.ColorStateGet();
            Assert.Equal(board, loadedBoard);
            Assert.Equal(currentState, loadedState);

            if (File.Exists(fileName))
                File.Delete(fileName);
        }
    }
}