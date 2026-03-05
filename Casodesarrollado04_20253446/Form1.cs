namespace Casodesarrollado04_20253446
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void frmFacturas_Load(object sender, EventArgs e)
        {
            lblfecha.Text = muestraFecha();
            txtFechaFact.Text = muestraFecha();
        }

        Func<string> muestraFecha = () => DateTime.Now.ToShortDateString();

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            int numFactura = int.Parse(txtNumFact.Text);
            DateTime fechaFact = DateTime.Parse(txtFechaFact.Text);
            double montoFact = double.Parse(textBox2.Text);

            lblfecha.Text = txtFechaFact.Text;

            Factura objF = new Factura(numFactura, fechaFact, montoFact);

            ListViewItem fila = new ListViewItem(objF.numFactura.ToString());
            fila.SubItems.Add(objF.fechaFact.ToShortDateString());
            fila.SubItems.Add(objF.montoFact.ToString("C"));
            lvFacturas.Items.Add(fila);

            lblTotalFact.Text = objF.totalFacturas().ToString();
            lblTotalSub.Text = objF.calculaTotalSubtotal().ToString("C");
            lblComision.Text = objF.calculaComision().ToString("C");
        }

    }
}