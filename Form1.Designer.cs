namespace To_Do_List_App
{
    partial class ToDoList
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            judultb = new TextBox();
            deskripsitb = new TextBox();
            label2 = new Label();
            label3 = new Label();
            barubtn = new Button();
            editbtn = new Button();
            hapusbtn = new Button();
            simpanbtn = new Button();
            todolistview = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)todolistview).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.Font = new Font("Segoe UI", 26.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(1065, 72);
            label1.TabIndex = 0;
            label1.Text = "To Do List";
            label1.TextAlign = ContentAlignment.TopCenter;
            label1.Click += label1_Click;
            // 
            // judultb
            // 
            judultb.Location = new Point(12, 84);
            judultb.Name = "judultb";
            judultb.Size = new Size(1065, 23);
            judultb.TabIndex = 1;
            // 
            // deskripsitb
            // 
            deskripsitb.Location = new Point(12, 131);
            deskripsitb.Name = "deskripsitb";
            deskripsitb.Size = new Size(1065, 23);
            deskripsitb.TabIndex = 2;
            // 
            // label2
            // 
            label2.Location = new Point(12, 113);
            label2.Name = "label2";
            label2.Size = new Size(1065, 15);
            label2.TabIndex = 3;
            label2.Text = "Deskripsi";
            // 
            // label3
            // 
            label3.Location = new Point(12, 66);
            label3.Name = "label3";
            label3.Size = new Size(1065, 15);
            label3.TabIndex = 4;
            label3.Text = "Judul";
            // 
            // barubtn
            // 
            barubtn.Location = new Point(12, 160);
            barubtn.Name = "barubtn";
            barubtn.Size = new Size(266, 32);
            barubtn.TabIndex = 5;
            barubtn.Text = "Bersihkan";
            barubtn.UseVisualStyleBackColor = true;
            barubtn.Click += barubtn_Click;
            // 
            // editbtn
            // 
            editbtn.Location = new Point(279, 160);
            editbtn.Name = "editbtn";
            editbtn.Size = new Size(263, 32);
            editbtn.TabIndex = 6;
            editbtn.Text = "Edit";
            editbtn.UseVisualStyleBackColor = true;
            editbtn.Click += editbtn_Click;
            // 
            // hapusbtn
            // 
            hapusbtn.Location = new Point(543, 160);
            hapusbtn.Name = "hapusbtn";
            hapusbtn.Size = new Size(266, 32);
            hapusbtn.TabIndex = 7;
            hapusbtn.Text = "Hapus";
            hapusbtn.UseVisualStyleBackColor = true;
            hapusbtn.Click += hapusbtn_Click;
            // 
            // simpanbtn
            // 
            simpanbtn.Location = new Point(811, 160);
            simpanbtn.Name = "simpanbtn";
            simpanbtn.Size = new Size(266, 32);
            simpanbtn.TabIndex = 8;
            simpanbtn.Text = "Simpan";
            simpanbtn.UseVisualStyleBackColor = true;
            simpanbtn.Click += simpanbtn_Click;
            // 
            // todolistview
            // 
            todolistview.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            todolistview.BackgroundColor = Color.White;
            todolistview.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            todolistview.Location = new Point(12, 198);
            todolistview.Name = "todolistview";
            todolistview.Size = new Size(1065, 438);
            todolistview.TabIndex = 9;
            todolistview.CellContentClick += todolistview_CellContentClick;
            // 
            // ToDoList
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Gray;
            ClientSize = new Size(1089, 648);
            Controls.Add(todolistview);
            Controls.Add(simpanbtn);
            Controls.Add(hapusbtn);
            Controls.Add(editbtn);
            Controls.Add(barubtn);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(deskripsitb);
            Controls.Add(judultb);
            Controls.Add(label1);
            Name = "ToDoList";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "To Do List";
            Load += ToDoList_Load;
            ((System.ComponentModel.ISupportInitialize)todolistview).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox judultb;
        private TextBox deskripsitb;
        private Label label2;
        private Label label3;
        private Button barubtn;
        private Button editbtn;
        private Button hapusbtn;
        private Button simpanbtn;
        private DataGridView todolistview;
    }
}
