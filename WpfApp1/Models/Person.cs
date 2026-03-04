using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WpfApp1.ViewModels;

namespace WpfApp1.Models
{
    public class Person : ViewModelBase, IDataErrorInfo
    {
        public Person() { }
        private string _name = string.Empty;
        public string Name
        {
            get => _name;
            set => SetProperty(ref _name, value);
        }
        private int _age;
        public int Age 
        {
            get => _age;
            set => SetProperty(ref _age, value);
        }

        public string Error => string.Empty;

        public string this[string columnName]
        {
            get
           {
                return columnName switch
                {
                    nameof(Name) => string.IsNullOrWhiteSpace(Name) ? "입력하세요." : string.Empty,
                    nameof(Age) => (Age < 0 || Age > 120) ? "나이 범위 0 ~ 120" : string.Empty, 
                    _ => string.Empty
                };
            }
        }
    }
}
