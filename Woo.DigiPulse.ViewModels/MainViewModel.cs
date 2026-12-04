using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Text;
using Woo.DigiPulse.Models;

namespace Woo.DigiPulse.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        [ObservableProperty]
        public UserModel _globalUserInfo = new();

        public List<MenuModel> Menus { get; set; }

       public MainViewModel()
        {
            Menus =
            [
                new MenuModel
                {
                    IsSelected=true,
                    MenuText="监控",
                    MenuIcon="\ue639",
                    TargetView = "MonitorPage"

                },
                new MenuModel
                {
                    IsSelected = true,
                    MenuText = "监控",
                    MenuIcon = "\ue639",
                    TargetView = "MonitorPage"

                },
                new MenuModel
                {
                    IsSelected = true,
                    MenuText = "趋势",
                    MenuIcon = "\ue639",
                    TargetView = "TrendPage"

                },
                new MenuModel
                {
                    IsSelected = true,
                    MenuText = "报表",
                    MenuIcon = "\ue639",
                    TargetView = "ReportPage"

                },
                new MenuModel
                {
                    IsSelected = true,
                    MenuText = "配置",
                    MenuIcon = "\ue639",
                    TargetView = "SettingsPage"

                },
            ];
        }

    }
}
