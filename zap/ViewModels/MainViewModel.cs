using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using zap.Helpers;

namespace zap.ViewModels
{
    public class MainViewModel : BaseViewModel
    {
        public RelayCommand TestCommand { get; }

        public MainViewModel()
        {
            TestCommand = new RelayCommand(OnTest);
        }

        private void OnTest()
        {
            MessageBox.Show("MVVM is working!");
        } 
    }
}
