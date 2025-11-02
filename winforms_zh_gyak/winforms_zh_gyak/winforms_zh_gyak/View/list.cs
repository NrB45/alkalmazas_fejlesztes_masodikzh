using winforms_zh_gyak.Controller;
using winforms_zh_gyak.DAO;
using winforms_zh_gyak.Model;
using winforms_zh_gyak.View;

namespace winforms_zh_gyak
{
    public partial class list : Form
    {
        private readonly EgyedController controller;

        public list()
        {
            InitializeComponent();
            var dao = new SqliteDAO();
            controller = new EgyedController(dao);
        }

        private void list_Load(object sender, EventArgs e)
        {

        }

        //hozzadas ful elérese
        private void Add(object sender, EventArgs e) // hozzaadas_click
        {
            using var addform = new Add(controller);
            addform.ShowDialog();
        }

        private void listazas_click(object sender, EventArgs e)
        {
            dgw_allatok.DataSource = null;
            dgw_allatok.DataSource = controller.GetAllatok();
            dgw_allatok.Visible = true;
        }

        private void update(object sender, DataGridViewCellMouseEventArgs e) 
        {
            if (!(dgw_allatok.CurrentRow.DataBoundItem is Allat allat))
                return;

            using var window = new Add(controller, allat);
            window.ShowDialog();
        }
    }
}
