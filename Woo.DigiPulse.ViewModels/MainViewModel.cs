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
    }
}
