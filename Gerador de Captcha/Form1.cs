using System;
using System.Drawing;
using System.Windows.Forms;

namespace CaptchaApp
{
    public partial class MainForm : Form
    {
        private string captchaTexto;

        public MainForm()
        {
            ConfigurarInterface();
            GerarNovoCaptcha();
        }

        private void ConfigurarInterface()
        {
            this.Text = "Gerador de CAPTCHA";
            this.Size = new Size(300, 250);

            // Componentes criados programaticamente para o exemplo
            pbCaptcha.Size = new Size(200, 60);
            pbCaptcha.Location = new Point(40, 20);
            pbCaptcha.BorderStyle = BorderStyle.FixedSingle;

            txtEntrada.Location = new Point(40, 90);
            txtEntrada.Size = new Size(200, 25);

            btnValidar.Text = "Validar";
            btnValidar.Location = new Point(40, 130);
            btnValidar.Click += BtnValidar_Click;

            btnAtualizar.Text = "🔄";
            btnAtualizar.Location = new Point(245, 35);
            btnAtualizar.Size = new Size(30, 30);
            btnAtualizar.Click += (s, e) => GerarNovoCaptcha();

            this.Controls.Add(pbCaptcha);
            this.Controls.Add(txtEntrada);
            this.Controls.Add(btnValidar);
            this.Controls.Add(btnAtualizar);
        }

        private void GerarNovoCaptcha()
        {
            Random rand = new Random();
            // Gera 6 caracteres aleatórios (letras e números)
            const string caracteres = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            char[] resultado = new char[6];
            for (int i = 0; i < 6; i++)
                resultado[i] = caracteres[rand.Next(caracteres.Length)];

            captchaTexto = new string(resultado);
            CriarImagemCaptcha(captchaTexto);
        }

        private void CriarImagemCaptcha(string texto)
        {
            Bitmap bmp = new Bitmap(pbCaptcha.Width, pbCaptcha.Height);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                Random rand = new Random();
                g.Clear(Color.White);

                // Adiciona ruído (linhas aleatórias)
                for (int i = 0; i < 10; i++)
                {
                    Pen pen = new Pen(Color.FromArgb(rand.Next(200), rand.Next(200), rand.Next(200)), 1);
                    g.DrawLine(pen, rand.Next(bmp.Width), rand.Next(bmp.Height), rand.Next(bmp.Width), rand.Next(bmp.Height));
                }

                // Desenha o texto com distorção leve
                Font font = new Font("Arial", 22, FontStyle.Bold | FontStyle.Italic);
                g.DrawString(texto, font, Brushes.DarkBlue, new PointF(10, 10));
            }
            pbCaptcha.Image = bmp;
        }

        private void BtnValidar_Click(object sender, EventArgs e)
        {
            if (txtEntrada.Text.Trim().ToUpper() == captchaTexto)
            {
                MessageBox.Show("Sucesso! Você não é um robô.", "Verificação", MessageBoxButtons.OK, MessageBoxIcon.Information);
                GerarNovoCaptcha(); // Gera um novo após o acerto
                txtEntrada.Clear();
            }
            else
            {
                MessageBox.Show("Código incorreto. Tente novamente.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                GerarNovoCaptcha(); // Opcional: trocar ao errar para aumentar segurança
                txtEntrada.Clear();
            }
        }

        // Membros da UI
        private PictureBox pbCaptcha = new PictureBox();
        private TextBox txtEntrada = new TextBox();
        private Button btnValidar = new Button();
        private Button btnAtualizar = new Button();
    }
}