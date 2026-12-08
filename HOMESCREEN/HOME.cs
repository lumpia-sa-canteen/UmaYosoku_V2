using System.Drawing;
using System.Windows.Forms;

namespace UmaYosoku_V2.HOMESCREEN
{
    public class HOME : Form
    {
        private const int FontPixelSize = 30; // change this if the text looks too big/small

        public HOME()
        {
            Text = "Home";
            ClientSize = new Size(1280, 720);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            BackColor = Color.White;

            // text, vertical center (px in 1280x720), action after the pop animation
            AddMenuButton("Characters & Stats", 482, () => { /* TODO */ });
            AddMenuButton("Menu", 523, () => { /* TODO */ });
            AddMenuButton("Racetracks", 560, () => { /* TODO */ });
            AddMenuButton("Leveling", 604, () => { /* TODO */ });
            AddMenuButton("Gacha", 647, () => { /* TODO */ });
            AddMenuButton("Exit", 685, () => Close());
        }

        private void AddMenuButton(string text, int centerY, Action onClick)
        {
            var btn = new MenuButton
            {
                Text = text,
                Font = AppFonts.Get(FontPixelSize)
            };
            btn.Location = new Point(40 - 2, centerY - btn.Height / 2);
            btn.PopFinished += (_, _) => onClick();
            Controls.Add(btn);
        }
    }
}