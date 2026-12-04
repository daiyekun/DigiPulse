using System;
using System.Collections.Generic;
using System.Text;

namespace Woo.DigiPulse.Models
{
    /// <summary>
    /// 菜单模型
    /// </summary>
    public class MenuModel
    {
        public bool IsSelected { get; set; }
        public string MenuText { get; set; }
        public string TargetView { get; set; }
        public string MenuIcon { get; set; }
        public int UnKey { get; set; }
    }
}
