using CommunityToolkit.Mvvm.ComponentModel;
using NeeLaboratory.ComponentModel;
using System;

namespace NeeView
{
    public partial class SlideShowControlViewModel : ObservableObject
    {
        public const double MinimumInterval = 0.1;
        public const double MaximumInterval = 30.0;
        public const double IntervalTick = 0.1;


        public SlideShowControlViewModel()
        {
            Config.Current.SlideShow.SubscribePropertyChanged(nameof(SlideShowConfig.SlideShowInterval), (s, e) =>
            {
                OnPropertyChanged(nameof(SlideShowInterval));
            });
        }


        public SlideShow SlideShow => SlideShow.Current;

        public SlideShowConfig SlideShowConfig => Config.Current.SlideShow;

        public double SlideShowInterval
        {
            get => Config.Current.SlideShow.SlideShowInterval;
            set => Config.Current.SlideShow.SlideShowInterval = Math.Clamp(value, MinimumInterval, MaximumInterval);
        }


        public void AddSlideShowIntervalTicks(int delta)
        {
            var value = SlideShowInterval + delta * IntervalTick;
            value = Math.Round(value / IntervalTick, MidpointRounding.AwayFromZero) * IntervalTick;
            SlideShowInterval = value;
        }
    }
}
