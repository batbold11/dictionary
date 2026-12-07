namespace dictionary
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.btnRemember = new System.Windows.Forms.Button();
            this.btnShowSaved = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.lblEng = new System.Windows.Forms.Label();
            this.txtEng = new System.Windows.Forms.TextBox();
            this.lblRus = new System.Windows.Forms.Label();
            this.txtRus = new System.Windows.Forms.TextBox();
            this.lblMon = new System.Windows.Forms.Label();
            this.txtMon = new System.Windows.Forms.TextBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnAbout = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 15);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(49, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "Хайх:";
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(70, 12);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(500, 26);
            this.txtSearch.TabIndex = 1;
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
            // 
            // btnRemember
            // 
            this.btnRemember.Location = new System.Drawing.Point(580, 10);
            this.btnRemember.Name = "btnRemember";
            this.btnRemember.Size = new System.Drawing.Size(100, 30);
            this.btnRemember.TabIndex = 2;
            this.btnRemember.Text = "★ Санах";
            this.btnRemember.UseVisualStyleBackColor = true;
            this.btnRemember.Click += new System.EventHandler(this.btnRemember_Click);
            // 
            // btnShowSaved
            // 
            this.btnShowSaved.Location = new System.Drawing.Point(686, 10);
            this.btnShowSaved.Name = "btnShowSaved";
            this.btnShowSaved.Size = new System.Drawing.Size(102, 30);
            this.btnShowSaved.TabIndex = 3;
            this.btnShowSaved.Text = "Санасан үг";
            this.btnShowSaved.UseVisualStyleBackColor = true;
            this.btnShowSaved.Click += new System.EventHandler(this.btnShowSaved_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(12, 50);
            this.dataGridView1.MultiSelect = false;
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowHeadersVisible = false;
            this.dataGridView1.RowHeadersWidth = 62;
            this.dataGridView1.RowTemplate.Height = 28;
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.Size = new System.Drawing.Size(776, 300);
            this.dataGridView1.TabIndex = 4;
            this.dataGridView1.SelectionChanged += new System.EventHandler(this.dataGridView1_SelectionChanged);
            // 
            // lblEng
            // 
            this.lblEng.AutoSize = true;
            this.lblEng.Location = new System.Drawing.Point(12, 371);
            this.lblEng.Name = "lblEng";
            this.lblEng.Size = new System.Drawing.Size(56, 20);
            this.lblEng.TabIndex = 14;
            this.lblEng.Text = "Англи:";
            // 
            // txtEng
            // 
            this.txtEng.Location = new System.Drawing.Point(70, 368);
            this.txtEng.Name = "txtEng";
            this.txtEng.Size = new System.Drawing.Size(150, 26);
            this.txtEng.TabIndex = 5;
            // 
            // lblRus
            // 
            this.lblRus.AutoSize = true;
            this.lblRus.Location = new System.Drawing.Point(235, 371);
            this.lblRus.Name = "lblRus";
            this.lblRus.Size = new System.Drawing.Size(53, 20);
            this.lblRus.TabIndex = 15;
            this.lblRus.Text = "Орос:";
            // 
            // txtRus
            // 
            this.txtRus.Location = new System.Drawing.Point(292, 368);
            this.txtRus.Name = "txtRus";
            this.txtRus.Size = new System.Drawing.Size(150, 26);
            this.txtRus.TabIndex = 6;
            // 
            // lblMon
            // 
            this.lblMon.AutoSize = true;
            this.lblMon.Location = new System.Drawing.Point(457, 371);
            this.lblMon.Name = "lblMon";
            this.lblMon.Size = new System.Drawing.Size(68, 20);
            this.lblMon.TabIndex = 16;
            this.lblMon.Text = "Монгол:";
            // 
            // txtMon
            // 
            this.txtMon.Location = new System.Drawing.Point(530, 368);
            this.txtMon.Name = "txtMon";
            this.txtMon.Size = new System.Drawing.Size(150, 26);
            this.txtMon.TabIndex = 7;
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(12, 412);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(90, 32);
            this.btnAdd.TabIndex = 8;
            this.btnAdd.Text = "Нэмэх";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnEdit
            // 
            this.btnEdit.Location = new System.Drawing.Point(108, 412);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(90, 32);
            this.btnEdit.TabIndex = 9;
            this.btnEdit.Text = "Засах";
            this.btnEdit.UseVisualStyleBackColor = true;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(204, 412);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(90, 32);
            this.btnDelete.TabIndex = 10;
            this.btnDelete.Text = "Устгах";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnClear
            // 
            this.btnClear.Location = new System.Drawing.Point(300, 412);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(100, 32);
            this.btnClear.TabIndex = 11;
            this.btnClear.Text = "Цэвэрлэх";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnAbout
            // 
            this.btnAbout.Location = new System.Drawing.Point(594, 412);
            this.btnAbout.Name = "btnAbout";
            this.btnAbout.Size = new System.Drawing.Size(90, 32);
            this.btnAbout.TabIndex = 12;
            this.btnAbout.Text = "Тухай";
            this.btnAbout.UseVisualStyleBackColor = true;
            this.btnAbout.Click += new System.EventHandler(this.btnAbout_Click);
            // 
            // btnExit
            // 
            this.btnExit.Location = new System.Drawing.Point(698, 412);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(90, 32);
            this.btnExit.TabIndex = 13;
            this.btnExit.Text = "Гарах";
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 460);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.btnAbout);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnEdit);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.txtMon);
            this.Controls.Add(this.lblMon);
            this.Controls.Add(this.txtRus);
            this.Controls.Add(this.lblRus);
            this.Controls.Add(this.txtEng);
            this.Controls.Add(this.lblEng);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.btnShowSaved);
            this.Controls.Add(this.btnRemember);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Толь бичиг";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnRemember;
        private System.Windows.Forms.Button btnShowSaved;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label lblEng;
        private System.Windows.Forms.TextBox txtEng;
        private System.Windows.Forms.Label lblRus;
        private System.Windows.Forms.TextBox txtRus;
        private System.Windows.Forms.Label lblMon;
        private System.Windows.Forms.TextBox txtMon;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnAbout;
        private System.Windows.Forms.Button btnExit;
    }
}