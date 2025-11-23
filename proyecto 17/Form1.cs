using System;
using System.Drawing;
using System.Windows.Forms;
using System.Timers;

namespace proyecto17
{
    public partial class Form1 : Form
    {
        // Constantes del juego
        private const int ANCHO_CAMP = 800;
        private const int ALTO_CAMP = 500;
        private const int ANCHO_PALA = 15;
        private const int ALTO_PALA = 100;
        private const int DIAMETRO_PELOTA = 20;
        private const int VELOCIDAD_PELOTA = 5;
        private const int VELOCIDAD_PALA = 8;

        // Elementos del juego
        private PictureBox pelota;
        private PictureBox palaJugador1;
        private PictureBox palaJugador2;
        private Label marcadorJugador1;
        private Label marcadorJugador2;
        private Label lblTitulo;
        private Label lblControles;
        private Button btnIniciar;
        private Button btnPausar;
        private Button btnReiniciar;

        // Variables del juego
        private int velocidadPelotaX = VELOCIDAD_PELOTA;
        private int velocidadPelotaY = VELOCIDAD_PELOTA;
        private int puntuacionJugador1 = 0;
        private int puntuacionJugador2 = 0;
        private bool juegoEnCurso = false;
        private bool juegoPausado = false;

        // Timer para el game loop
        private System.Windows.Forms.Timer gameTimer;

        public Form1()
        {
            InitializeCustomComponents();
            InicializarTimer();
        }

        private void InitializeCustomComponents()
        {
            // Configurar el formulario
            this.Text = "🏓 PING PONG GAME";
            this.Size = new Size(ANCHO_CAMP + 40, ALTO_CAMP + 150);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.Black;
            this.DoubleBuffered = true;
            this.KeyPreview = true;
            this.KeyDown += Form1_KeyDown;

            // Título
            lblTitulo = new Label();
            lblTitulo.Text = "🏓 PING PONG GAME";
            lblTitulo.Font = new Font("Arial", 20, FontStyle.Bold);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.AutoSize = true;
            lblTitulo.Location = new Point(ANCHO_CAMP / 2 - 150, 10);
            this.Controls.Add(lblTitulo);

            // Marcador Jugador 1 (Izquierda)
            marcadorJugador1 = new Label();
            marcadorJugador1.Text = "0";
            marcadorJugador1.Font = new Font("Arial", 24, FontStyle.Bold);
            marcadorJugador1.ForeColor = Color.Cyan;
            marcadorJugador1.AutoSize = true;
            marcadorJugador1.Location = new Point(ANCHO_CAMP / 2 - 80, 15);
            this.Controls.Add(marcadorJugador1);

            // Marcador Jugador 2 (Derecha)
            marcadorJugador2 = new Label();
            marcadorJugador2.Text = "0";
            marcadorJugador2.Font = new Font("Arial", 24, FontStyle.Bold);
            marcadorJugador2.ForeColor = Color.Yellow;
            marcadorJugador2.AutoSize = true;
            marcadorJugador2.Location = new Point(ANCHO_CAMP / 2 + 50, 15);
            this.Controls.Add(marcadorJugador2);

            // Línea central
            var lineaCentral = new Panel();
            lineaCentral.Size = new Size(2, ALTO_CAMP);
            lineaCentral.Location = new Point(ANCHO_CAMP / 2, 60);
            lineaCentral.BackColor = Color.White;
            this.Controls.Add(lineaCentral);

            // Pala Jugador 1 (Izquierda)
            palaJugador1 = new PictureBox();
            palaJugador1.Size = new Size(ANCHO_PALA, ALTO_PALA);
            palaJugador1.Location = new Point(20, ALTO_CAMP / 2 - ALTO_PALA / 2 + 60);
            palaJugador1.BackColor = Color.Cyan;
            this.Controls.Add(palaJugador1);

            // Pala Jugador 2 (Derecha)
            palaJugador2 = new PictureBox();
            palaJugador2.Size = new Size(ANCHO_PALA, ALTO_PALA);
            palaJugador2.Location = new Point(ANCHO_CAMP - ANCHO_PALA - 20, ALTO_CAMP / 2 - ALTO_PALA / 2 + 60);
            palaJugador2.BackColor = Color.Yellow;
            this.Controls.Add(palaJugador2);

            // Pelota
            pelota = new PictureBox();
            pelota.Size = new Size(DIAMETRO_PELOTA, DIAMETRO_PELOTA);
            pelota.Location = new Point(ANCHO_CAMP / 2 - DIAMETRO_PELOTA / 2, ALTO_CAMP / 2 - DIAMETRO_PELOTA / 2 + 60);
            pelota.BackColor = Color.White;
            pelota.SizeMode = PictureBoxSizeMode.StretchImage;
            this.Controls.Add(pelota);

            // Botón Iniciar
            btnIniciar = new Button();
            btnIniciar.Text = "🎮 INICIAR JUEGO";
            btnIniciar.Size = new Size(120, 40);
            btnIniciar.Location = new Point(ANCHO_CAMP / 2 - 180, ALTO_CAMP + 80);
            btnIniciar.BackColor = Color.Green;
            btnIniciar.ForeColor = Color.White;
            btnIniciar.Font = new Font("Arial", 10, FontStyle.Bold);
            btnIniciar.Click += BtnIniciar_Click;
            this.Controls.Add(btnIniciar);

            // Botón Pausar
            btnPausar = new Button();
            btnPausar.Text = "⏸️ PAUSAR";
            btnPausar.Size = new Size(100, 40);
            btnPausar.Location = new Point(ANCHO_CAMP / 2 - 50, ALTO_CAMP + 80);
            btnPausar.BackColor = Color.Orange;
            btnPausar.ForeColor = Color.White;
            btnPausar.Font = new Font("Arial", 10, FontStyle.Bold);
            btnPausar.Click += BtnPausar_Click;
            this.Controls.Add(btnPausar);

            // Botón Reiniciar
            btnReiniciar = new Button();
            btnReiniciar.Text = "🔄 REINICIAR";
            btnReiniciar.Size = new Size(120, 40);
            btnReiniciar.Location = new Point(ANCHO_CAMP / 2 + 70, ALTO_CAMP + 80);
            btnReiniciar.BackColor = Color.Red;
            btnReiniciar.ForeColor = Color.White;
            btnReiniciar.Font = new Font("Arial", 10, FontStyle.Bold);
            btnReiniciar.Click += BtnReiniciar_Click;
            this.Controls.Add(btnReiniciar);

            // Controles
            lblControles = new Label();
            lblControles.Text = "CONTROLES:\nJugador 1 (W/S) - Jugador 2 (↑/↓)";
            lblControles.Font = new Font("Arial", 10, FontStyle.Bold);
            lblControles.ForeColor = Color.LightGreen;
            lblControles.AutoSize = true;
            lblControles.Location = new Point(ANCHO_CAMP / 2 - 120, ALTO_CAMP + 40);
            this.Controls.Add(lblControles);

            // Dibujar bordes del campo
            DibujarBordesCampo();
        }

        private void DibujarBordesCampo()
        {
            // Borde superior
            var bordeSuperior = new Panel();
            bordeSuperior.Size = new Size(ANCHO_CAMP, 2);
            bordeSuperior.Location = new Point(20, 60);
            bordeSuperior.BackColor = Color.White;
            this.Controls.Add(bordeSuperior);

            // Borde inferior
            var bordeInferior = new Panel();
            bordeInferior.Size = new Size(ANCHO_CAMP, 2);
            bordeInferior.Location = new Point(20, ALTO_CAMP + 60);
            bordeInferior.BackColor = Color.White;
            this.Controls.Add(bordeInferior);
        }

        private void InicializarTimer()
        {
            gameTimer = new System.Windows.Forms.Timer();
            gameTimer.Interval = 16; // ≈ 60 FPS
            gameTimer.Tick += GameTimer_Tick;
        }

        private void GameTimer_Tick(object sender, EventArgs e)
        {
            if (!juegoEnCurso || juegoPausado) return;

            MoverPelota();
            MoverPalas();
            VerificarColisiones();
            VerificarPunto();
        }

        private void MoverPelota()
        {
            // Mover la pelota
            pelota.Left += velocidadPelotaX;
            pelota.Top += velocidadPelotaY;
        }

        private void MoverPalas()
        {
            // Movimiento automático simple para la pala del jugador 2 (CPU)
            if (pelota.Top + DIAMETRO_PELOTA / 2 < palaJugador2.Top + ALTO_PALA / 2)
            {
                palaJugador2.Top = Math.Max(60, palaJugador2.Top - VELOCIDAD_PALA);
            }
            else if (pelota.Top + DIAMETRO_PELOTA / 2 > palaJugador2.Top + ALTO_PALA / 2)
            {
                palaJugador2.Top = Math.Min(ALTO_CAMP + 60 - ALTO_PALA, palaJugador2.Top + VELOCIDAD_PALA);
            }
        }

        private void VerificarColisiones()
        {
            // Colisión con bordes superior e inferior
            if (pelota.Top <= 60 || pelota.Top >= ALTO_CAMP + 60 - DIAMETRO_PELOTA)
            {
                velocidadPelotaY = -velocidadPelotaY;
                ReproducirSonido("rebote");
            }

            // Colisión con pala izquierda (Jugador 1)
            if (pelota.Left <= palaJugador1.Left + ANCHO_PALA &&
                pelota.Left >= palaJugador1.Left &&
                pelota.Top + DIAMETRO_PELOTA >= palaJugador1.Top &&
                pelota.Top <= palaJugador1.Top + ALTO_PALA)
            {
                velocidadPelotaX = Math.Abs(velocidadPelotaX); // Asegurar que vaya hacia la derecha

                // Añadir efecto según dónde golpee la pala
                int centroPala = palaJugador1.Top + ALTO_PALA / 2;
                int centroPelota = pelota.Top + DIAMETRO_PELOTA / 2;
                int diferencia = centroPelota - centroPala;

                velocidadPelotaY = diferencia / 5; // Efecto de ángulo
                ReproducirSonido("golpe");
            }

            // Colisión con pala derecha (Jugador 2)
            if (pelota.Left + DIAMETRO_PELOTA >= palaJugador2.Left &&
                pelota.Left <= palaJugador2.Left + ANCHO_PALA &&
                pelota.Top + DIAMETRO_PELOTA >= palaJugador2.Top &&
                pelota.Top <= palaJugador2.Top + ALTO_PALA)
            {
                velocidadPelotaX = -Math.Abs(velocidadPelotaX); // Asegurar que vaya hacia la izquierda

                // Añadir efecto según dónde golpee la pala
                int centroPala = palaJugador2.Top + ALTO_PALA / 2;
                int centroPelota = pelota.Top + DIAMETRO_PELOTA / 2;
                int diferencia = centroPelota - centroPala;

                velocidadPelotaY = diferencia / 5; // Efecto de ángulo
                ReproducirSonido("golpe");
            }
        }

        private void VerificarPunto()
        {
            // Punto para Jugador 2 (la pelota sale por la izquierda)
            if (pelota.Left <= 0)
            {
                puntuacionJugador2++;
                ActualizarMarcador();
                ResetearPelota();
                ReproducirSonido("punto");
            }

            // Punto para Jugador 1 (la pelota sale por la derecha)
            if (pelota.Left >= ANCHO_CAMP - DIAMETRO_PELOTA)
            {
                puntuacionJugador1++;
                ActualizarMarcador();
                ResetearPelota();
                ReproducirSonido("punto");
            }
        }

        private void ResetearPelota()
        {
            pelota.Left = ANCHO_CAMP / 2 - DIAMETRO_PELOTA / 2;
            pelota.Top = ALTO_CAMP / 2 - DIAMETRO_PELOTA / 2 + 60;

            // Dirección aleatoria al inicio
            Random rnd = new Random();
            velocidadPelotaX = (rnd.Next(2) == 0 ? 1 : -1) * VELOCIDAD_PELOTA;
            velocidadPelotaY = (rnd.Next(2) == 0 ? 1 : -1) * VELOCIDAD_PELOTA / 2;

            // Pequeña pausa antes de reiniciar
            juegoEnCurso = false;
            System.Threading.Thread.Sleep(1000);
            juegoEnCurso = true;
        }

        private void ActualizarMarcador()
        {
            marcadorJugador1.Text = puntuacionJugador1.ToString();
            marcadorJugador2.Text = puntuacionJugador2.ToString();

            // Verificar si alguien ganó
            if (puntuacionJugador1 >= 5 || puntuacionJugador2 >= 5)
            {
                juegoEnCurso = false;
                gameTimer.Stop();

                string ganador = puntuacionJugador1 >= 5 ? "Jugador 1" : "Jugador 2";
                MessageBox.Show($"🎉 {ganador} GANA!\n\nPuntuación final:\nJugador 1: {puntuacionJugador1}\nJugador 2: {puntuacionJugador2}",
                              "¡JUEGO TERMINADO!", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void ReproducirSonido(string tipo)
        {
            // En una aplicación real, aquí iría código para reproducir sonidos
            // Por simplicidad, solo mostramos un mensaje en consola
            Console.Beep(tipo == "golpe" ? 800 : 500, 100);
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (!juegoEnCurso || juegoPausado) return;

            // Controles Jugador 1 (W/S)
            if (e.KeyCode == Keys.W && palaJugador1.Top > 60)
            {
                palaJugador1.Top -= VELOCIDAD_PALA;
            }
            else if (e.KeyCode == Keys.S && palaJugador1.Top < ALTO_CAMP + 60 - ALTO_PALA)
            {
                palaJugador1.Top += VELOCIDAD_PALA;
            }

            // Controles Jugador 2 (Flechas) - Para modo dos jugadores
            if (e.KeyCode == Keys.Up && palaJugador2.Top > 60)
            {
                palaJugador2.Top -= VELOCIDAD_PALA;
            }
            else if (e.KeyCode == Keys.Down && palaJugador2.Top < ALTO_CAMP + 60 - ALTO_PALA)
            {
                palaJugador2.Top += VELOCIDAD_PALA;
            }
        }

        private void BtnIniciar_Click(object sender, EventArgs e)
        {
            if (!juegoEnCurso)
            {
                juegoEnCurso = true;
                juegoPausado = false;
                gameTimer.Start();
                btnIniciar.Enabled = false;
                btnIniciar.Text = "🎮 EN CURSO...";
            }
        }

        private void BtnPausar_Click(object sender, EventArgs e)
        {
            if (juegoEnCurso)
            {
                juegoPausado = !juegoPausado;
                btnPausar.Text = juegoPausado ? "▶️ REANUDAR" : "⏸️ PAUSAR";
                btnPausar.BackColor = juegoPausado ? Color.Green : Color.Orange;
            }
        }

        private void BtnReiniciar_Click(object sender, EventArgs e)
        {
            juegoEnCurso = false;
            juegoPausado = false;
            gameTimer.Stop();

            puntuacionJugador1 = 0;
            puntuacionJugador2 = 0;
            ActualizarMarcador();

            ResetearPelota();

            btnIniciar.Enabled = true;
            btnIniciar.Text = "🎮 INICIAR JUEGO";
            btnPausar.Text = "⏸️ PAUSAR";
            btnPausar.BackColor = Color.Orange;
        }

        /// <summary>
        /// Punto de entrada principal para la aplicación.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1());
        }
    }
}