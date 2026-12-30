using mshtml;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.Odbc;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;
using System.Xml.Linq;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Rebar;


namespace app_acessorios_a_registrar
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            button1.Click += new EventHandler(button1_Click);

         

            // Eventos da dataGridView1
            dataGridView1.DataBindingComplete += (s, e) => FormatarGrid1();
            dataGridView1.Sorted += (s, e) => FormatarGrid1();

            // Eventos da dataGridView3
            dataGridView3.DataBindingComplete += (s, e) => FormatarGrid3();
            dataGridView3.Sorted += (s, e) => FormatarGrid3();

            // Eventos da dataGridView4
            dataGridView4.DataBindingComplete += (s, e) => FormatarGrid4();
            dataGridView4.Sorted += (s, e) => FormatarGrid4();

            // Eventos da dataGridView5
            dataGridView5.DataBindingComplete += (s, e) => FormatarGrid5();
            dataGridView5.Sorted += (s, e) => FormatarGrid5();
        

        }
        private int h = 0;
        private int k;

        private string l;
        private void dataGridView1_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridView1.CurrentCell.ColumnIndex.Equals(0))
                if (dataGridView1.CurrentCell != null && dataGridView1.CurrentCell.Value != null)
                {
                    if (k == 1)
                    {
                        h = 1;

                        textBox1.Text = dataGridView1.CurrentCell.Value.ToString();
                        button1_Click(null, null);
                    }
                    else if (k == 2)
                    {
                        h = 2;

                        textBox1.Text = dataGridView1.CurrentCell.Value.ToString();
                        button2_Click(null, null);
                    }
                    else
                    {
                        h = 3;

                        textBox1.Text = dataGridView1.CurrentCell.Value.ToString();
                        button6_Click(null, null);
                    }




                    /*var z = dataGridView1.CurrentCell.Value.ToString();

                    string sqlCommand = "SELECT GPR_ArtigoComponentes.Componente, (select Artigo.Descricao From Artigo where GPR_ArtigoComponentes.Componente= Artigo.Artigo) As Descrição, GPR_ArtigoComponentes.consumo  As Quantidade, (select Artigo.CodBarras From Artigo where GPR_ArtigoComponentes.Componente= Artigo.Artigo) As CodBarras FROM Artigo, GPR_ArtigoComponentes where GPR_ArtigoComponentes.Artigo=Artigo.Artigo AND (Artigo.Artigo like '" + z + "' or Artigo.CodBarras like '" + z + "')";
                    string connectionString = ConfigurationManager.ConnectionStrings["DatabaseConnectionString"].ConnectionString;


                    SqlConnection ds = new SqlConnection(connectionString);



                    ds.Open();


                    SqlDataAdapter da = new SqlDataAdapter(sqlCommand, ds);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    ds.Close();

                    dataGridView1.DataSource = dt;

                    textBox1.Text = z;*/
                }



        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {


            if (dataGridView1.CurrentCell.ColumnIndex.Equals(3))
                if (dataGridView1.CurrentCell != null && dataGridView1.CurrentCell.Value != null)
                {
                    dataGridView1.Columns[3].DefaultCellStyle.Font = new Font("Microsoft Sans Serif", 8);
                }

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            var s = textBox1.Text;
            string sqlCommand = "select top 20 Artigo, Descricao From Artigo where Artigo like '" + s + "%'";
            string connectionString = ConfigurationManager.ConnectionStrings["DatabaseConnectionString"].ConnectionString;
            SqlConnection ds = new SqlConnection(connectionString);



            ds.Open();


            SqlDataAdapter da = new SqlDataAdapter(sqlCommand, ds);
            DataTable dt = new DataTable();
            da.Fill(dt);
            ds.Close();


            dataGridView2.DataSource = dt;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (h == 0) { l = textBox1.Text; }
            k = 1;

            var s = textBox1.Text;

            string sqlCommand = "SELECT GPR_ArtigoComponentes.Componente, (select Artigo.Descricao From Artigo where GPR_ArtigoComponentes.Componente= Artigo.Artigo) As Descrição, GPR_ArtigoComponentes.consumo  As Quantidade, (select Artigo.CodBarras From Artigo where GPR_ArtigoComponentes.Componente= Artigo.Artigo) As CodBarras FROM Artigo, GPR_ArtigoComponentes where GPR_ArtigoComponentes.Artigo=Artigo.Artigo AND (Artigo.Artigo like '" + s + "' or Artigo.CodBarras like '" + s + "') AND (GPR_ArtigoComponentes.Componente like '3%' or GPR_ArtigoComponentes.Componente like '4%')";
            string connectionString = ConfigurationManager.ConnectionStrings["DatabaseConnectionString"].ConnectionString;

            SqlConnection ds = new SqlConnection(connectionString);



            ds.Open();


            SqlDataAdapter da = new SqlDataAdapter(sqlCommand, ds);
            DataTable d3 = new DataTable();


            da.Fill(d3);
            ds.Close();



            dataGridView1.DataSource = d3;

            dataGridView1.Columns[1].Width = 350;
            dataGridView1.Columns[3].Width = 400;
            dataGridView1.RowTemplate.Height = 20;
            dataGridView1.Columns[3].DefaultCellStyle.Font = new Font("Code 128", 60);
            dataGridView1.DefaultCellStyle.BackColor = Color.LightCoral;











        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridView2.CurrentCell.ColumnIndex.Equals(0))
                if (dataGridView2.CurrentCell != null && dataGridView2.CurrentCell.Value != null)
                {
                    var t = dataGridView2.CurrentCell.Value.ToString();
                    if (Encomendas.SelectedTab == tabPage1)
                    {
                        textBox1.Text = t;
                        h = 0;
                    }
                    else if (Encomendas.SelectedTab == tabPage2)
                    {
                        textBox2.Text = t;
                        h = 0;
                    }
                    else
                        textBox1.Text = t;
                    h = 0;
                }

        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (h == 0) { l = textBox1.Text; }
            k = 2;

            var s = textBox1.Text;

            string sqlCommand = "SELECT GPR_ArtigoComponentes.Componente, (select Artigo.Descricao From Artigo where GPR_ArtigoComponentes.Componente= Artigo.Artigo) As Descrição, GPR_ArtigoComponentes.consumo  As Quantidade, (select Artigo.CodBarras From Artigo where GPR_ArtigoComponentes.Componente= Artigo.Artigo) As CodBarras FROM Artigo, GPR_ArtigoComponentes where GPR_ArtigoComponentes.Artigo=Artigo.Artigo AND (Artigo.Artigo like '" + s + "' or Artigo.CodBarras like '" + s + "')";
            string connectionString = ConfigurationManager.ConnectionStrings["DatabaseConnectionString"].ConnectionString;

            SqlConnection ds = new SqlConnection(connectionString);



            ds.Open();


            SqlDataAdapter da = new SqlDataAdapter(sqlCommand, ds);
            DataTable d3 = new DataTable();

            da.Fill(d3);
            ds.Close();



            dataGridView1.DataSource = d3;

            dataGridView1.Columns[1].Width = 350;
            dataGridView1.Columns[3].Width = 400;
            dataGridView1.RowTemplate.Height = 20;
            dataGridView1.Columns[3].DefaultCellStyle.Font = new Font("Code 128", 60);
            dataGridView1.DefaultCellStyle.BackColor = Color.White;

           





        }

        private void button3_Click(object sender, EventArgs e)
        {

            if (h == 1)
            {
                h = 0;

                textBox1.Text = l;
                button1_Click(null, null);
            }
            else if (h == 2)
            {
                h = 0;

                textBox1.Text = l;
                button2_Click(null, null);
            }
            else
            {
                h = 0;

                textBox1.Text = l;
                button6_Click(null, null);
            }



            /*if (l != null)
            {
                textBox1.Text = l;
                string sqlCommand = "SELECT GPR_ArtigoComponentes.Componente, (select Artigo.Descricao From Artigo where GPR_ArtigoComponentes.Componente= Artigo.Artigo) As Descrição, GPR_ArtigoComponentes.consumo  As Quantidade, (select Artigo.CodBarras From Artigo where GPR_ArtigoComponentes.Componente= Artigo.Artigo) As CodBarras FROM Artigo, GPR_ArtigoComponentes where GPR_ArtigoComponentes.Artigo=Artigo.Artigo AND (Artigo.Artigo like '" + l + "' or Artigo.CodBarras like '" + l + "')";
                string connectionString = ConfigurationManager.ConnectionStrings["DatabaseConnectionString"].ConnectionString;

                SqlConnection ds = new SqlConnection(connectionString);



                ds.Open();


                SqlDataAdapter da = new SqlDataAdapter(sqlCommand, ds);
                DataTable dt = new DataTable();
                da.Fill(dt);
                ds.Close();

                dataGridView1.DataSource = dt;

                dataGridView1.Columns[1].Width = 350;
                dataGridView1.Columns[3].Width = 400;
                dataGridView1.RowTemplate.Height = 80;
                dataGridView1.Columns[3].DefaultCellStyle.Font = new Font("Code 128", 60);
                


            }*/
        }

        private void button4_Click(object sender, EventArgs e)
        {
            string a = "";
            try
            {
                a = dataGridView1.SelectedRows[0].Cells[0].Value.ToString();
                if (String.Compare(a, "2") < 0 || a.StartsWith("31AF"))
                {
                    // Auto-download & setup correct ChromeDriver version


                    // Optional: custom options (headless, profile, etc.)
                    var options = new ChromeOptions();
                    // options.AddArgument("--headless=new");          // uncomment for no UI
                    // options.AddArgument("--disable-gpu");           // sometimes needed
                    // options.AddArgument("--user-data-dir=profile"); // use specific profile

                    var service = ChromeDriverService.CreateDefaultService();
                    IWebDriver driver = new ChromeDriver(service, options);
                    try
                    {
                        driver.Manage().Window.Maximize();
                        driver.Navigate().GoToUrl("http://10.0.0.243/gpr/pedidosmaterial/Pedidos_MP_Fabrico/pedidos_mp_fabrico.php");



                        try
                        {
                            var input = driver.FindElement(By.Name("pesquisa"));
                            //input.Equals("NewVaue");
                            input.SendKeys(a);
                            var input1 = driver.FindElement(By.Id("fillup"));
                            //input.Equals("NewVaue");
                            input1.SendKeys("1");
                            var input2 = driver.FindElement(By.Id("cbUni"));
                            //input.Equals("NewVaue");
                            input2.SendKeys("Caixa");
                            var input3 = driver.FindElement(By.Id("cbLoc"));
                            //input.Equals("NewVaue");
                            input3.SendKeys("Linha1");
                            var input4 = driver.FindElement(By.Id("cbPri"));
                            //input.Equals("NewVaue");
                            input4.SendKeys("Urgencia Media"); ;


                            //System.Threading.Thread.Sleep(50000);
                            //driver.Quit();
                        }
                        catch (Exception ex) { MessageBox.Show(ex.ToString()); Console.WriteLine(ex.ToString()); }
                        finally { }
                        //"não foi possivel abrir Web Browser"//

                    }
                    catch (Exception ex) { MessageBox.Show("não foi possivel abrir Web Browser", ex.ToString()); Console.WriteLine(ex.ToString()); }
                    finally { }
                }
                else if (String.Compare(a, "A") < 0)
                {// Auto-download & setup correct ChromeDriver version


                    // Optional: custom options (headless, profile, etc.)
                    var options = new ChromeOptions();
                    // options.AddArgument("--headless=new");          // uncomment for no UI
                    // options.AddArgument("--disable-gpu");           // sometimes needed
                    // options.AddArgument("--user-data-dir=profile"); // use specific profile
                    var service = ChromeDriverService.CreateDefaultService();
                    IWebDriver driver = new ChromeDriver(service, options);
                    try
                    {
                        driver.Manage().Window.Maximize();
                        driver.Navigate().GoToUrl("http://10.0.0.243/gpr/PedidosMaterial/pedidos_MP_pintura/pedidos_MP_pintura.php");
                        try
                        {
                            var input = driver.FindElement(By.Name("pesquisa"));
                            //input.Equals("NewVaue");
                            input.SendKeys(a);
                            var input1 = driver.FindElement(By.Id("fillup"));
                            //input.Equals("NewVaue");
                            input1.SendKeys("1");
                            var input2 = driver.FindElement(By.Id("cbUni"));
                            //input.Equals("NewVaue");
                            input2.SendKeys("Caixa");
                            var input3 = driver.FindElement(By.Id("cbLoc"));
                            //input.Equals("NewVaue");
                            input3.SendKeys("Linha1");
                            var input4 = driver.FindElement(By.Id("cbPri"));
                            //input.Equals("NewVaue");
                            input4.SendKeys("Urgencia Media"); ;


                            //System.Threading.Thread.Sleep(50000);
                            //driver.Quit();
                        }
                        catch (Exception ex) { MessageBox.Show(ex.ToString()); Console.WriteLine(ex.ToString()); }
                        finally { }


                    }
                    catch (Exception ex) { MessageBox.Show("não foi possivel abrir Web Browser", ex.ToString()); Console.WriteLine(ex.ToString()); }
                    finally { }
                }
                else
                {// Auto-download & setup correct ChromeDriver version


                    // Optional: custom options (headless, profile, etc.)
                    var options = new ChromeOptions();
                    // options.AddArgument("--headless=new");          // uncomment for no UI
                    // options.AddArgument("--disable-gpu");           // sometimes needed
                    // options.AddArgument("--user-data-dir=profile"); // use specific profile

                    var service = ChromeDriverService.CreateDefaultService();
                    IWebDriver driver = new ChromeDriver(service, options);
                    try
                    {
                        driver.Manage().Window.Maximize();
                        driver.Navigate().GoToUrl("http://10.0.0.243/gpr/PedidosMaterial/pedidos_MP/pedidos_mp.php");
                        try
                        {
                            var input = driver.FindElement(By.Name("pesquisa"));
                            //input.Equals("NewVaue");
                            input.SendKeys(a);
                            var input1 = driver.FindElement(By.Id("fillup"));
                            //input.Equals("NewVaue");
                            input1.SendKeys("1");
                            var input2 = driver.FindElement(By.Id("cbUni"));
                            //input.Equals("NewVaue");
                            input2.SendKeys("Caixa");
                            var input3 = driver.FindElement(By.Id("cbLoc"));
                            //input.Equals("NewVaue");
                            input3.SendKeys("Linha1");
                            var input4 = driver.FindElement(By.Id("cbPri"));
                            //input.Equals("NewVaue");
                            input4.SendKeys("Urgencia Media"); ;


                            //System.Threading.Thread.Sleep(50000);
                            //driver.Quit();
                        }
                        catch (Exception ex) { MessageBox.Show(ex.ToString()); Console.WriteLine(ex.ToString()); }
                        finally { }


                    }
                    catch (Exception ex) { MessageBox.Show("não foi possivel abrir Web Browser", ex.ToString()); Console.WriteLine(ex.ToString()); }
                    finally { }
                }
            }
            catch { MessageBox.Show("Tem de selecionar uma linha"); }







        }

        private void button5_Click(object sender, EventArgs e)
        {

            if (k == 1) { }
            else
            { button1.PerformClick(); k = 1; }


            string c = "";
            try
            {
                c = dataGridView1.SelectedRows[0].Cells[3].Value.ToString();
                // Auto-download & setup correct ChromeDriver version


                // Optional: custom options (headless, profile, etc.)
                var options = new ChromeOptions();
                // options.AddArgument("--headless=new");          // uncomment for no UI
                // options.AddArgument("--disable-gpu");           // sometimes needed
                // options.AddArgument("--user-data-dir=profile"); // use specific profile
                var service = ChromeDriverService.CreateDefaultService();
                IWebDriver driver = new ChromeDriver(service, options);

                try
                {
                    driver.Manage().Window.Maximize();
                    driver.Navigate().GoToUrl("http://10.0.0.243/SOFT/Montagem/linha1/regl1_/regl1_.php");
                    try
                    {

                        var input5 = driver.FindElement(By.Id("artigoCodBarras"));
                        //input.Equals("NewVaue");
                        input5.SendKeys(c);



                        //System.Threading.Thread.Sleep(50000);
                        //driver.Quit();
                    }
                    catch (Exception ex) { MessageBox.Show(ex.ToString()); Console.WriteLine(ex.ToString()); }
                    finally { }


                }
                catch (Exception ex) { MessageBox.Show("não foi possivel abrir Web Browser", ex.ToString()); Console.WriteLine(ex.ToString()); }
                finally { }



            }
            catch { MessageBox.Show("Tem de selecionar uma linha"); }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            if (h == 0) { l = textBox1.Text; }
            k = 3;

            var s = textBox1.Text;

            string sqlCommand = "SELECT comp.Componente, a.Descricao AS Descrição, comp.consumo AS Quantidade, SUM(CASE WHEN ar.Armazem IN ('ZP0','ZPD','ZPP','ZKD','ZPM') THEN ar.StkActual ELSE 0 END) AS Stock_total, SUM(CASE WHEN ar.Armazem = 'ZP0' THEN ar.StkActual ELSE 0 END) AS ZP0_MP, SUM(CASE WHEN ar.Armazem = 'ZPD' THEN ar.StkActual ELSE 0 END) AS ZPD_MP_Avepk, SUM(CASE WHEN ar.Armazem = 'ZPP' THEN ar.StkActual ELSE 0 END) AS ZPP_Pintura, SUM(CASE WHEN ar.Armazem = 'ZKD' THEN ar.StkActual ELSE 0 END) AS ZKD_Pintura_Avepk, SUM(CASE WHEN ar.Armazem = 'ZPM' THEN ar.StkActual ELSE 0 END) AS ZPM_Fabrico FROM GPR_ArtigoComponentes comp INNER JOIN Artigo a ON comp.Componente = a.Artigo LEFT JOIN V_INV_ArtigoArmazemResumido ar ON ar.Artigo = comp.Componente INNER JOIN Artigo main_artigo ON comp.Artigo = main_artigo.Artigo WHERE (main_artigo.Artigo like '" + s + "' or main_artigo.CodBarras like '" + s + "') GROUP BY comp.Componente, a.Descricao, comp.consumo, a.CodBarras";
            string connectionString = ConfigurationManager.ConnectionStrings["DatabaseConnectionString"].ConnectionString;

            SqlConnection ds = new SqlConnection(connectionString);



            ds.Open();


            SqlDataAdapter da = new SqlDataAdapter(sqlCommand, ds);
            DataTable d3 = new DataTable();
            da.Fill(d3);
            ds.Close();



            dataGridView1.DataSource = d3;
            // Começa no 1 (segunda coluna) em vez de 0 (primeira coluna)
            


        }

        private void button7_Click(object sender, EventArgs e)
        {
            string c = "";
            try
            {
                c = dataGridView1.SelectedRows[0].Cells[0].Value.ToString();

                var options = new ChromeOptions();

                var service = ChromeDriverService.CreateDefaultService();
                IWebDriver driver = new ChromeDriver(service, options);

                try
                {
                    driver.Manage().Window.Maximize();
                    driver.Navigate().GoToUrl("http://10.0.0.243/GPR/ProcDesen.php/?artigo=" + c);



                }
                catch (Exception ex)
                {
                    // ISTO VAI DIZER EXATAMENTE O QUE FALTA
                    MessageBox.Show("ERRO DETALHADO: " + ex.ToString());
                }



            }
            catch (Exception ex)
            {
                MessageBox.Show("Tem de selecionar uma linha");
                // ISTO VAI DIZER EXATAMENTE O QUE FALTA
                MessageBox.Show("ERRO DETALHADO2: " + ex.ToString());
            }


        }
        private void DestacarLinhaDeTotal(DataGridView dgv)
        {
            if (dgv.Rows.Count > 0)
            {
                // Obtém a última linha (a linha do total que acabámos de inserir)
                int ultimaLinhaIndex = dgv.Rows.Count - 2;
                DataGridViewRow ultimaLinha = dgv.Rows[ultimaLinhaIndex];

                // Aplica estilo em negrito e altera a cor de fundo (ex: Cinzento Claro)
                ultimaLinha.DefaultCellStyle.Font = new Font(dgv.Font, FontStyle.Bold);
                ultimaLinha.DefaultCellStyle.BackColor = Color.LightGray;

                // Bloqueia a linha para o utilizador não tentar editar o total por engano
                ultimaLinha.ReadOnly = true;
            }
        }
        private void tabPage2_Click(object sender, EventArgs e)
        {
            // Atribuir a string 'l' ao conteúdo (Text) do TextBox 'textBox2'
            if (textBox2.Text == "")
            { textBox2.Text = textBox1.Text;
                if (textBox2.Text == "") 
                { textBox2.Text = "52CNXAMPNZZ"; }
            }
            


            var s = textBox2.Text;

            string sqlCommand = "SELECT a.artigo, a.Descricao AS Descrição,SUM(CASE WHEN ar.Armazem IN ('Z91','Z92','Z93','C00','E00','D00','SPE') THEN ar.StkActual ELSE 0 END) AS Stock_total,  SUM(CASE WHEN ar.Armazem = 'Z91' THEN ar.StkActual ELSE 0 END) AS Linha_1, SUM(CASE WHEN ar.Armazem = 'Z92' THEN ar.StkActual ELSE 0 END) AS Linha_2, SUM(CASE WHEN ar.Armazem = 'Z93' THEN ar.StkActual ELSE 0 END) AS Linha_3,SUM(CASE WHEN ar.Armazem = 'C00' THEN ar.StkActual ELSE 0 END) AS C00,  SUM(CASE WHEN ar.Armazem = 'D00' THEN ar.StkActual ELSE 0 END) AS ArmazemD, SUM(CASE WHEN ar.Armazem = 'E00' THEN ar.StkActual ELSE 0 END) AS ArmazemE,SUM(CASE WHEN ar.Armazem = 'SPE' THEN ar.StkActual ELSE 0 END) AS Armazem_Reservado,SUM(CASE WHEN ar.Armazem = 'ZP0' THEN ar.StkActual ELSE 0 END) AS Armazem_MP FROM  Artigo a LEFT JOIN V_INV_ArtigoArmazemResumido ar ON ar.Artigo = a.Artigo  WHERE a.Artigo like '" + s + "' GROUP BY a.artigo, a.Descricao";
            string connectionString = ConfigurationManager.ConnectionStrings["DatabaseConnectionString"].ConnectionString;

            SqlConnection ds = new SqlConnection(connectionString);



            ds.Open();


            SqlDataAdapter da = new SqlDataAdapter(sqlCommand, ds);
            DataTable d3 = new DataTable();
            da.Fill(d3);
            ds.Close();
            dataGridView3.DataSource = d3;
            foreach (DataGridViewColumn coluna in dataGridView3.Columns)
            {
                coluna.DefaultCellStyle.Format = "N2";
            }



            dataGridView3.Columns[1].Width = 350;

            dataGridView3.RowTemplate.Height = 20;
            dataGridView3.DefaultCellStyle.BackColor = Color.WhiteSmoke;



            
            string sqlCommand1 = "SELECT CabecDoc.TipoDoc, CabecDoc.NumDoc,CabecDoc.Entidade, CabecDoc.nome, Artigo.Artigo, Artigo.Descricao,(LinhasDoc.Quantidade-ISNULL((select QuantTrans from PRIORTHPT.dbo.LinhasDocTrans where LinhasDocTrans.IdLinhasDocOrigem = LinhasDoc.Id ),0)) as Quantidade,  year(CabecDoc.Data) AS 'ano', month(CabecDoc.Data) AS 'Més', day(CabecDoc.Data) AS Dia,   LinhasDoc.DataEntrega, CabecDoc.Data FROM PRIORTHPT.dbo.Artigo Artigo, PRIORTHPT.dbo.CabecDoc CabecDoc, PRIORTHPT.dbo.CabecDocStatus CabecDocStatus, PRIORTHPT.dbo.LinhasDoc LinhasDoc, PRIORTHPT.dbo.LinhasDocStatus LinhasDocStatus WHERE LinhasDocStatus.IdLinhasDoc = LinhasDoc.Id and LinhasDoc.IdCabecDoc = CabecDoc.Id AND LinhasDoc.Artigo = Artigo.Artigo AND CabecDocStatus.IdCabecDoc = CabecDoc.Id AND Artigo.Artigo Like '" + s + "' AND year(CabecDoc.Data)>= 2025 AND CabecDoc.TipoDoc In('VEU','VEE','VEO','VEG','VEX') AND CabecDocStatus.Anulado = 0 AND TratamentoDim<> '1'And LinhasDocStatus.fechado = 0 and LinhasDocStatus.EstadoTrans = 'P' ORDER BY LinhasDoc.DataEntrega desc";
            string connectionString1 = ConfigurationManager.ConnectionStrings["DatabaseConnectionString"].ConnectionString;

            SqlConnection ds1 = new SqlConnection(connectionString1);



            ds1.Open();


            SqlDataAdapter da1 = new SqlDataAdapter(sqlCommand1, ds1);
            DataTable d4 = new DataTable();
            da1.Fill(d4);
            ds1.Close();





            // 1. Calcular a soma da coluna desejada (Substitua "NomeDaColuna" pelo nome real da coluna)
            object resultado = d4.Compute("SUM(Quantidade)", "");
            decimal total = (resultado != DBNull.Value) ? Convert.ToDecimal(resultado) : 0;

            // 2. Criar uma nova linha com a mesma estrutura do SQL
            System.Data.DataRow linhaTotal = d4.NewRow();

            // 3. Preencher a primeira coluna com o texto "TOTAL:" para o utilizador perceber
            // (Substitua 0 pelo índice ou nome da coluna de texto, ex: "NomeDoArtigo")
            linhaTotal[0] = "TOTAL:";

            // 4. Injetar o valor somado na coluna correta
            linhaTotal["Quantidade"] = total;

            // 5. Adicionar a linha de total ao fundo da tabela de dados
            d4.Rows.Add(linhaTotal);

            // 6. Associar o DataTable já com o total ao DataGridView
            dataGridView4.DataSource = d4;

            // 7. [Opcional] Estilizar a linha de total para ficar visualmente destacada
            DestacarLinhaDeTotal(dataGridView4);


            dataGridView4.RowTemplate.Height = 20;
            dataGridView4.DefaultCellStyle.BackColor = Color.WhiteSmoke;



            
            textBox3.Text = (-total + Convert.ToDecimal(d3.Compute("sum(Stock_total)", ""))).ToString("N2");
            AtualizarCorTextBox();
        }

        private void AtualizarCorTextBox()
        {
            if (decimal.TryParse(textBox3.Text, out decimal valor))
            {
                if (valor <= 0)
                {
                    textBox3.ForeColor = Color.Red;
                }
                else
                {
                    textBox3.ForeColor = Color.Black;
                }
            }
            else
            {
                textBox3.ForeColor = Color.Black;
            }
        }



        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            var s = textBox2.Text;
            string sqlCommand = "select top 20 Artigo, Descricao From Artigo where Artigo like '" + s + "%'";
            string connectionString = ConfigurationManager.ConnectionStrings["DatabaseConnectionString"].ConnectionString;
            SqlConnection ds = new SqlConnection(connectionString);



            ds.Open();


            SqlDataAdapter da = new SqlDataAdapter(sqlCommand, ds);
            DataTable dt = new DataTable();
            da.Fill(dt);
            ds.Close();


            dataGridView2.DataSource = dt;

        }

        private void tabPage3_Click(object sender, EventArgs e)
        {
            if (textBox4.Text == "")
            { textBox4.Text = "1"; }
            if (textBox4.Text != "1" && textBox4.Text != "2" && textBox4.Text != "3")
            { textBox4.Text = "1"; }


            var s = textBox4.Text;

            string sqlCommand = @"WITH StockPorArtigo AS (
    SELECT 
        Artigo, 
        SUM(StkActual) AS StkActual
    FROM PRIORTHPT.dbo.V_INV_ArtigoArmazemResumido
    where Armazem IN ('Z91','Z92','Z93','C00','E00','D00','SPE','zp0')
    GROUP BY Artigo
),
EncomendasPendentes AS (
    SELECT 
        ld.Artigo, 
        SUM(ld.Quantidade) AS Qtd_Pendente,
        SUM(ldst.QuantTrans) AS Qtd_trans,
        SUM(ld.PrecoLiquido) AS Preco_Liquido
    FROM PRIORTHPT.dbo.LinhasDoc ld
    INNER JOIN PRIORTHPT.dbo.LinhasDocStatus lds 
        ON lds.IdLinhasDoc = ld.Id
    INNER JOIN PRIORTHPT.dbo.CabecDoc cd 
        ON cd.Id = ld.IdCabecDoc
    INNER JOIN PRIORTHPT.dbo.CabecDocStatus cds 
        ON cds.IdCabecDoc = cd.Id
        left JOIN PRIORTHPT.dbo.LinhasDocTrans ldst 
        ON ldst.IdLinhasDocOrigem = ld.Id
    WHERE cd.Data >= '2026-01-01'
      AND cd.TipoDoc IN ('VEU', 'VEE', 'VEO', 'VEG', 'VEX')
      AND cds.Anulado = 0
      AND lds.Fechado = 0
      AND lds.EstadoTrans = 'P'
    GROUP BY ld.Artigo
)
SELECT 
    a.Artigo, 
    a.Descricao, 
    (ep.Qtd_Pendente-ISNULL(ep.Qtd_trans, 0)) As Qtd_Pendent,
    
    ISNULL(s.StkActual, 0) AS Stock,
    (ISNULL(s.StkActual, 0) - (ep.Qtd_Pendente-ISNULL(ep.Qtd_trans, 0))) AS Qtd_Sobra, 
    ep.Preco_Liquido
FROM PRIORTHPT.dbo.Artigo a
INNER JOIN EncomendasPendentes ep 
    ON ep.Artigo = a.Artigo
LEFT JOIN StockPorArtigo s 
    ON s.Artigo = a.Artigo
WHERE a.CDU_ArmSugProd LIKE '%"

+ s + @"'
  AND a.TratamentoDim<> '1'
ORDER BY a.Artigo ASC;
            ";
            string connectionString = ConfigurationManager.ConnectionStrings["DatabaseConnectionString"].ConnectionString;

            SqlConnection ds = new SqlConnection(connectionString);



            ds.Open();


            SqlDataAdapter da = new SqlDataAdapter(sqlCommand, ds);
            DataTable d4 = new DataTable();
            da.Fill(d4);
            ds.Close();
            if (d4.Rows.Count > 0)
            {
                // Calcular os totais usando o método Compute da DataTable
                decimal totalQtdPendente = Convert.ToDecimal(d4.Compute("SUM(Qtd_Pendent)", string.Empty));
                decimal totalStock = Convert.ToDecimal(d4.Compute("SUM(Stock)", string.Empty));
                decimal totalQtdSobra = Convert.ToDecimal(d4.Compute("SUM(Qtd_Sobra)", string.Empty));
                decimal totalPrecoLiquido = Convert.ToDecimal(d4.Compute("SUM(Preco_Liquido)", string.Empty));

                // Criar e preencher a linha de total
                DataRow rowTotal = d4.NewRow();
                rowTotal["Artigo"] = "TOTAL";
                rowTotal["Descricao"] = $"{d4.Rows.Count} artigos"; // Opcional: mostra o total de linhas
                rowTotal["Qtd_Pendent"] = totalQtdPendente;
                rowTotal["Stock"] = totalStock;
                rowTotal["Qtd_Sobra"] = totalQtdSobra;
                rowTotal["Preco_Liquido"] = totalPrecoLiquido;

                d4.Rows.Add(rowTotal);
            }
            dataGridView5.DataSource = d4;
            foreach (DataGridViewColumn coluna in dataGridView5.Columns)
            {
                coluna.DefaultCellStyle.Format = "N0";

            }
            
                dataGridView5.Columns["Preco_Liquido"].DefaultCellStyle.Format = "C2";
                dataGridView5.Columns[1].Width = 350;

                dataGridView5.RowTemplate.Height = 20;
                dataGridView5.DefaultCellStyle.BackColor = Color.WhiteSmoke;


            }
        private void FormatarGrid1()
        {
            if (dataGridView1.Rows.Count == 0 || dataGridView1.Columns.Count < 4) return;

            // Só aplica formatação numérica/cores quando vens do button6 (k == 3), 
            // para não estragar o código de barras do button1 e button2
            if (k == 3)
            {
                for (int j = 0; j < dataGridView1.Rows.Count; j++)
                {
                    if (dataGridView1.Rows[j].IsNewRow) continue;

                    if (dataGridView1.Rows[j].Cells[3].Value == null || dataGridView1.Rows[j].Cells[3].Value == DBNull.Value)
                    {
                        dataGridView1.Rows[j].Cells[3].Value = 0;
                    }

                    for (int i = 3; i < dataGridView1.Columns.Count; i++)
                    {
                        var cell = dataGridView1.Rows[j].Cells[i];
                        string text = (cell?.Value == null || cell.Value == DBNull.Value) ? string.Empty : cell.Value.ToString();

                        cell.Style.Format = (!string.IsNullOrEmpty(text) && text.Contains(",00")) ? "N0" : "N2";
                    }

                    if (decimal.TryParse(dataGridView1.Rows[j].Cells[3].Value?.ToString(), out decimal valorColuna3))
                    {
                        if (valorColuna3 <= 0)
                        {
                            
                            dataGridView1.Rows[j].Cells[3].Style.BackColor = Color.Yellow;
                        }
                        else
                        {
                            dataGridView1.Rows[j].Cells[3].Style.BackColor = Color.White;
                        }
                    }
                }

                dataGridView1.Columns[1].Width = 350;
                dataGridView1.RowTemplate.Height = 20;
                dataGridView1.DefaultCellStyle.BackColor = Color.LightGray;
            }
        }

        private void FormatarGrid3()
        {
            if (dataGridView3.Rows.Count == 0 || dataGridView3.Columns.Count < 10) return;

            for (int i = 0; i < dataGridView3.RowCount; i++)
            {
                if (dataGridView3.Rows[i].IsNewRow) continue;

                if (decimal.TryParse(dataGridView3.Rows[i].Cells[2].Value?.ToString(), out decimal valorColuna2) && valorColuna2 == 0)
                {
                    dataGridView3.Rows[i].Cells[2].Style.BackColor = Color.Yellow;
                }

                if (decimal.TryParse(dataGridView3.Rows[i].Cells[6].Value?.ToString(), out decimal valorColuna6) && valorColuna6 == 0)
                {
                    dataGridView3.Rows[i].Cells[6].Style.BackColor = Color.Yellow;
                }

                if (decimal.TryParse(dataGridView3.Rows[i].Cells[9].Value?.ToString(), out decimal valorColuna9) && valorColuna9 != 0)
                {
                    dataGridView3.Rows[i].Cells[9].Style.BackColor = Color.Green;
                }
            }
        }

        private void FormatarGrid4()
        {
            if (dataGridView4.Rows.Count == 0 || dataGridView4.Columns.Count < 11) return;

            for (int i = 0; i < dataGridView4.RowCount; i++)
            {
                if (dataGridView4.Rows[i].IsNewRow) continue;

                dataGridView4.Rows[i].Cells[2].Style.BackColor = Color.White;
                dataGridView4.Rows[i].Cells[6].Style.BackColor = Color.White;

                if (DateTime.TryParse(dataGridView4.Rows[i].Cells[10].Value?.ToString(), out DateTime dataCelula))
                {
                    dataGridView4.Rows[i].Cells[10].Style.BackColor = (dataCelula <= DateTime.Today) ? Color.LightCoral : Color.White;
                }
                else
                {
                    dataGridView4.Rows[i].Cells[10].Style.BackColor = Color.White;
                }
            }
        }

        private void FormatarGrid5()
        {
            if (dataGridView5.Rows.Count == 0) return;

            for (int j = 2; j < dataGridView5.ColumnCount; j++)
            {
                for (int i = 0; i < dataGridView5.RowCount; i++)
                {
                    if (dataGridView5.Rows[i].IsNewRow) continue;

                    var cellValue = dataGridView5.Rows[i].Cells[j].Value;
                    if (cellValue != null && cellValue != DBNull.Value && decimal.TryParse(cellValue.ToString(), out decimal valor))
                    {
                        if (valor <= 0)
                        {
                            dataGridView5.Rows[i].Cells[j].Style.ForeColor = Color.Red;
                            dataGridView5.Rows[i].Cells[j].Style.Font = new Font(dataGridView5.Font, FontStyle.Bold);
                        }
                    }
                }
            }
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            try
            {
                l = textBox4.Text.ToString();
                if (l == null || l == "")
                {
                    l = "1"; // Valor padrão caso l seja nulo ou vazio
                }

                var options = new ChromeOptions();

                var service = ChromeDriverService.CreateDefaultService();
                IWebDriver driver = new ChromeDriver(service, options);

                try
                {
                    driver.Manage().Window.Maximize();
                    driver.Navigate().GoToUrl("http://10.0.0.243/gpr/Montagem/l"+l+".php#prettyPhoto[gestaoLinhaProd]/0/");



                }
                catch (Exception ex)
                {
                    // ISTO VAI DIZER EXATAMENTE O QUE FALTA
                    MessageBox.Show("ERRO DETALHADO: " + ex.ToString());
                }



            }
            catch (Exception ex)
            {
                MessageBox.Show("Tem de selecionar uma linha");
                // ISTO VAI DIZER EXATAMENTE O QUE FALTA
                MessageBox.Show("ERRO DETALHADO2: " + ex.ToString());
            }
        }

        private void DataGridView5_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            // Ignorar duplo clique no cabeçalho (RowIndex < 0) e garantir que é na primeira coluna (ColumnIndex == 0)
            if (e.RowIndex >= 0 && e.ColumnIndex == 0)
            {
                var valorCelula = dataGridView5.Rows[e.RowIndex].Cells[0].Value;

                if (valorCelula != null && valorCelula != DBNull.Value)
                {
                    string artigo = valorCelula.ToString();

                    // Ignorar se o utilizador fizer duplo clique na linha de TOTAL
                    if (artigo == "TOTAL") return;

                    textBox2.Text = artigo;
                    Encomendas.SelectedTab = tabPage2;
                    tabPage2_Click(null, null); // Passa os dois parâmetros obrigatórios (sender, e)
                }
            }
        }
    }
}

