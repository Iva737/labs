using System;
using System.Drawing;
using System.Drawing.Text;
using System.IO;
using System.Security.Cryptography;
using System.Windows.Forms;

namespace lab8_2
{

    public class Form1 : Form
    {
        public struct Line // Структура прямой
        {
            public decimal x1;
            public decimal y1;
            public decimal x2;
            public decimal y2;
            public int p1;
            public int p2;
            public Color color;
            public Line(decimal X1, decimal Y1, decimal X2, decimal Y2)
            {
                x1 = X1;
                y1 = Y1;
                x2 = X2;
                y2 = Y2;
                p1 = 0;
                p2 = 0;
                color = Color.White;
            }
            public Line(Point a, Point b, int ia, int ib)
            {
                x1 = a.x;
                y1 = a.y;
                x2 = b.x;
                y2 = b.y;

                p1 = ia;
                p2 = ib;
                color = a.color;
            }
            public Line(string l)
            {
                string[] s = l.Split(' ');
                x1 = Decimal.Parse(s[0]);
                y1 = Decimal.Parse(s[1]);
                x2 = Decimal.Parse(s[2]);
                y2 = Decimal.Parse(s[3]);
                p1 = 0;
                p2 = 0;
                color = Color.White;
            }
        }
        public struct Point // Структура точки
        {
            public decimal x;
            public decimal y;
            public Color color;
            public Point(decimal X, decimal Y)
            {
                x = X;
                y = Y;
                color = Color.White;
            }
            public Point(string l)
            {
                string[] s = l.Split(' ');
                x = Decimal.Parse(s[0]);
                y = Decimal.Parse(s[1]);
                color = Color.White;
            }
        }
        private Point[] A;// точки из файла
        private Line[] A1; // прямые сформированные от A 
        private Line[] B; // прямые из файла
        private Line[] C; // прямые сформированные от A 
        string path = "C:\\Users\\Ghost\\source\\repos\\lab8_2\\lab8_2\\input.txt";
        private readonly Timer _timer;
        static private Int32 HEIGHT = 800; // высота окна
        static private Int32 WIDTH = 800;  // ширина окна
        private double cub = 40; // размер одной 1
        private double divX = 0, divY = 0; //Сдвиг по X Y по размерности cub

        // Для отрисовки
        private Color[] colors; //палитра цветов (возможно разных)



        public Form1()
        {
            this.Text = "lab8_2";
            this.ClientSize = new Size(WIDTH, HEIGHT);
            this.DoubleBuffered = true;

            loadABFromFile(); //загружаем данные из файла
            optionOfAB(); //расчитываем оптимальные параметры графики (для размещения всех объектов в пределах экрана)

            IsParallel(B[0], B[1]);
            A1 = GetLinesOfPoints(A); //множество прямых образованных между точками
            C = AddAB(A1, B); //Объединяем B и прямые образованые от точек
            Int32[,] m = GetMatrixOfParallel(C); //получаем матрицу паралельности объединеных множеств прямых

            int sum = 0;
            int maxSum = 0;
            int indexMaxSum = 0;
            for (int i = 0; i < A1.Length; i++)
            {
                sum = 0;
                for(int j = A1.Length; j<m.GetLength(0); j++)
                {
                    sum += m[i,j];
                }
                if (sum > maxSum)
                {
                    maxSum = sum;
                    indexMaxSum = i;
                }
            }
            if(maxSum>0) //есть ли решения задачи
            {
                for(int i = 0; i<A1.Length; i++)
                {
                    if (m[indexMaxSum,i]==1)
                    {
                        A[A1[i].p1].color = Color.FromArgb(0, 255, 0);
                        A[A1[i].p2].color = Color.FromArgb(0, 255, 0);
                    }
                }
                for (int i = A1.Length; i < m.GetLength(0); i++)
                {
                    if (m[indexMaxSum, i] == 1)
                    {
                        B[i-A1.Length].color = Color.FromArgb(0, 255, 0);
                    }
                }
            }
        }
        private void loadABFromFile()
        {
            using (StreamReader reader = new StreamReader(path)) // поток чтения
            {
                string[] data = reader.ReadLine().Split(' ');
                A = new Point[int.Parse(data[0])];
                B = new Line[int.Parse(data[1])];

                for(int i = 0; i < A.Length; i++)
                {
                    A[i] = new Point(reader.ReadLine());
                }
                for (int i = 0; i < B.Length; i++)
                {
                    B[i] = new Line(reader.ReadLine());
                }
            }
        }
        private bool IsParallel(Line a, Line b)
        {
            decimal dx1 = a.x1 - a.x2;
            decimal dy1 = a.y1 - a.y2;

            decimal dx2 = b.x1 - b.x2;
            decimal dy2 = b.y1 - b.y2;

            // Проверка где выражающие точки прямой равны (тоесть прямая имеет неопределленный коэфициент)
            if ((dx1 == 0 && dy1 == 0) || (dx2 == 0 && dy2 == 0))
                return false;

            // Векторное произведение равно 0, если прямые параллельны
            return dx1 * dy2 == dy1 * dx2;
        }
        private Int32[,] GetMatrixOfParallel(Line[] N)
        {
            int[,] matrix = new int[N.Length,N.Length];
            for(int i = 0; i < N.Length; i++)
            {
                for(int j = i; j < N.Length; j++)
                {
                    if (i==j || IsParallel(N[i], N[j]))
                    {
                        matrix[i, j] = 1;
                        matrix[j, i] = 1;
                    }
                }
            }
            return matrix;
        }
        private Line[] AddAB(Line[] a, Line[] b)
        {
            Line[] c = new Line[a.Length+b.Length];
            for(int i = 0; i < a.Length; i++)
                c[i] = a[i];
            for (int i = 0; i < b.Length; i++)
                c[i+a.Length] = b[i];
            return c;
        }
        private Line[] GetLinesOfPoints(Point[] p) //генерируем возможные прямые из точек
        {
            Line[] lines = new Line[funcN(p.Length)];
            int lastIndex = 0;
            for(int i = 0; i<p.Length; i++)
            {
                for(int j = i+1; j<p.Length; j++)
                {
                    lines[lastIndex] = new Line(p[i], p[j], i, j);
                    lastIndex++;
                }
            }
            return lines;
        }
        private int funcN(int x) // количество возможных комбинаций
        {
            return (x * (x - 1)) / 2;
        }
        private void optionOfAB() // настройка cub и переменных смещения для оптимального отображения на экране
        {
            decimal minX = A[0].x;
            decimal maxX = A[0].x;
            decimal minY = A[0].y;
            decimal maxY = A[0].y;

            for(int i = 0; i < A.Length; i++)
            {
                if (A[i].x < minX) { minX = A[i].x; } else if (A[i].x > maxX) { maxX = A[i].x; }
                if (A[i].y < minY) { minY = A[i].y; } else if (A[i].y > maxY) { maxY = A[i].y; }
            }
            for (int i = 0; i < B.Length; i++)
            {
                if (B[i].x1 < minX) { minX = B[i].x1; } else if (B[i].x1 > maxX) { maxX = B[i].x1; }
                if (B[i].y1 < minY) { minY = B[i].y1; } else if (B[i].y1 > maxY) { maxY = B[i].y1; }
                if (B[i].x2 < minX) { minX = B[i].x2; } else if (B[i].x2 > maxX) { maxX = B[i].x2; }
                if (B[i].y2 < minY) { minY = B[i].y2; } else if (B[i].y2 > maxY) { maxY = B[i].y2; }
            }

            // размеры необходимой области
            double devX = ((double)(maxX - minX));
            double devY = ((double)(maxY - minY));

            if (devX >= devY) // сохранение размера одной единицы в cub
                cub = (ClientSize.Width * 0.8) / devX;
            else
                cub = (ClientSize.Height * 0.8) / devY;

            // расчет смещения по x и y
            divX = -((double)(maxX + minX)) / 2;
            divY = -((double)(maxY + minY)) / 2;
        }
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            //середина экрана
            float mx2 = (float)ClientSize.Width  / 2;
            float my2 = (float)ClientSize.Height / 2;

            //Сглаживание
            //e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            //Очишаем экран
            e.Graphics.Clear(Color.FromArgb(0, 0, 0));

            //рисуем точки как круги
            using (SolidBrush brush = new SolidBrush(Color.FromArgb(0, 0, 0)))
            {
                for(int i = 0; i < A.Length; i++)
                {
                    brush.Color = A[i].color;
                    e.Graphics.FillEllipse(brush, (float)(((double)A[i].x + divX)*cub)-5+mx2, (float)(((double)A[i].y + divY)*cub)-5+my2, 10f, 10f);
                }
            }

            //рисуем линии (прямые)
            using (Pen pen = new Pen(Color.FromArgb(0, 0, 0), 2f))
            {
                for (int i = 0; i < B.Length; i++)
                {
                    pen.Color = B[i].color;
                    e.Graphics.DrawLine(pen, (float)(((double)B[i].x1 + divX) * cub)+mx2, (float)(((double)B[i].y1 + divY) * cub)+my2, (float)(((double)B[i].x2 + divX) * cub)+mx2, (float)(((double)B[i].y2 + divY) * cub)+my2);
                }
            }
        }
    }
}