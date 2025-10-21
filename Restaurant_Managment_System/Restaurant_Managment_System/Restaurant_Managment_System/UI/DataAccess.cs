using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.UI.Design;
using System.Data;
using System.Data.SqlClient;
namespace Restaurant_Managment_System.UI
{
    internal class DataAccess
    {
        public static string ConString = @"Data Source=DESKTOP-3LG6UHL\SQLEXPRESS;Initial Catalog=RMS;Integrated Security=True;Encrypt=False";
        public static string UserName = "";
    }
}
