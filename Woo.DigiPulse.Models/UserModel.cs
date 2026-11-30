using System.ComponentModel;
using System.Runtime.CompilerServices;
using FreeSql.DataAnnotations;
using Woo.Persistent.Freesql.Domain;

namespace Woo.DigiPulse.Models
{
    /// <summary>
    /// 登录用户信息，对应数据库中的一张表。
    /// 实现 <see cref="INotifyPropertyChanged"/>，以便 WPF 中 User.UserName / User.Password
    /// 等嵌套属性变化时，界面与 ViewModel 的命令状态能够同步刷新。
    /// </summary>
    public class UserModel : INotifyPropertyChanged, IPersistentFreeSqlObject
    {
        /// <summary>
        /// 主键，由数据库生成。
        /// </summary>
        [Column(IsPrimary = true, IsIdentity = true)]
        public long Id { get; set; }

        private string _userName = "admin";
        private string _password = string.Empty;
        private string _realName = string.Empty;
        private string _employNum = string.Empty;
        private string _phoneNumber = string.Empty;

        /// <summary>
        /// 属性变更通知
        /// </summary>
        public event PropertyChangedEventHandler? PropertyChanged;

        /// <summary>
        /// 账号（工号 / 手机号 / 用户名）
        /// </summary>
        public string UserName
        {
            get => _userName;
            set => SetField(ref _userName, value);
        }

        /// <summary>
        /// 密码（明文只存在于内存中，界面使用 PasswordBox 绑定）
        /// </summary>
        public string Password
        {
            get => _password;
            set => SetField(ref _password, value);
        }

        /// <summary>
        /// 真实姓名
        /// </summary>
        public string RealName
        {
            get => _realName;
            set => SetField(ref _realName, value);
        }

        /// <summary>
        /// 工号
        /// </summary>
        public string EmployNum
        {
            get => _employNum;
            set => SetField(ref _employNum, value);
        }

        /// <summary>
        /// 手机号码
        /// </summary>
        public string PhoneNumber
        {
            get => _phoneNumber;
            set => SetField(ref _phoneNumber, value);
        }

        private bool SetField(ref string field, string value, [CallerMemberName] string? propertyName = null)
        {
            value ??= string.Empty;
            if (string.Equals(field, value, StringComparison.Ordinal))
            {
                return false;
            }

            field = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
            return true;
        }
    }
}
