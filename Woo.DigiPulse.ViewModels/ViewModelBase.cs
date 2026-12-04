using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using System.Windows;

namespace Woo.DigiPulse.ViewModels
{
    public class ViewModelBase: ObservableObject
    {
        public static bool IsDesignMode => DesignerProperties.GetIsInDesignMode(new DependencyObject());
    }
}
