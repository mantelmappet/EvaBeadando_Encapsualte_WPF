using System.Windows.Input;
using System.Windows.Media;
using ELTE.Sudoku.ViewModel;

namespace EncapsulateWPFREAL.ViewModel
{
    public class EncapsulateField : ViewModelBase
    {
        public (int, int) Tag { get; set; }

        private char _backColor;
        public char BackColor
        {
            get { return _backColor; }
            set
            {
                if (_backColor != value)
                {
                    _backColor = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(BackgroundColorHex));
                }
            }
        }
        public Brush BackgroundColorHex
        {
            get
            {
                return _backColor switch
                {
                    'W' => Brushes.White,

                    'R' => Brushes.Red,
                    'B' => Brushes.Blue,

                    'I' => Brushes.IndianRed,
                    'C' => Brushes.CornflowerBlue,

                    'P' => Brushes.DarkRed,
                    'L' => Brushes.DarkBlue,

                    _ => Brushes.Transparent
                };
            }
        }

        public ICommand? StepCommand { get; set; }
        public ICommand? MouseEnterCommand { get; set; }
        public ICommand? MouseLeaveCommand { get; set; }
    }
}