using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;

using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Data;
using WpfApp1.Command;
using WpfApp1.Models;

namespace WpfApp1.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        private string _status = "대기";
        private string _name = "Hello, World!!";
        public ObservableCollection<string> Items { get; } = new();
        public ObservableCollection<Person> People { get; } = new();
        public ICollectionView PeopleView { get; }
        public RelayCommand AddCommand { get; }
        public RelayCommand AddPersonCommand { get; }
        public RelayCommand DeletePersonCommand { get; }
        public RelayCommand<Person> DeletePersonCommand2 { get; }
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
        private Person? _selectedPerson;
        public Person? SelectedPerson
        {
            get => _selectedPerson;
            set
            {
                // 중복 제거
                if (SetProperty(ref _selectedPerson, value))
                {
                    DeletePersonCommand.RaiseCanExecuteChanged();
                }
            }
        }
        private string _filterText = "";
        public string FilterText
        {
            get => _filterText;
            set
            {
                if (SetProperty(ref _filterText, value))
                    PeopleView.Refresh();
            }
        }
        public MainViewModel() 
        {
            SaveCommand = new RelayCommand(Save, CanSave);
            LoadCommand = new AsyncRelayCommand(LoadAsync, CanLoad);
            AddCommand = new RelayCommand(Add);

            AddPersonCommand = new RelayCommand(AddPerson);
            DeletePersonCommand = new RelayCommand(DeletePerson, CanDeletePerson);
            DeletePersonCommand2 = new RelayCommand<Person>(DeletePerson);

            People.Add(new Person { Name = "Kim", Age = 25 });
            People.Add(new Person { Name = "Lee", Age = 31 });

            PeopleView = CollectionViewSource.GetDefaultView(People);
            PeopleView.Filter = FilterPerson;

            // 기본 정렬: Name 오름차순
            PeopleView.SortDescriptions.Add(new SortDescription(nameof(Person.Name), ListSortDirection.Ascending));

        }
        private bool FilterPerson(object obj)
        {
            if (obj is not Person p) return false;
            if (string.IsNullOrWhiteSpace(FilterText)) return true;

            return p.Name?.IndexOf(FilterText, StringComparison.OrdinalIgnoreCase) >= 0;
        }
        private void DeletePerson(Person? p)
        {
            if (p is null) return;

            if (SelectedPerson == p)
                SelectedPerson = null;

            People.Remove(p);
        }

        private void DeletePerson()
        {
            People.Remove(SelectedPerson);
            SelectedPerson = null;
        }
        private bool CanDeletePerson() => SelectedPerson is not null;        

        private void AddPerson()
        {
            var p = new Person { Name = $"User_{People.Count + 1}", Age = 20 + People.Count };
            People.Add(p);
            SelectedPerson = p;
        }

        private void Add()
        {
            Items.Add("ITEM_" + Items.Count);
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
            await Task.Delay(1500);
            Status = "완료";
        }
        private bool CanLoad()
        {
            return !string.IsNullOrWhiteSpace(Name);
        }
    }
}
