using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Box
{
    internal class Program
    {
        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        public static extern int MessageBox(IntPtr hWnd, String text, String caption, uint type);

        static void Main()
        {
            MessageBox(IntPtr.Zero, "My name is Dima", "Information about me", 0);
            MessageBox(IntPtr.Zero, "I'm a human", "Information about me", 0);
            MessageBox(IntPtr.Zero, "blablabla", "Information about me", 0);
        }
    }
}
