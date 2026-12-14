namespace Flowers.Site
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        double total = 0;

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text.Trim() == "" ||
        textBox2.Text.Trim() == "" ||
        textBox3.Text.Trim() == "")
            {
                MessageBox.Show("Bütün xanaları doldurun!");
            }
            else if (!int.TryParse(textBox2.Text, out int count) ||
                     !double.TryParse(textBox3.Text, out double price))
            {
                MessageBox.Show("Say və qiymət rəqəm olmalıdır!");
            }
            else if (count <= 0 || price <= 0)
            {
                MessageBox.Show("Say və qiymət sıfırdan böyük olmalıdır!");
            }
            else
            {
                double result = count * price;

                dataGridView1.Rows.Add(
                    textBox1.Text,
                    count.ToString(),
                    price.ToString(),
                    result.ToString("F2")
                );

                total = total + result;

                label4.Text = "Toplam gəlir: " + total.ToString("F2");

                textBox1.Clear();
                textBox2.Clear();
                textBox3.Clear();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            DialogResult cavab = MessageBox.Show(
        "Çıxış edilsinmi?",
        "Təsdiq",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Question
    );

            if (cavab == DialogResult.Yes)
            {
                this.Close();
            }
        }
    }
}
