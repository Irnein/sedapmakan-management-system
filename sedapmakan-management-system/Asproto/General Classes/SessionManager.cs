using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asproto
{
    public static class SessionManager
    {
        public static int LoggedInUserPK { get; set; } = -1;
        public static string LoggedInUserID { get; set; } = "";
        public static void Logout()
        {
            LoggedInUserPK = -1;
            LoggedInUserID = "";
        }


    }



















}
