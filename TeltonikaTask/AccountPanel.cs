using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TeltonikaTask
{
    public class AccountPanel : Panel
    {
        public TextBox username;
        public Label id;
        public CheckBox enabled;
        public ComboBox passwordType;
        public TextBox password;
        public CheckBox selected;

        public AccountPanel() : base()
        {
            BorderStyle = BorderStyle.FixedSingle;
            Height = 110;

            id = new Label();
            id.Location = new Point(20, 0);
            Controls.Add(id);

            username = new TextBox();
            username.Location = new Point(20, 20);
            Controls.Add(username);

            enabled = new CheckBox();
            enabled.Location = new Point(20, 35);
            Controls.Add(enabled);

            passwordType = new ComboBox();
            passwordType.Location = new Point(20, 60);
            passwordType.Items.AddRange(Enum.GetNames(typeof(Password.PasswordType)));
            Controls.Add(passwordType);

            password = new TextBox();
            password.Location = new Point(20, 85);
            Controls.Add(password);

            selected = new CheckBox();
            selected.Location = new Point(0, 10);
            selected.Size = new Size(15, 15);
            Controls.Add(selected);
        }

        public void Populate(Account account)
        {
            username.Text = account.username;
            id.Text = "" + account.id;
            enabled.Checked = account.Enabled;
            passwordType.SelectedIndex = (int) account.password.type;
            password.Text = account.password.value;
        }

        public void UpdateData(Account account)
        {
            account.username = username.Text;
            account.id = int.Parse(id.Text);
            account.Enabled = enabled.Checked;
            
            if (account.password == null)
                account.password = new Password();

            account.password.type = (Password.PasswordType) passwordType.SelectedIndex;
            account.password.value = password.Text;
        }
    }
}
