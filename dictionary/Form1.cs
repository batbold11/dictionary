using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace dictionary
{
    public partial class Form1 : Form
    {
        private DataTable table = new DataTable();
        private HashSet<string> saved = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        private bool showOnlySaved = false;

        private readonly string dataFile = Path.Combine(Application.StartupPath, "words.txt");
        private readonly string savedFile = Path.Combine(Application.StartupPath, "saved.txt");

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            table.Columns.Add("Eng").Caption = "Англи";
            table.Columns.Add("Mon").Caption = "Монгол";
            table.Columns.Add("Rus").Caption = "Орос";

            LoadWords();
            LoadSaved();
            dataGridView1.DataSource = table;
            ApplyFilter();
        }

        // ---------- Файлаас унших / хадгалах ----------
        private void LoadWords()
        {
            try
            {
                if (!File.Exists(dataFile))
                {
                    string[] seed =
                    {
                        "zero\tтэг\tноль", "one\tнэг\tодин", "two\tхоёр\tдва",
                        "three\tгурав\tтри", "four\tдөрөв\tчетыре", "five\tтав\tпять",
                        "six\tзургаа\tшесть", "seven\tдолоо\tсемь", "eight\tнайм\tвосемь",
                        "nine\tес\tдевять", "ten\tарав\tдесять"
                    };
                    File.WriteAllLines(dataFile, seed);
                }

                foreach (string line in File.ReadAllLines(dataFile))
                {
                    string[] p = line.Split('\t');
                    if (p.Length >= 3) table.Rows.Add(p[0], p[1], p[2]);
                }
            }
            catch (Exception ex) { ShowError(ex); }
        }

        private void SaveWords()
        {
            try
            {
                var lines = table.Rows.Cast<DataRow>()
                    .Select(r => r["Eng"] + "\t" + r["Mon"] + "\t" + r["Rus"]);
                File.WriteAllLines(dataFile, lines);
            }
            catch (Exception ex) { ShowError(ex); }
        }

        private void LoadSaved()
        {
            try
            {
                if (File.Exists(savedFile))
                    foreach (string s in File.ReadAllLines(savedFile))
                        if (s.Trim() != "") saved.Add(s.Trim());
            }
            catch (Exception ex) { ShowError(ex); }
        }

        private void SaveSaved()
        {
            try { File.WriteAllLines(savedFile, saved); }
            catch (Exception ex) { ShowError(ex); }
        }

        private void ShowError(Exception ex)
        {
            MessageBox.Show("Алдаа гарлаа:\n" + ex.Message, "Алдаа",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        // ---------- Хайлт ----------
        private static string Esc(string s)
        {
            return s.Replace("'", "''").Replace("[", "[[]").Replace("*", "[*]").Replace("%", "[%]");
        }

        private void ApplyFilter()
        {
            var parts = new List<string>();

            string q = txtSearch.Text.Trim();
            if (q != "")
            {
                q = Esc(q);
                parts.Add("(Eng LIKE '%" + q + "%' OR Mon LIKE '%" + q + "%' OR Rus LIKE '%" + q + "%')");
            }

            if (showOnlySaved)
            {
                if (saved.Count == 0) parts.Add("1=0");
                else parts.Add("Eng IN (" + string.Join(",", saved.Select(s => "'" + s.Replace("'", "''") + "'")) + ")");
            }

            table.DefaultView.RowFilter = string.Join(" AND ", parts);
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            ApplyFilter();
        }

        // ---------- Сонгосон мөрийг талбарт харуулах ----------
        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null || dataGridView1.SelectedRows.Count == 0) return;
            DataRowView v = dataGridView1.CurrentRow.DataBoundItem as DataRowView;
            if (v == null) return;
            txtEng.Text = v["Eng"].ToString();
            txtMon.Text = v["Mon"].ToString();
            txtRus.Text = v["Rus"].ToString();
        }

        private void ClearInputs()
        {
            txtEng.Text = "";
            txtMon.Text = "";
            txtRus.Text = "";
            dataGridView1.ClearSelection();
            txtEng.Focus();
        }

        // ---------- Товчнууд ----------
        private void btnAdd_Click(object sender, EventArgs e)
        {
            string eng = txtEng.Text.Trim();
            if (eng == "" || txtMon.Text.Trim() == "" || txtRus.Text.Trim() == "")
            {
                MessageBox.Show("Гурван талбарыг бүгдийг нь бөглөнө үү.");
                return;
            }
            if (table.Rows.Cast<DataRow>().Any(r => r["Eng"].ToString().Equals(eng, StringComparison.OrdinalIgnoreCase)))
            {
                MessageBox.Show("Энэ үг аль хэдийн байна.");
                return;
            }
            table.Rows.Add(eng, txtMon.Text.Trim(), txtRus.Text.Trim());
            SaveWords();
            ClearInputs();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null || dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Засах мөрөө сонгоно уу.");
                return;
            }
            DataRowView v = (DataRowView)dataGridView1.CurrentRow.DataBoundItem;
            string oldEng = v["Eng"].ToString();
            string newEng = txtEng.Text.Trim();

            v["Eng"] = newEng;
            v["Mon"] = txtMon.Text.Trim();
            v["Rus"] = txtRus.Text.Trim();

            if (saved.Remove(oldEng)) { saved.Add(newEng); SaveSaved(); }
            SaveWords();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null || dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Устгах мөрөө сонгоно уу.");
                return;
            }
            if (MessageBox.Show("Сонгосон үгийг устгах уу?", "Баталгаажуулах",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            DataRowView v = (DataRowView)dataGridView1.CurrentRow.DataBoundItem;
            string eng = v["Eng"].ToString();
            v.Row.Delete();
            table.AcceptChanges();

            if (saved.Remove(eng)) SaveSaved();
            SaveWords();
            ClearInputs();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearInputs();
        }

        // ★ Санах
        private void btnRemember_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null || dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Санах үгээ сонгоно уу.");
                return;
            }
            DataRowView v = (DataRowView)dataGridView1.CurrentRow.DataBoundItem;
            string eng = v["Eng"].ToString();

            if (saved.Contains(eng)) saved.Remove(eng); else saved.Add(eng);
            SaveSaved();
            ApplyFilter();
        }

        // Санасан үг / Бүгд
        private void btnShowSaved_Click(object sender, EventArgs e)
        {
            showOnlySaved = !showOnlySaved;
            btnShowSaved.Text = showOnlySaved ? "Бүгд" : "Санасан үг";
            ApplyFilter();
        }

        private void btnAbout_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Толь бичиг\n" +
                "Хувилбар: " + Application.ProductVersion + "\n\n" +
                "Англи – Орос – Монгол толь бичиг.\n\n" +
                "Оюутны код: ...\n" +
                "Оюутан: ...\n" +
                "Copyright © 2026",
                "Програмын тухай", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}