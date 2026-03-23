using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using System.Windows.Forms;

namespace Lb111
{
    public class Tree : IObserver
    {
        private PictureBox picture;

        public Tree(PictureBox pic)
        {
            picture = pic;
        }

        public void Update(Season season)
        {
            switch (season)
            {
                case Season.Spring:
                    picture.BackColor = Color.LightGreen;
                    break;

                case Season.Summer:
                    picture.BackColor = Color.Green;
                    break;

                case Season.Autumn:
                    picture.BackColor = Color.Orange;
                    break;

                case Season.Winter:
                    picture.BackColor = Color.White;
                    break;
            }
        }
    }
}
