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
        private string _status = "Await";
        private string _name = "Hello, World!!";

        public RelayCommand SaveCommand { get; }
        public AsyncRelayCommand LoadCommand { get; }
        public string Status
        {
            get => _status;
            set => SetProperty(ref _status, value);
        }
        public string Name
        {
            get => _name;
            set => SetProperty(ref _name, value);
        }
        public MainViewModel() 
        {
            SaveCommand = new RelayCommand(Save, CanSave);
            LoadCommand = new AsyncRelayCommand(LoadAsync, CanLoad);
        }

        private void Save()
        {
            MessageBox.Show($"저장: {Name}");
        }

        private bool CanSave()
        {
            return !string.IsNullOrWhiteSpace(Name);
        }
        private async Task LoadAsync()
        {
            Status = "로딩 중...";
            await Task.Delay(1500); // 예: DB/HTTP 호출 대체
            Status = "완료";
        }
        private bool CanLoad()
        {
            return !string.IsNullOrWhiteSpace(Name);
        }
    }
}
