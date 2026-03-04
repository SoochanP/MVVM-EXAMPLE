using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace WpfApp1.Command
{
    // <summary>
    //Load 버튼 클릭
    //   ↓
    //Execute()
    //   ↓
    //CanExecute()
    //   ↓
    //true 확인
    //   ↓
    //_isExecuting = true
    //   ↓
    //버튼 Disable
    //   ↓
    //LoadAsync 실행
    //   ↓
    //await Task
    //   ↓
    //작업 완료
    //   ↓
    //_isExecuting = false
    //   ↓
    //버튼 Enable
    // </summary>
    public class AsyncRelayCommand : ICommand
    {
        private readonly Func<Task> _executeAsync;
        private readonly Func<bool>? _canExecute;
        private bool _isExecuting; // 중복 실행 방지

        public AsyncRelayCommand(Func<Task> executeAsync, Func<bool>? canExecute = null)
        {
            _executeAsync = executeAsync;
            _canExecute = canExecute;
        }

        public event EventHandler? CanExecuteChanged; // WPF 구독 중...

        public bool CanExecute(object? parameter) => !_isExecuting && (_canExecute?.Invoke() ?? true);

        public async void Execute(object? parameter)
        {
            if (!CanExecute(parameter)) return;

            try
            {
                _isExecuting = true;
                RaiseCanExecuteChanged();
                await _executeAsync().ConfigureAwait(true); // UI 컨텍스트 유지
            }
            finally
            {
                _isExecuting = false;
                RaiseCanExecuteChanged();
            }
        }
        // CanExcute 다시 실행
        public void RaiseCanExecuteChanged() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
    }
}
