using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace lab8_1
{
    public class Form1 : Form
    {
        private readonly Timer _timer;
        static private Int32 HEIGHT = 700; // высота окна
        static private Int32 WIDTH = 700;  // ширина окна
        static private string path = "C:\\Users\\Ghost\\source\\repos\\lab8_1\\lab8_1\\potate.obj";
        static private float fov1 = 1f;   // масштаб
        static private double scale = 1f;   // размер фигуры
        static private double XDiv = 0f, YDiv = -1.5f, ZDiv = 3f; // смещение фигуры
        static private double camera_x = 0f, camera_y = 2f, camera_z = 5f;


        // Массив рёбер: каждая строка — [x1, y1, z1, x2, y2, z2]
        private double[,] lines;

        // Углы вращения объекта (в радианах)
        private double angleX = 0, angleY = 0, angleZ = 0;

        private readonly Random rnd;
        private int _ticksPassed = 0;
        private const int TicksPerRegen = 70;

        public Form1()
        {
            this.rnd = new Random();
            this.Text = "Ыыых хыхыххыхы";
            this.ClientSize = new Size(WIDTH, HEIGHT);
            this.DoubleBuffered = true;

            InitGrid(); // Заполняем массив рёбер

            _timer = new Timer { Interval = 16 }; // ~60 FPS
            _timer.Tick += OnTimerTick;
            _timer.Start();
        }





        private void InitObject()
        {
            if (!System.IO.File.Exists(path))
            {
                MessageBox.Show("Файл не найден: " + path);
                return;
            }

            string[] rawLines = System.IO.File.ReadAllLines(path);

            // 1. Сначала считаем количество непустых строк, чтобы выделить точный размер массива
            int validCount = 0;
            for (int i = 0; i < rawLines.Length; i++)
            {
                if (!string.IsNullOrWhiteSpace(rawLines[i]))
                    validCount++;
            }

            lines = new double[validCount, 6];

            // 2. Парсим координаты каждой строки в массив lines
            int rowIndex = 0;
            char[] separators = new char[] { ' ', '\t' };

            for (int i = 0; i < rawLines.Length; i++)
            {
                string line = rawLines[i].Trim();
                if (string.IsNullOrEmpty(line)) continue;

                // RemoveEmptyEntries игнорирует лишние пробелы, если они встретятся между числами
                string[] parts = line.Split(separators, StringSplitOptions.RemoveEmptyEntries);

                if (parts.Length < 6) continue;

                for (int j = 0; j < 6; j++)
                {
                    // Заменяем запятую на точку, чтобы корректно читались числа вида "1.5" и "1,5"
                    string normalized = parts[j].Replace(',', '.');
                    lines[rowIndex, j] = double.Parse(normalized, System.Globalization.CultureInfo.InvariantCulture)*scale;
                    
                }
                for(int j = 0; j<2; j++)
                {
                    lines[rowIndex, 0 + 3*j] += XDiv;
                    lines[rowIndex, 1 + 3*j] += YDiv;
                    lines[rowIndex, 2 + 3*j] += ZDiv;
                }

                rowIndex++;
            }
        }
        private void InitPotate()
        {
            int latSteps = 30;        // количество колец по вертикали (широта)
            int lonSteps = 48;        // количество сегментов по кругу (долгота)
            double baseRadius = 1.8;  // средний радиус объекта
            double bumpiness = 0.2;  // сила искажения (0.20 — планета, 0.45 — картошка)
                                    

            // 1. Генерируем 10 случайных 3D-волн, чтобы рельеф был плавным и без швов на стыках
            int waveCount = 7;
            double[,] waves = new double[waveCount, 6]; // [vx, vy, vz, freq, phase, amp]

            for (int w = 0; w < waveCount; w++)
            {
                double freq = 1.5 + this.rnd.NextDouble() * (3.8 - 1.5);
                double vx = this.rnd.NextDouble() * 2.0 - 1.0;
                double vy = this.rnd.NextDouble() * 2.0 - 1.0;
                double vz = this.rnd.NextDouble() * 2.0 - 1.0;

                double len = Math.Sqrt(vx * vx + vy * vy + vz * vz);
                if (len < 1e-6) len = 1.0;

                waves[w, 0] = vx / len;
                waves[w, 1] = vy / len;
                waves[w, 2] = vz / len;
                waves[w, 3] = freq;
                waves[w, 4] = this.rnd.NextDouble() * 2.0 * Math.PI;
                waves[w, 5] = (0.3 + this.rnd.NextDouble() * 0.7) / freq;
            }

            // 2. Вычисляем 3D-координаты всех вершин сетки: grid[широта, долгота, x/y/z]
            double[,,] grid = new double[latSteps + 1, lonSteps, 3];

            for (int i = 0; i <= latSteps; i++)
            {
                double theta = Math.PI * i / latSteps; // от 0 до Pi
                double sinTheta = Math.Sin(theta);
                double cosTheta = Math.Cos(theta);

                for (int j = 0; j < lonSteps; j++)
                {
                    double phi = 2.0 * Math.PI * j / lonSteps; // от 0 до 2*Pi

                    // Единичный вектор на сфере
                    double nx = sinTheta * Math.Cos(phi);
                    double ny = cosTheta;
                    double nz = sinTheta * Math.Sin(phi);

                    // Суммируем отклонение радиуса по всем волнам
                    double noise = 0.0;
                    for (int w = 0; w < waveCount; w++)
                    {
                        double dot = nx * waves[w, 0] + ny * waves[w, 1] + nz * waves[w, 2];
                        noise += Math.Sin(dot * waves[w, 3] * Math.PI + waves[w, 4]) * waves[w, 5];
                    }

                    double r = baseRadius + noise * bumpiness;

                    grid[i, j, 0] = nx * r;
                    grid[i, j, 1] = ny * r;
                    grid[i, j, 2] = nz * r;
                }
            }

            // 3. Точно подсчитываем количество рёбер и выделяем массив lines без List<T>
            // Меридианы: latSteps * lonSteps
            // Параллели: (latSteps - 1) * lonSteps
            // Диагонали: (latSteps - 2) * lonSteps
            int totalEdges = (3 * latSteps - 3) * lonSteps;
            lines = new double[totalEdges, 6];

            int edgeIndex = 0;

            for (int i = 0; i < latSteps; i++)
            {
                for (int j = 0; j < lonSteps; j++)
                {
                    int jNext = (j + 1) % lonSteps;

                    // Вертикальное ребро (меридиан)
                    AddEdge(ref edgeIndex,
                        grid[i, j, 0], grid[i, j, 1], grid[i, j, 2],
                        grid[i + 1, j, 0], grid[i + 1, j, 1], grid[i + 1, j, 2]);

                    // Горизонтальное ребро (параллель, кроме самого северного полюса)
                    if (i > 0)
                    {
                        AddEdge(ref edgeIndex,
                            grid[i, j, 0], grid[i, j, 1], grid[i, j, 2],
                            grid[i, jNext, 0], grid[i, jNext, 1], grid[i, jNext, 2]);
                    }

                    // Диагональное ребро (треугольная сетка)
                    if (i > 0 && i < latSteps - 1)
                    {
                        AddEdge(ref edgeIndex,
                            grid[i, j, 0], grid[i, j, 1], grid[i, j, 2],
                            grid[i + 1, jNext, 0], grid[i + 1, jNext, 1], grid[i + 1, jNext, 2]);
                    }
                }
            }
        }

        private void genNewGrid()
        {

        }
        private void InitGrid()
        {
            int rows = 640;             // количество горизонтальных рядов
            int cols = 80;             // количество вершин в каждом ряду
            double step = 0.2;        // длина стороны равностороннего треугольника (в проекции XZ)
            double heightScale = 0.6;  // амплитуда высоты холмов

            // Случайные фазы и частоты волн, чтобы при каждом вызове рельеф был разным
            double phase1 = 0.1 * 2.0 * Math.PI;
            double phase2 = 0.1 * 2.0 * Math.PI;
            double freq1 = 1.2 + 0.1 * 1.3;
            double freq2 = 1.2 + 0.1 * 1.3;

            // Шаг по оси Z равен высоте равностороннего треугольника: step * sqrt(3) / 2
            double rowStepZ = step * Math.Sqrt(3.0) / 2.0;

            // Центрируем всю поверхность относительно (0, 0, 0) для удобного вращения
            double totalWidth = (cols - 1) * step + step * 0.5;
            double totalDepth = (rows - 1) * rowStepZ;
            double offsetX = -totalWidth / 2.0;
            double offsetZ = -totalDepth / 2.0;

            // 1. Вычисляем координаты всех вершин сетки: grid[ряд, столбец, x/y/z]
            double[,,] grid = new double[rows, cols, 3];

            for (int r = 0; r < rows; r++)
            {
                // Сдвигаем каждый нечётный ряд на полшага по X, чтобы получились равносторонние треугольники
                double staggerX = (r % 2 == 1) ? (step * 0.5) : 0.0;
                double z = offsetZ + r * rowStepZ;

                for (int c = 0; c < cols; c++)
                {
                    double x = offsetX + c * step + staggerX;

                    // Плавный случайный рельеф на базе sin и cos
                    double y = (
                        Math.Sin(x * freq1 + phase1) * Math.Cos(z * freq2 + phase2) +
                        0.5 * Math.Sin((x + z) * freq1 - phase2)
                    ) * heightScale;

                    grid[r, c, 0] = x;
                    grid[r, c, 1] = y;
                    grid[r, c, 2] = z;
                }
            }

            // 2. Выделяем точный размер массива lines без List<T>:
            // Горизонтальных рёбер: rows * (cols - 1)
            // Межрядовых рёбер: (rows - 1) * 2 * (cols - 1)
            int totalEdges = rows * (cols - 1) + (rows - 1) * 2 * (cols - 1);
            lines = new double[totalEdges, 6];

            int edgeIndex = 0;

            // 3. Записываем рёбра строго в порядке:
            // [горизонтальный ряд r] -> [межрядовые рёбра между r и r+1] -> [горизонтальный ряд r+1] ...
            for (int r = 0; r < rows; r++)
            {
                // Горизонтальная линия из рёбер текущего ряда
                for (int c = 0; c < cols - 1; c++)
                {
                    AddEdge(ref edgeIndex,
                        grid[r, c, 0], grid[r, c, 1], grid[r, c, 2],
                        grid[r, c + 1, 0], grid[r, c + 1, 1], grid[r, c + 1, 2]);
                }

                // Межрядовые рёбра между рядом r и рядом r + 1 (кроме самого последнего ряда)
                if (r < rows - 1)
                {
                    for (int c = 0; c < cols - 1; c++)
                    {
                        if (r % 2 == 0)
                        {
                            // Чётный ряд сдвинут левее относительно нечётного:
                            // (r, c) -> (r+1, c) и (r+1, c) -> (r, c+1)
                            AddEdge(ref edgeIndex,
                                grid[r, c, 0], grid[r, c, 1], grid[r, c, 2],
                                grid[r + 1, c, 0], grid[r + 1, c, 1], grid[r + 1, c, 2]);

                            AddEdge(ref edgeIndex,
                                grid[r + 1, c, 0], grid[r + 1, c, 1], grid[r + 1, c, 2],
                                grid[r, c + 1, 0], grid[r, c + 1, 1], grid[r, c + 1, 2]);
                        }
                        else
                        {
                            // Нечётный ряд сдвинут правее относительно чётного:
                            // (r, c) -> (r+1, c+1) и (r+1, c+1) -> (r, c+1)
                            AddEdge(ref edgeIndex,
                                grid[r, c, 0], grid[r, c, 1], grid[r, c, 2],
                                grid[r + 1, c + 1, 0], grid[r + 1, c + 1, 1], grid[r + 1, c + 1, 2]);

                            AddEdge(ref edgeIndex,
                                grid[r + 1, c + 1, 0], grid[r + 1, c + 1, 1], grid[r + 1, c + 1, 2],
                                grid[r, c + 1, 0], grid[r, c + 1, 1], grid[r, c + 1, 2]);
                        }
                    }
                }
            }
        }

        private void AddEdge(ref int index, double x1, double y1, double z1, double x2, double y2, double z2)
        {
            lines[index, 0] = x1 + XDiv;
            lines[index, 1] = y1 + YDiv;
            lines[index, 2] = z1 + ZDiv;
            lines[index, 3] = x2 + XDiv;
            lines[index, 4] = y2 + YDiv;
            lines[index, 5] = z2 + ZDiv;
            index++;
        }


        private void OnTimerTick(object sender, EventArgs e)
        {
            // Изменяем углы вращения каждый кадр
            angleX += 0;
            angleY += 0;
            angleZ += 0;
            camera_z -= 0.1;

            if (false)
            {
                angleY = 0;
                InitGrid();
            }

            this.Invalidate();
        }

        // Вращение точки в 3D вокруг осей X, Y, Z и проекция на 2D-экран

        private bool ProjectPoint(double x, double y, double z, out PointF screenPoint)
        {
            // 1. Сдвигаем объект от камеры по оси Z (поворот не нужен, так как углы = 0)
            double cameraDistance = 5.0;
            double zCam = z + cameraDistance;

            // 2. Отсекаем всё, что за камерой или дальше дистанции прорисовки
            if (zCam <= 0.1 || zCam > MaxRenderDistance)
            {
                screenPoint = PointF.Empty;
                return false;
            }

            // 3. Перспективная проекция на экран (одно деление вместо двух)
            double fov = 450.0 * fov1;
            double invZ = fov / zCam;

            float sx = (float)(x * invZ + ClientSize.Width * 0.5);
            float sy = (float)(-y * invZ + ClientSize.Height * 0.5);

            screenPoint = new PointF(sx, sy);
            return true;
        }

        // Максимальная дистанция видимости (дальше неё рёбра отбрасываются)
        private const double MaxRenderDistance = 12.0;

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            e.Graphics.Clear(Color.FromArgb(30, 30, 30));

            if (lines == null) return;

            int edgeCount = lines.GetLength(0);

            using (Pen edgePen = new Pen(Color.Cyan, 2f))
            {
                for (int i = 0; i < edgeCount; i++)
                {
                    double z1 = lines[i, 2] + camera_z;
                    double z2 = lines[i, 5] + camera_z;

                    if ((z1 > MaxRenderDistance && z2 > MaxRenderDistance))
                    {
                        continue;
                    }

                    double x1 = lines[i, 0];
                    double y1 = lines[i, 1];
                    double x2 = lines[i, 3];
                    double y2 = lines[i, 4];

                    if (ProjectPoint(x1, y1, z1, out PointF p1) &&
                        ProjectPoint(x2, y2, z2, out PointF p2))
                    {
                        // 2. Дополнительная оптимизация: не рисуем линию, если она полностью за краями экрана
                        if ((p1.X < 0 && p2.X < 0) || (p1.X > ClientSize.Width && p2.X > ClientSize.Width) ||
                            (p1.Y < 0 && p2.Y < 0) || (p1.Y > ClientSize.Height && p2.Y > ClientSize.Height))
                        {
                            continue;
                        }

                        e.Graphics.DrawLine(edgePen, p1, p2);
                    }
                }
            }
        }

    }
}