using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using grachev.DBCon;

namespace grachev
{
    public partial class UserControlJuri : UserControl
    {
        public UserControlJuri()
        {
            InitializeComponent();
        }

        public void Fill(User user, int number)
        {
            label1.Text = "Жюри - " + number.ToString();
            userBindingSource.DataSource = user;
        }

        private void UserControlJuri_Load(object sender, EventArgs e)
        {

        }
    }
}
