using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using System.Windows.Forms;

namespace Lb111
{
    public class Flower : IObserver
    {
        private PictureBox picture;

        public Flower(PictureBox pic)
        {
            picture = pic;
        }

        public void Update(Season season)
        {
            switch (season)
            {
                case Season.Spring:
                    picture.Visible = true;
                    picture.BackColor = Color.Pink;
                    break;

                case Season.Summer:
                    picture.Visible = true;
                    picture.BackColor = Color.Red;
                    break;

                case Season.Autumn:
                    picture.Visible = true;
                    picture.BackColor = Color.Brown;
                    break;

                case Season.Winter:
                    picture.Visible = false;
                    break;
            }
        }
    }
}
