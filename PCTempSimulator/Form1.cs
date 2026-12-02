using System.IO;

namespace PCTempSimulator
{
    public partial class Form1 : Form
    {
        private int contador = 0;
        private readonly Random random = new Random();
        private readonly string filePath = Path.Combine(AppContext.BaseDirectory, "logTemperaturas.txt");
             
        public Form1()
        {
            InitializeComponent();

            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }
        }
        
        // Sensor Random: escoge una temperatura, la muestra en la caja y la evalua
        private void randomTemp_Click(object sender, EventArgs e)
        {
            numericUpDown1.Value = random.Next(0, 151);   // 0 to 150
            Resultado r = Controlador.Evaluar(numericUpDown1.Value);
            Indicadores(r);
        }

        // Sensor: simula la lectura de un sensor, la muestra en la caja y la evalua
        private void evaluarTemp_Click(object sender, EventArgs e)
        {
            Resultado r = Controlador.Evaluar(numericUpDown1.Value);
            Indicadores(r);
        }

        private void Indicadores(Resultado r)
        {
            // Estado
            label3.Text = r.Mensaje;
            label3.ForeColor = r.Estado switch
            {
                "Normal" => Color.ForestGreen,
                "Moderada" => Color.Goldenrod,
                "Alta" => Color.DarkOrange,
                _ => Color.Firebrick
            };

            // Ventilador
            label2.Text = $"Velocidad del ventilador: {r.Velocidad}%";
            progressBar1.Value = r.Velocidad;

            if (listView1.Items.Count == 10) 
            {
                var records = listView1.Items.Cast<ListViewItem>().
                    Select(item => string.Join(" | ",
                        item.SubItems.Cast<ListViewItem.ListViewSubItem>().Select(s => s.Text)));

                File.AppendAllLines(filePath, records);

                listView1.Items.Clear();
            }

            // Filas de Tabla
            contador++;
            
            int minutos = r.Alerta ? random.Next(1, 6) : random.Next(6, 61); // 1 a 5 minutos if alert, pues 6 a 60 minutos

            var fila = new ListViewItem(contador.ToString());
            fila.SubItems.Add($"{r.Temperatura} °C");
            fila.SubItems.Add(r.Estado);
            fila.SubItems.Add($"{r.Velocidad}%");
            fila.SubItems.Add($"{minutos} min");
            fila.SubItems.Add(r.Alerta ? "Sí" : "No");
            fila.SubItems.Add(DateTime.Now.ToString("MM/dd/yyyy"));
            listView1.Items.Add(fila);

            // Popup
            if (r.Alerta)
            {
                MessageBox.Show($"Temperatura crítica: {r.Temperatura} °C\nVentilador al 100%.",
                    "ALERTA", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}