using System.Runtime.Serialization.Formatters.Binary;

namespace БАА_11_ПиТПМ
{
    public partial class Form1 : Form
    {
        private List<Train> trains = new List<Train>();
        public Form1()
        {
            InitializeComponent();
          
            trains.Add(new Train("Москва", 5, new DateTime(2025, 1, 1, 10, 30, 0)));
            trains.Add(new Train("Питер", 2, new DateTime(2025, 1, 1, 12, 0, 0)));
            RefreshList();
        }

        private void RefreshList()
        {
            lstTrains.Items.Clear();
            foreach (var t in trains)
                lstTrains.Items.Add(t.ToString());
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnSortByNumber_Click(object sender, EventArgs e)
        {
            trains = trains.OrderBy(t => t.TrainNumber).ToList();
            RefreshList();
        }

        private void btnSortByDestination_Click(object sender, EventArgs e)
        {
            trains = trains.OrderBy(t => t.Destination).ToList();
            RefreshList();
        }

        private void btnFindByNumber_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtSearchNumber.Text, out int num))
            {
                MessageBox.Show("Введите число");
                return;
            }
            var found = trains.FirstOrDefault(t => t.TrainNumber == num);
            MessageBox.Show(found != null ? found.ToString() : "Поезд не найден");
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            var bf = new BinaryFormatter();
            using (var fs = new FileStream("trains.dat", FileMode.Create))
            {
                bf.Serialize(fs, trains);
            }
            MessageBox.Show("Сохранено");
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            if (!File.Exists("trains.dat")) return;
            var bf = new BinaryFormatter();
            using (var fs = new FileStream("trains.dat", FileMode.Open))
            {
                var loaded = (List<Train>)bf.Deserialize(fs);
                trains.AddRange(loaded); 
            }
            RefreshList();
        }

        private void txtSearchNumber_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                
                string dest = txtDestination.Text.Trim();
                int number = int.Parse(txtTrainNumber.Text.Trim());

                
                DateTime time = DateTime.Parse(txtDepartureTime.Text.Trim());

                
                if (string.IsNullOrEmpty(dest))
                {
                    MessageBox.Show("Введите пункт назначения!");
                    return;
                }

               
                Train newTrain = new Train(dest, number, time);

                
                trains.Add(newTrain);

                RefreshList();

                
                txtDestination.Clear();
                txtTrainNumber.Clear();
                txtDepartureTime.Clear();
            }
            catch (Exception ex)
            {
                
                MessageBox.Show("Ошибка ввода данных. Проверьте номер поезда и время.\n" + ex.Message);
            }
        }
    }
}
