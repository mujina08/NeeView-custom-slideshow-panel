using NeeView.Windows.Controls;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace NeeView
{
    public partial class SlideShowControl : UserControl
    {
        private readonly SlideShowControlViewModel _vm;
        private readonly MouseWheelDelta _mouseWheelDelta = new();
        private bool _isFocusRequest;


        public SlideShowControl()
        {
            InitializeComponent();

            _vm = new SlideShowControlViewModel();
            this.DataContext = _vm;

            this.IsVisibleChanged += SlideShowControl_IsVisibleChanged;
        }


        private void SlideShowControl_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if (_isFocusRequest && this.IsVisible)
            {
                this.Focus();
                _isFocusRequest = false;
            }
        }

        // 単キーのショートカット無効
        private void Control_KeyDown_IgnoreSingleKeyGesture(object? sender, KeyEventArgs e)
        {
            KeyExGesture.AddFilter(KeyExGestureFilter.All);
        }

        private void SlideShowInterval_ValueDelta(object? sender, ValueDeltaEventArgs e)
        {
            _vm.AddSlideShowIntervalTicks(e.Delta);
        }

        private void SlideShowControl_PreviewMouseWheel(object sender, MouseWheelEventArgs e)
        {
            var delta = _mouseWheelDelta.NotchCount(e);
            if (delta != 0)
            {
                _vm.AddSlideShowIntervalTicks(delta);
            }

            // スライドショー表示上では、親パネルやメイン画面へホイール操作を渡さない。
            e.Handled = true;
        }


        public void FocusAtOnce()
        {
            var focused = this.Focus();
            if (!focused)
            {
                _isFocusRequest = true;
            }
        }
    }
}
