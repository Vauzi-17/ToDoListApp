using System.Data;

namespace To_Do_List_App
{
    public partial class ToDoList : Form
    {
        public ToDoList()
        {
            InitializeComponent();
        }

        DataTable todolist = new DataTable();
        bool isEditing = false;

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void todolistview_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void ToDoList_Load(object sender, EventArgs e)
        {
            todolist.Columns.Add("Judul");
            todolist.Columns.Add("Deskripsi");

            todolistview.DataSource = todolist;
        }

        private void barubtn_Click(object sender, EventArgs e)
        {
            judultb.Text = "";
            deskripsitb.Text = "";

        }

        private void editbtn_Click(object sender, EventArgs e)
        {
            isEditing = true;
            judultb.Text = todolist.Rows[todolistview.CurrentCell.RowIndex].ItemArray[0].ToString();
            deskripsitb.Text = todolist.Rows[todolistview.CurrentCell.RowIndex].ItemArray[1].ToString();
        }

        private void hapusbtn_Click(object sender, EventArgs e)
        {
            try
            {
                todolist.Rows[todolistview.CurrentCell.RowIndex].Delete();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex);
            }
        }

        private void simpanbtn_Click(object sender, EventArgs e)
        {
            if(isEditing)
            {
                todolist.Rows[todolistview.CurrentCell.RowIndex]["Judul"] = judultb.Text;
                todolist.Rows[todolistview.CurrentCell.RowIndex]["Deskripsi"] = deskripsitb.Text;
            }
            else
            {
                todolist.Rows.Add(judultb.Text, deskripsitb.Text);
            }
            judultb.Text = "";
            deskripsitb.Text = "";
            isEditing = false;
        }
    }
}
