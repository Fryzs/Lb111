using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using System.Windows.Forms;

namespace Lb111
{
    public class Bird : IObserver
    {
        private PictureBox picture;


        public Bird(PictureBox pic)
        {
            picture = pic;
        }

        public void Update(Season season)
        {
            if (season == Season.Winter)
            {
                picture.Visible = false;
            }
            else
            {
                picture.Visible = true;
            }
        }
    }
}
