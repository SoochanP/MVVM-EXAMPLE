using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;

using System.Text;
using System.Threading.Tasks;
using System.Windows;
using WpfApp1.Command;

namespace WpfApp1.ViewModels
{
    public class MainViewModel : ViewModelBase
    {        
        private string _name = "Hello, World!!";

        public RelayCommand SaveCommand { get; }
        public string Name
        {
            get => _name;
            set => SetProperty(ref _name, value);
        }
        public MainViewModel() 
        {
            SaveCommand = new RelayCommand(execute: Save, canExecute: CanSave);
        }

        private void Save()
        {
            MessageBox.Show($"저장: {Name}");
        }

        private bool CanSave()
        {
            return !string.IsNullOrWhiteSpace(Name);
        }
    }
}
