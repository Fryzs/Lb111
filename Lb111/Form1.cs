namespace Lb111
{
    public partial class Form1 : Form
    {
        private SeasonManager seasonManager;
        public Form1()
        {
            InitializeComponent();


            seasonManager = new SeasonManager();

            Tree tree = new Tree(pictureBox1);
            Flower flower = new Flower(pictureBox2);
            Bird bird = new Bird(pictureBox3);
            House house = new House(pictureBox4);

            seasonManager.Attach(tree);
            seasonManager.Attach(flower);
            seasonManager.Attach(bird);
            seasonManager.Attach(house);
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            seasonManager.SetSeason(Season.Spring);

        }

        private void button2_Click(object sender, EventArgs e)
        {
            seasonManager.SetSeason(Season.Summer);

        }

        private void button3_Click(object sender, EventArgs e)
        {
            seasonManager.SetSeason(Season.Autumn);

        }

        private void button4_Click(object sender, EventArgs e)
        {
            seasonManager.SetSeason(Season.Winter);

        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {

        }
    }
}
