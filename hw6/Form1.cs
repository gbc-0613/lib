using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace hw6
{
    public partial class Form1 : Form
    {
        private readonly string[] b_name =
        {
            "三國演義", "西遊記", "唐詩三百首", "楚辭",
            "西廂記", "水滸傳", "紅樓夢", "牡丹亭"
        };

        private readonly string[] author =
        {
            "羅貫中", "吳承恩", "孫洙", "劉向",
            "王實甫", "施耐庵", "曹雪芹", "湯顯祖"
        };

        private readonly string[] kind =
        {
            "章回小說", "章回小說", "詩選", "詩歌", "戲曲",
            "章回小說", "章回小說", "戲曲"
        };

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadBookImages();

            cmbView.Items.Add("大圖示");
            cmbView.Items.Add("詳細資料");
            cmbView.Items.Add("小圖示");
            cmbView.Items.Add("清單");
            cmbView.Items.Add("大圖示加詳細資料");

            lvwBooks.Columns.Add("書名", 100);
            lvwBooks.Columns.Add("作者", 60);
            lvwBooks.Columns.Add("類別", 60);

            lvwBooks.BeginUpdate();
            for (int i = 0; i < b_name.Length; i++)
            {
                ListViewItem lvi = new ListViewItem(b_name[i]);
                lvi.SubItems.Add(author[i]);
                lvi.SubItems.Add(kind[i]);
                lvi.ImageIndex = i;
                lvwBooks.Items.Add(lvi);
            }
            lvwBooks.EndUpdate();

            cmbView.SelectedIndex = 0;
        }

        private void cmbView_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (cmbView.SelectedIndex)
            {
                case 0:
                    lvwBooks.View = View.LargeIcon;
                    break;
                case 1:
                    lvwBooks.View = View.Details;
                    break;
                case 2:
                    lvwBooks.View = View.SmallIcon;
                    break;
                case 3:
                    lvwBooks.View = View.List;
                    break;
                case 4:
                    lvwBooks.View = View.Tile;
                    break;
            }
        }

        private void lvwBooks_ItemActivate(object sender, EventArgs e)
        {
            if (lvwBooks.SelectedIndices.Count == 0)
            {
                return;
            }

            string strBookname = b_name[lvwBooks.SelectedIndices[0]];
            bool exist = lstBorrow.Items.Contains(strBookname);
            if (exist != true)
            {
                DialogResult dr = MessageBox.Show(
                    "確定要借閱嗎?",
                    strBookname,
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (dr == DialogResult.Yes)
                {
                    lstBorrow.Items.Add(strBookname);
                }
            }
        }

        private void LoadBookImages()
        {
            string imageFolder = FindImageFolder();
            if (imageFolder == null)
            {
                MessageBox.Show("找不到 06_listview 圖片資料夾。", "圖書管理程式",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            for (int i = 1; i <= b_name.Length; i++)
            {
                string imagePath = Path.Combine(imageFolder, $"Book{i}.bmp");
                if (!File.Exists(imagePath))
                {
                    continue;
                }

                using (Image bookImage = Image.FromFile(imagePath))
                {
                    imgL.Images.Add(new Bitmap(bookImage));
                    imgS.Images.Add(new Bitmap(bookImage));
                }
            }
        }

        private string FindImageFolder()
        {
            DirectoryInfo dir = new DirectoryInfo(Application.StartupPath);
            while (dir != null)
            {
                string imageFolder = Path.Combine(dir.FullName, "06_listview");
                if (Directory.Exists(imageFolder))
                {
                    return imageFolder;
                }

                dir = dir.Parent;
            }

            return null;
        }
    }
}
