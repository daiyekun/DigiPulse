using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;

namespace Woo.DigiPulse.Views.Behaviors
{
    /// <summary>
    /// PasswordBox 密码双向绑定行为。
    /// PasswordBox.Password 是普通 CLR 属性（不是依赖属性），无法直接参与绑定，
    /// 该行为借助一个附加依赖属性作为中转，配合 PasswordChanged 事件实现双向同步。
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
                new PropertyMetadata(string.Empty, OnPasswordChanged));

        /// <summary>
        /// 需要绑定的属性路径
        /// </summary>
        public static readonly DependencyProperty BindPasswordProperty =
            DependencyProperty.RegisterAttached(
                "BindPassword",
                typeof(string),
                typeof(PasswordBoxBehavior),
                new PropertyMetadata(string.Empty, OnBindPasswordChanged));

        public static string GetPassword(DependencyObject obj) => (string)obj.GetValue(PasswordProperty);

        public static void SetPassword(DependencyObject obj, string value) => obj.SetValue(PasswordProperty, value);

        public static string GetBindPassword(DependencyObject obj) => (string)obj.GetValue(BindPasswordProperty);

        public static void SetBindPassword(DependencyObject obj, string value) => obj.SetValue(BindPasswordProperty, value);

        /// <summary>
        /// 数据源 -> PasswordBox
        /// </summary>
        private static void OnPasswordChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is not PasswordBox passwordBox) return;

            string newValue = e.NewValue as string ?? string.Empty;
            if (!string.Equals(passwordBox.Password, newValue, System.StringComparison.Ordinal))
            {
                passwordBox.Password = newValue;
            }
        }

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

                // PasswordBox -> 数据源
                passwordBox.PasswordChanged += PasswordBox_PasswordChanged;
            }
        }

        private static void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (sender is not PasswordBox passwordBox) return;

            // SetCurrentValue 不会破坏已有绑定
            passwordBox.SetCurrentValue(PasswordProperty, passwordBox.Password);
        }
    }
}
