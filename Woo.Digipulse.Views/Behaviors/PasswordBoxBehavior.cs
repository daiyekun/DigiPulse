using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;

namespace Woo.DigiPulse.Views.Behaviors
{
    /// <summary>
    /// PasswordBox 密码双向绑定行为。
    /// PasswordBox.Password 是普通 CLR 属性（不是依赖属性），无法直接参与绑定，
    /// 该行为借助一个附加依赖属性作为中转，配合 PasswordChanged 事件实现同步。
    ///
    /// 注意：密码只做「界面 -&gt; 数据源」的单向同步。
    /// WPF 的 PasswordBox 一旦被程序化写 Password 属性（如 Password = "" / Clear()），
    /// 内部遮蔽会失效，密码会以明文显示，因此这里不回写 PasswordBox.Password。
    ///
    /// 用法：behaviors:PasswordBoxBehavior.BindPassword="User.Password"
    /// </summary>
    public static class PasswordBoxBehavior
    {
        /// <summary>
        /// 中转用的密码值（真正的依赖属性，可参与绑定）
        /// </summary>
        public static readonly DependencyProperty PasswordProperty =
            DependencyProperty.RegisterAttached(
                "Password",
                typeof(string),
                typeof(PasswordBoxBehavior),
                new PropertyMetadata(string.Empty));

        /// <summary>
        /// 需要绑定的属性路径
        /// </summary>
        public static readonly DependencyProperty BindPasswordProperty =
            DependencyProperty.RegisterAttached(
                "BindPassword",
                typeof(string),
                typeof(PasswordBoxBehavior),
                new PropertyMetadata(string.Empty, OnBindPasswordChanged));

        /// <summary>
        /// 是否有输入内容。
        /// PasswordBox.Password 不是依赖属性，无法直接绑定，
        /// 这里用一个附加属性把「有无密码」暴露出来，供占位文字等界面元素绑定。
        /// （由行为内部维护，外部只需读取）
        /// </summary>
        public static readonly DependencyProperty HasPasswordProperty =
            DependencyProperty.RegisterAttached(
                "HasPassword",
                typeof(bool),
                typeof(PasswordBoxBehavior),
                new PropertyMetadata(false));

        public static bool GetHasPassword(DependencyObject obj) => (bool)obj.GetValue(HasPasswordProperty);

        private static void SetHasPassword(DependencyObject obj, bool value) => obj.SetValue(HasPasswordProperty, value);

        public static string GetPassword(DependencyObject obj) => (string)obj.GetValue(PasswordProperty);

        public static void SetPassword(DependencyObject obj, string value) => obj.SetValue(PasswordProperty, value);

        public static string GetBindPassword(DependencyObject obj) => (string)obj.GetValue(BindPasswordProperty);

        public static void SetBindPassword(DependencyObject obj, string value) => obj.SetValue(BindPasswordProperty, value);

        /// <summary>
        /// 建立与数据源的绑定
        /// </summary>
        private static void OnBindPasswordChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is not PasswordBox passwordBox) return;

            // 解除旧绑定与旧事件
            BindingOperations.ClearBinding(passwordBox, PasswordProperty);
            passwordBox.PasswordChanged -= PasswordBox_PasswordChanged;

            if (e.NewValue is string path && !string.IsNullOrWhiteSpace(path))
            {
                var binding = new Binding(path)
                {
                    Mode = BindingMode.TwoWay,
                    UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged
                };
                BindingOperations.SetBinding(passwordBox, PasswordProperty, binding);

                // 界面 -> 数据源
                passwordBox.PasswordChanged += PasswordBox_PasswordChanged;

                // 同步一次初始状态
                SetHasPassword(passwordBox, !string.IsNullOrEmpty(passwordBox.Password));
            }
        }

        private static void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (sender is not PasswordBox passwordBox) return;

            // SetCurrentValue 不会破坏已有绑定
            passwordBox.SetCurrentValue(PasswordProperty, passwordBox.Password);

            // 通知界面：是否已有输入（用于控制占位文字显隐）
            SetHasPassword(passwordBox, !string.IsNullOrEmpty(passwordBox.Password));
        }
    }
}
