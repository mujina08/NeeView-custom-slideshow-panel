using CommunityToolkit.Mvvm.ComponentModel;
using NeeView.Properties;
using System;
using System.Windows;
using System.Windows.Media;

namespace NeeView
{
    /// <summary>
    /// SlideShow : Panel
    /// </summary>
    public class SlideShowPanel : ObservableObject, IPanel
    {
        private readonly Lazy<SlideShowControl> _view;


        public SlideShowPanel()
        {
            _view = new(() => new SlideShowControl()
            {
                Margin = new Thickness(4, 2, 4, 2),
            });

            Icon = App.Current.MainWindow.Resources["pic_slideshow_24px"] as ImageSource
                ?? throw new InvalidOperationException("Cannot found resource `pic_slideshow_24px`");
        }

#pragma warning disable CS0067
        public event EventHandler? IsVisibleLockChanged;
#pragma warning restore CS0067


        public string TypeCode => nameof(SlideShowPanel);

        public ImageSource Icon { get; private set; }

        public string IconTips => TextResources.GetString("Word.SlideShow");

        public Lazy<FrameworkElement> View => new(() => _view.Value);

        public bool IsVisibleLock => false;

        public PanelPlace DefaultPlace => PanelPlace.Right;


        public void Refresh()
        {
            // nop.
        }

        public void Focus()
        {
            _view.Value.FocusAtOnce();
        }
    }
}
