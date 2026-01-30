namespace WantABevvyWinform
{
    public partial class BevView : Form
    {
        public BevView()
        {
            InitializeComponent();
        }

        private void BevView_Load(object sender, EventArgs e)
        {

            
            BevGrid.DataSource = BevData.CoffeeBev;



        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            AddBevvy addBevvy = new AddBevvy();
            addBevvy.ShowDialog();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Are you sure you want to delete??", "Warning", MessageBoxButtons.YesNo);
            if (result == DialogResult.Yes)
            {
                BevData.CoffeeBev.RemoveAt(BevGrid.CurrentRow.Index);
                BevGrid.DataSource = null;
                BevGrid.DataSource = BevData.CoffeeBev;

            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            BevGrid.DataSource = null;
            BevGrid.DataSource = BevData.CoffeeBev;
        }
    }
}
