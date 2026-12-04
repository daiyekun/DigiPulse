using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq.Expressions;
using System.Reflection;
using System.Text;
using Woo.DigiPulse.Models;

namespace Woo.DigiPulse.ViewModels
{
    public partial class MainViewModel : ViewModelBase
    {
        [ObservableProperty]
        public UserModel _globalUserInfo = new();

        private object _viewContent;
        public object ViewContent
        {
            get => _viewContent;
            set => SetProperty(ref _viewContent, value);
        }

        public List<MenuModel> Menus { get; set; }

        public RelayCommand<object> SwitchPageCommand { get; set; }

        public MainViewModel()
        {
            if (!IsDesignMode) { 
                Menus =
            [
                new MenuModel
                {
                    UnKey=0,
                    IsSelected=true,
                    MenuText="监控",
                    MenuIcon="\ue64e",
                    TargetView = "MonitorPage"

                },
                new MenuModel
                {
                    UnKey=1,
                    IsSelected = false,
                    MenuText = "趋势",
                    MenuIcon = "\ue60c",
                    TargetView = "TrendPage"

                },
                 new MenuModel
                {
                     UnKey=2,
                    IsSelected = false,
                    MenuText = "报警",
                    MenuIcon = "\ue655",
                    TargetView = "AlarmPage"

                },
                new MenuModel
                {
                    UnKey=3,
                    IsSelected = false,
                    MenuText = "报表",
                    MenuIcon = "\ue663",
                    TargetView = "ReportPage"

                },
                new MenuModel
                {
                    UnKey=4,
                    IsSelected = false,
                    MenuText = "配置",
                    MenuIcon = "\ue612",
                    TargetView = "SettingsPage"

                },
            ];

            SwitchPage(Menus[0]);//默认显示第1个页面
            SwitchPageCommand = new RelayCommand<object>(SwitchPage);
          }

        }

        private void SwitchPage(object obj)
        {
            var model = obj as MenuModel;
            if (model != null)
            {
              var type=Assembly.Load("Woo.DigiPulse.Views").GetType($"Woo.DigiPulse.Views.Pages.{model.TargetView}")!;
              ViewContent = Activator.CreateInstance(type)!;
            }
        }

    }
}
