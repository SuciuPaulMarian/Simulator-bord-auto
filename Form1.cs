using System;
using System.Drawing;
using System.Windows.Forms;

namespace Lucrarea_8
{
    public partial class Form1 : Form
    {
        InstrumentBord vitezometru;
        InstrumentBord turometru;
        InstrumentBord rezervor;
        System.Windows.Forms.Timer t = new System.Windows.Forms.Timer();
        System.Random n;

        double viteza = 0;
        double rpm = 0;
        double combustibil = 100;
        bool acceleratie = false;

        public Form1()
        {
            InitializeComponent();
            this.Width = 850;
            this.Height = 350;
            this.BackColor = Color.FromArgb(25, 25, 25);
            this.DoubleBuffered = true;
            this.KeyPreview = true;

            n = new System.Random();

            this.KeyDown += Form1_KeyDown;
            this.KeyUp += Form1_KeyUp;
            this.Paint += Form1_Paint;

            turometru = new InstrumentBord(200, 150, 110, 0, 8000, 1000, 500, "RPM", Color.Red);
            vitezometru = new InstrumentBord(500, 150, 110, 0, 240, 40, 10, "km/h", Color.White);
            rezervor = new InstrumentBord(730, 150, 60, 0, 100, 25, 12.5, "Litri", Color.White, true);

            t.Interval = 50;
            t.Tick += T_Tick;
            t.Start();
        }

        private void Form1_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.W) acceleratie = true;
        }

        private void Form1_KeyUp(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.W) acceleratie = false;
        }

        private void T_Tick(object? sender, EventArgs e)
        {
            if (acceleratie && combustibil > 0)
            {
                if (viteza < 70)
                {
                    viteza += 0.6;
                }
                else
                {
                    viteza = 70 + n.NextDouble() * 2;
                }

                if (rpm < 2300)
                {
                    rpm += 100;
                }
                else
                {
                    rpm = 2300 + (n.NextDouble() - 0.1) * 10;
                }

                combustibil -= 0.15;
            }
            else
            {
                viteza -= 0.4;
                rpm -= 150;
            }

            if (combustibil <= 0)
            {
                combustibil = 0;
                viteza -= 0.8;
                rpm -= 300;
            }

            if (viteza < 0) viteza = 0;
            if (rpm < 0) rpm = 0;

            vitezometru.set_val(viteza);
            turometru.set_val(rpm);
            rezervor.set_val(combustibil);

            this.Invalidate();
        }

        private void Form1_Paint(object? sender, PaintEventArgs e)
        {
            turometru.draw(e.Graphics);
            vitezometru.draw(e.Graphics);
            rezervor.draw(e.Graphics);
        }
    }

    public class InstrumentBord
    {
        int cx, cy, r;
        double min_v, max_v, crt_v, pas_text, pasM;
        string um;
        Color c_tem;
        bool ZonaR;

        Font f_mare = new Font("Arial", 16, FontStyle.Bold);
        Font f_mic = new Font("Arial", 8, FontStyle.Bold);
        Font f_cifre = new Font("Arial", 9, FontStyle.Bold);

        public InstrumentBord(int x, int y, int raza, double min, double max, double pasText, double pasMic, string unit, Color cul, bool redZone = false)
        {
            cx = x; cy = y; r = raza; min_v = min; max_v = max; pas_text = pasText; pasM = pasMic; um = unit; c_tem = cul; crt_v = min; ZonaR = redZone;
        }

        public void set_val(double val)
        {
            crt_v = val;
            if (crt_v < min_v) crt_v = min_v;
            if (crt_v > max_v) crt_v = max_v;
        }

        public void draw(Graphics g)
        {
            Pen creion_arc = new Pen(Color.FromArgb(100, 100, 100), 3);
            g.DrawArc(creion_arc, cx - r, cy - r, 2 * r, 2 * r, 135, 270);

            if (ZonaR)
            {
                Pen creion_rosu = new Pen(Color.Red, 4);
                g.DrawArc(creion_rosu, cx - r, cy - r, 2 * r, 2 * r, 135, 67.5f);
            }

            double nr_crt = min_v;
            while (nr_crt <= max_v)
            {
                double rap_grad = (nr_crt - min_v) / (max_v - min_v);
                double unghi_deg = 135 + rap_grad * 270;
                double unghi_rad = unghi_deg * Math.PI / 180;

                bool linie_princ = Math.Abs((nr_crt % pas_text)) < 0.01;

                int L_linie = linie_princ ? 12 : 6;
                int w_linie = linie_princ ? 2 : 1;

                int x1 = (int)(cx + (r - L_linie) * Math.Cos(unghi_rad));
                int y1 = (int)(cy + (r - L_linie) * Math.Sin(unghi_rad));
                int x2 = (int)(cx + r * Math.Cos(unghi_rad));
                int y2 = (int)(cy + r * Math.Sin(unghi_rad));

                Pen creion_alb = new Pen(Color.White, w_linie);
                g.DrawLine(creion_alb, x1, y1, x2, y2);

                if (linie_princ)
                {
                    int tx = (int)(cx + (r - 26) * Math.Cos(unghi_rad));
                    int ty = (int)(cy + (r - 26) * Math.Sin(unghi_rad));

                    string txt_nr = nr_crt.ToString();
                    if (max_v >= 1000) txt_nr = (nr_crt / 1000).ToString();

                    SizeF dim_t = g.MeasureString(txt_nr, f_cifre);
                    SolidBrush pensula_alba = new SolidBrush(Color.White);
                    g.DrawString(txt_nr, f_cifre, pensula_alba, tx - dim_t.Width / 2, ty - dim_t.Height / 2);
                }

                nr_crt += pasM;
            }

            double rap_ac = (crt_v - min_v) / (max_v - min_v);
            double u_ac_deg = 135 + rap_ac * 270;
            double u_ac_rad = u_ac_deg * Math.PI / 180;
            int ax = (int)(cx + (r - 18) * Math.Cos(u_ac_rad));
            int ay = (int)(cy + (r - 18) * Math.Sin(u_ac_rad));

            Color cul_ac = c_tem;
            if (um == "km/h") cul_ac = Color.Red;

            Pen creion_ac = new Pen(cul_ac, 3);
            g.DrawLine(creion_ac, cx, cy, ax, ay);

            SolidBrush pensula_alba_centru = new SolidBrush(Color.White);
            g.FillEllipse(pensula_alba_centru, cx - 6, cy - 6, 12, 12);

            string val_s = Math.Round(crt_v).ToString();
            SizeF dim_v = g.MeasureString(val_s, f_mare);
            g.DrawString(val_s, f_mare, pensula_alba_centru, cx - dim_v.Width / 2, cy + 25);

            SizeF dim_um = g.MeasureString(um, f_mic);
            SolidBrush pensula_gri = new SolidBrush(Color.DarkGray);
            g.DrawString(um, f_mic, pensula_gri, cx - dim_um.Width / 2, cy + 45);
        }
    }
}
