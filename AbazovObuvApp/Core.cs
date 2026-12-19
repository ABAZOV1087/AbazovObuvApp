using AbazovObuvApp;
using System.Windows.Controls;

namespace ObuvApp
{
    public class Core
    {
        public static AbazovObuvDBEntities Context = new AbazovObuvDBEntities();

        public static Frame MainFrame { get; set; }

        public static Users CurrentUser { get; set; }
    }
}

