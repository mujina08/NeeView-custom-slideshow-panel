using NeeView.Native;
using NeeView.Properties;
using NeeView.Runtime.LayoutPanel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace NeeView
{
    // NOTE: Panels生成でインスタンスを参照しているため例外処理をCustomLayoutPanelManagerから分離させている
    // PanelsSource -> SidePaneFactory > FolderPanel -> FolderListView -> FolderTreeView -> SidePanelFrame:42
    public class CustomLayoutPanelMessenger
    {
        public static event EventHandler? CollectionChanged;

        public static void RaiseCollectionChanged(object? sender, EventArgs e)
        {
            CollectionChanged?.Invoke(sender, e);
        }
    }

    public class CustomLayoutPanelManager : LayoutPanelManager
    {
        private static CustomLayoutPanelManager? _current;
        public static CustomLayoutPanelManager Current => _current ?? throw new InvalidOperationException();


        private const string LeftDockLabel = "Left";
        private const string RightDockLabel = "Right";

        private static readonly LayoutPanelDocksMemento _defaultDocs = new()
        {
            [LeftDockLabel] = new()
            {
                PanelLayout = [
                    new LayoutDockPanelLayout(Orientation.Vertical, [nameof(FolderPanel)]),
                    new LayoutDockPanelLayout(Orientation.Vertical, [nameof(PageListPanel)]),
                    new LayoutDockPanelLayout(Orientation.Vertical, [nameof(HistoryPanel)]),
                ]
            },
            [RightDockLabel] = new()
            {
                PanelLayout = [
                    new LayoutDockPanelLayout(Orientation.Vertical, [nameof(FileInformationPanel)]),
                    new LayoutDockPanelLayout(Orientation.Vertical, [nameof(NavigatePanel)]),
                    new LayoutDockPanelLayout(Orientation.Vertical, [nameof(ImageEffectPanel)]),
                    new LayoutDockPanelLayout(Orientation.Vertical, [nameof(SlideShowPanel), nameof(BookmarkPanel)]),
                    new LayoutDockPanelLayout(Orientation.Vertical, [nameof(PlaylistPanel)]),
                ]
            }
        };


        public static void Initialize()
        {
            if (_current is not null) return;
            _current = new CustomLayoutPanelManager();

            // TODO: Panels生成でインスタンスを参照しているため処理をコンストラクタから分離させているがよろしくない
            // PanelsSource -> SidePaneFactory > FolderPanel -> FolderListView -> FolderTreeView -> SidePanelFrame:42
            //_current.InitializePanels();
        }

        // NTOE: 初期化前に復元を呼ばれる可能性があるため static メソッドを用意している
        public static void RestoreMaybe()
        {
            if (_current is null) return;
            _current.Restore();
        }

        // TODO: この変数は不要だと思う
        private readonly bool _initialized;

        private bool _isStoreEnabled = true;
        private readonly SidePanelProfile _sidePanelProfile;


        public CustomLayoutPanelManager()
        {
            _initialized = true;

            // NOTE: To be on the safe side, initialize the floating point processor.
            NVInterop.NVFpReset();

            _sidePanelProfile = new SidePanelProfile();
            _sidePanelProfile.Initialize();

            Resources["Floating"] = TextResources.GetString("LayoutPanel.Menu.Floating");
            Resources["Docking"] = TextResources.GetString("LayoutPanel.Menu.Docking");
            Resources["Close"] = TextResources.GetString("LayoutPanel.Menu.Close");

            WindowBuilder = new LayoutPanelWindowBuilder();

            var panelKeys = _defaultDocs.SelectMany(e => e.Value.PanelLayout).SelectMany(e => e.Panels).ToArray();

            PanelsSource = SidePanelFactory.CreatePanels(panelKeys).ToDictionary(e => e.TypeCode, e => e);
            Panels = LayoutPanelFactory.CreatePanels(PanelsSource.Values).ToDictionary(e => e.Key, e => e);

            // スライドショーパネルは操作部品だけなので、初期高さは小さくする。
            // 保存済みレイアウトがある場合は Restore 側の値で上書きされる。
            Panels[nameof(SlideShowPanel)].GridLength = new GridLength(150.0);

            LeftDock = new LayoutDockPanelContent(this);
            LeftDock.Restore(_defaultDocs[LeftDockLabel]);

            RightDock = new LayoutDockPanelContent(this);
            RightDock.Restore(_defaultDocs[RightDockLabel]);

            Docks = new Dictionary<string, LayoutDockPanelContent>()
            {
                [LeftDockLabel] = LeftDock,
                [RightDockLabel] = RightDock,
            };

            Windows.Owner = App.Current.MainWindow;

            LeftDock.CollectionChanged += (s, e) => RaiseCollectionChanged(s, e);
            RightDock.CollectionChanged += (s, e) => RaiseCollectionChanged(s, e);
            Windows.CollectionChanged += (s, e) => RaiseCollectionChanged(s, e);
        }


        public Dictionary<string, IPanel> PanelsSource { get; private set; }
        public LayoutDockPanelContent LeftDock { get; private set; }
        public LayoutDockPanelContent RightDock { get; private set; }


        protected override LayoutPanelDocksMemento? GetDefaultDocks()
        {
            return _defaultDocs;
        }

        private void RaiseCollectionChanged(object? sender, EventArgs e)
        {
            CustomLayoutPanelMessenger.RaiseCollectionChanged(sender, e);
        }

        public IPanel GetPanel(string key)
        {
            return PanelsSource[key];
        }

        public void SelectPanel(string key, bool isSelected, bool isFocus)
        {
            if (!_initialized) throw new InvalidOperationException();

            if (isSelected)
            {
                Open(key, isFocus);
            }
            else
            {
                Close(key);
            }
        }

        public void Open(string key, bool isFocus)
        {
            Open(Panels[key]);
            if (isFocus)
            {
                Focus(key);
            }
        }

        public void OpenDock(string key, bool isFocus)
        {
            OpenDock(Panels[key]);
            if (isFocus)
            {
                Focus(key);
            }
        }

        public void OpenWindow(string key, bool isFocus)
        {
            OpenWindow(Panels[key]);
            if (isFocus)
            {
                Focus(key);
            }
        }

        public void Close(string key)
        {
            Close(Panels[key]);
        }

        public void Focus(string key)
        {
            PanelsSource[key].Focus();
            SidePanelFrame.Current.VisibleAtOnce(key);
        }

        public bool IsPanelSelected(string key)
        {
            if (!_initialized) throw new InvalidOperationException();

            return IsPanelSelected(this.Panels[key]);
        }

        public bool IsPanelVisible(string key)
        {
            if (!_initialized) throw new InvalidOperationException();

            return IsPanelVisible(this.Panels[key]);
        }

        public bool IsPanelFloating(string key)
        {
            if (!_initialized) throw new InvalidOperationException();

            return IsPanelFloating(this.Panels[key]);
        }

        public void SetIsStoreEnabled(bool allow)
        {
            if (!_initialized) throw new InvalidOperationException();

            _isStoreEnabled = allow;
        }

        public void Store()
        {
            if (_initialized && _isStoreEnabled)
            {
                var trim = AppSettings.Current.TrimSaveData;

                ValidateGridLength();
                Config.Current.Panels.Layout = CreateMemento(trim);

                if (trim)
                {
                    if (Config.Current.Panels.Layout.Equals(new LayoutPanelManagerMemento()))
                    {
                        Config.Current.Panels.Layout = null;
                    }
                }
            }
        }

        /// <summary>
        /// 連結していないパネルの GridLength を初期化する
        /// </summary>
        private void ValidateGridLength()
        {
            foreach (var panels in Docks.Values.SelectMany(e => e.Items))
            {
                if (panels.Count == 1)
                {
                    panels[0].GridLength = new GridLength(1, GridUnitType.Star);
                }
            }
        }

        public void Restore()
        {
            if (_initialized)
            {
                Restore(PrepareRestoreMemento(Config.Current.Panels.Layout));
            }
        }

        private static LayoutPanelManagerMemento? PrepareRestoreMemento(LayoutPanelManagerMemento? memento)
        {
            if (memento?.Docks is null)
            {
                return memento;
            }

            foreach (var dock in memento.Docks.Values)
            {
                NormalizePanelLayout(dock);
            }

            var panelKeys = memento.Docks.Values
                .SelectMany(e => e.PanelLayout)
                .SelectMany(e => e.Panels)
                .Concat(memento.Windows?.Panels ?? [])
                .ToList();

            // 既に配置済みなら、ユーザーが決めた配置をそのまま尊重する。
            if (panelKeys.Contains(nameof(SlideShowPanel)))
            {
                return memento;
            }

            if (!memento.Docks.TryGetValue(RightDockLabel, out var rightDock))
            {
                return memento;
            }

            var bookmarkLayout = rightDock.PanelLayout
                .FirstOrDefault(e => e.Panels.Contains(nameof(BookmarkPanel)));
            if (bookmarkLayout is null)
            {
                return memento;
            }

            // 旧バージョンのレイアウトにはスライドショーパネルがないため、
            // 初回だけブックマークの直上へ差し込む。
            var bookmarkIndex = bookmarkLayout.Panels.IndexOf(nameof(BookmarkPanel));
            bookmarkLayout.Panels.Insert(bookmarkIndex, nameof(SlideShowPanel));

            if (bookmarkLayout.Panels.Count == 2)
            {
                bookmarkLayout.Orientation = Orientation.Vertical;
            }

            return memento;
        }

        private static void NormalizePanelLayout(LayoutDockPanelContentMemento memento)
        {
#pragma warning disable CS0612 // 型またはメンバーが旧型式です
            if (memento.PanelLayoutV1 is not null && !memento.PanelLayout.Any())
            {
                memento.PanelLayout = memento.PanelLayoutV1
                    .Select(e => new LayoutDockPanelLayout(e.Orientation, e.Panels))
                    .ToList();
                memento.PanelLayoutV1 = null;
            }

            if (memento.PanenLayoutV0 is not null && !memento.PanelLayout.Any())
            {
                memento.PanelLayout = memento.PanenLayoutV0
                    .Select(e => new LayoutDockPanelLayout(Orientation.Vertical, e))
                    .ToList();
                memento.PanenLayoutV0 = null;
            }
#pragma warning restore CS0612 // 型またはメンバーが旧型式です
        }

        /// <summary>
        /// LayoutPanelWindow作成
        /// </summary>
        class LayoutPanelWindowBuilder : ILayoutPanelWindowBuilder
        {
            public LayoutPanelWindow CreateWindow(LayoutPanelWindowManager manager, LayoutPanel layoutPanel)
            {
                return new CustomLayoutPanelWindow(manager, layoutPanel);
            }
        }
    }
}
