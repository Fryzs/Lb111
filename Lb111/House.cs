using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using System.Windows.Forms;

namespace Lb111
{
    public class House : IObserver
    {
        private PictureBox picture;

        public House(PictureBox pic)
        {
            picture = pic;
        }

        public void Update(Season season)
        {


            switch (season)
            {
                case Season.Spring:
                    picture.BackColor = Color.Brown;
                    break;

                case Season.Summer:
                    picture.BackColor = Color.Brown;
                    break;

                case Season.Autumn:
                    picture.BackColor = Color.Blue;
                    break;

                case Season.Winter:
                    picture.BackColor = Color.LightGray;
                    break;
            }
        }
    }
}
