using System.Drawing;
using System.Windows.Forms;

namespace UmaYosoku_V2.HOMESCREEN
{
    public class HOME : Form
    {
        public HOME()
        {
            Text = "Home";
            ClientSize = new Size(1280, 720);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            BackColor = Color.White; // blank page
        }
    }
}