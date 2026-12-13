using System;
using System.Drawing;
using System.Drawing.Text;
using System.IO;
using System.Windows.Forms;

namespace lab8_1
{
    public class Form1 : Form
    {
        private readonly Timer _timer;
        static private Int32 HEIGHT = 800; // высота окна
        static private Int32 WIDTH = 800;  // ширина окна
        static private float fov = 450f;   // Угнол обзора

        static private double XDiv = 0f, YDiv = -1.8f, ZDiv = 0f; // смещение фигуры
        static private double camera_x = 0f, camera_y = 0f, camera_z = 0f;


        // массив ребер каждая строка {x1, y1, z1, x2, y2, z2}
        private double[,] lines;

        // ГЕНЕРАТОР
        private double[] lastTerrain; // последни1 ряд
        private static int rows = 60; // кол-во строк
        private static int cols = 90; // кол-во столбцов
        private readonly Random rnd; // для случайной генерации seed
        private int seed; // Сид это просто сдвиг координаты Z
        private int genZ = 0; // координата Z для новой линии (Зумеры)
        private int indexLastFree = 0; // последняя свободная ячейка ребра
        private int sizeOneRow; // размер одного ряда в ребрах
        private double scale = 0.4d; // масштаб ребра генератора (больше масщтаб больше ребра)

        // Для отрисовки
        private Color bgColor;
        private double indexSun = 0; // [0, 1] для анимации солнца
        private double sizeSun = 0.3d; // размер солнца от ширины и высоты (черевато овалом)



        public Form1()
        {
            this.rnd = new Random();
            this.seed = rnd.Next(0, 100000); // слуйчайный seed

            this.Text = "Ыыых хыхыххыхы";
            this.ClientSize = new Size(WIDTH, HEIGHT);
            this.DoubleBuffered = true;

            this.bgColor = Color.FromArgb(23, 1, 48);

            InitGrid(); // Подготавливаем поверхность

            // Настройка прерывания по таймеру
            _timer = new Timer { Interval = 18 }; // ~60 FPS
            _timer.Tick += OnTimerTick; // добавляем функцию после срабатывания прерывания
            _timer.Start();
        }
        private void InitGrid() //Инициализация сетки поверхности
        {
            XDiv = -cols * scale / 2; // Сдвигаем сетку поверхности так чтоб середина Х была в 0
            sizeOneRow = (3 * cols) - 2; //расчет размера одного ряда территории

            lines = new double[rows* sizeOneRow, 6]; //заполняем слегка

            //Создаем и заполняем нулевой вектор для правильной работы генерации
            lastTerrain = new double[cols];
            for (int i = 0; i < cols; i++)
                lastTerrain[i] = getHeight(i, genZ + seed);
            genZ++;

            //Генерируем поверхность
            for (int i = 0; i < rows; i++)
            {
                genNewRow();
            }
        }
        private void genNewRow() // генерируем следущий ряд поверхности
        {
            double genX; // Сдвиг по четности ряда
            if (genZ % 2 == 0) //четность ряда
            {
                genX = 0;
            } else
            {
                genX = 0.5;
            }

            // генерируем высоты
            double[] Terrain = new double[cols];
            for (int i = 0; i < cols; i++)
                Terrain[i] = getHeight(((double)i)+genX, genZ + seed);

            // преобразуем в ребра для 3д движка
            for (int i = 0; i<(cols-1); i++) //сначала ребра между элементами одного ряда
                setLine(i+genX, Terrain[i], genZ, 1 + i + genX, Terrain[i+1], genZ);

            // Добавляем ребра по сгенерированным рядам поверхности
            if (genZ % 2 == 0) //если этот ряд без сдвига
            {
                for (int i = 0; i < (cols - 1); i++)
                    setLine(i + 1, Terrain[i + 1], genZ, i + 0.5d, lastTerrain[i], genZ - 1);
                for (int i = 0; i < cols; i++)
                    setLine(i, Terrain[i], genZ, i + 0.5d, lastTerrain[i], genZ - 1);
            }
            else // если прошлый ряд без сдвига
            {
                for (int i = 0; i < (cols - 1); i++)
                    setLine(i + 0.5d, Terrain[i], genZ, i + 1, lastTerrain[i + 1], genZ - 1);
                for (int i = 0; i < cols; i++)
                    setLine(i + 0.5d, Terrain[i], genZ, i, lastTerrain[i], genZ - 1);
            }
            
            // подготавливаем для следующей генерации
            lastTerrain = Terrain;
            genZ++;
        }
        
        private void setLine(double x1, double y1, double z1, double x2, double y2, double z2) 
        {
            //добавляем ребро в стек отрисовки (циклично)
            lines[indexLastFree, 0] = x1 * scale + XDiv;
            lines[indexLastFree, 1] = y1 * scale + YDiv;
            lines[indexLastFree, 2] = z1 * scale + ZDiv;
            lines[indexLastFree, 3] = x2 * scale + XDiv;
            lines[indexLastFree, 4] = y2 * scale + YDiv;
            lines[indexLastFree, 5] = z2 * scale + ZDiv;
            indexLastFree = (indexLastFree+1) % (rows * sizeOneRow);
        }

        private double getHeight(double x, double z) // Получаем высоту точки рельефа по двум координатам
        {
            double result = 0;
            // Большие плавные горы
            result += Math.Pow((Math.Sin(x * 0.13 + Math.Cos(z * 0.17)) + Math.Cos(z * 0.11 - Math.Sin(x * 0.19)) + 2.0) * 0.25, 4) * 16.0;

            // Резкие горы
            result += Math.Pow(1.0 - Math.Abs(Math.Sin(x * 0.05 + z * 0.07 + 2.2 * Math.Sin(x * 0.04 - z * 0.06 + Math.Cos(x * 0.02 + z * 0.03)))), 5) * Math.Pow(1.0 - Math.Abs(Math.Cos(x * 0.06 - z * 0.04 + 1.9 * Math.Cos(x * 0.03 + z * 0.05))), 3) * 15.0;
            
            // После основной массы создаем коридор для камеры
            result *= c(4 * (((double)x / (double)cols) - 0.5));

            // Небольшая рябъ
            result += (Math.Sin(x * 1.33 * scale) * Math.Cos(z * 1 * scale) + 0.5 * Math.Sin((x * scale + z * scale) * 1.33)) * (0.1 / scale);
            return result;
        }
        private double c(double x) //сглаженное создание коридора в пределах X=(-1;1) при других X y=1
        {
            if (Math.Abs(x) < 1)
                return (1 - (1 - x * x) * (1 - x * x));
            return 1;
        }

        private void OnTimerTick(object sender, EventArgs e) // Основной цикл прогрузки
        {
            // Двигаем камеру
            camera_z += 0.2;
            camera_x = Math.Sin(camera_z*0.1)*2;
            camera_y = Math.Sin(camera_z * 0.5 + 1) * 0.1;


            // Создаем новый ряд поверхности
            if (camera_z/scale + rows - (genZ) >= -1)
            {
                genNewRow();
            }

            // Двигаем анимацию солнца
            indexSun = (camera_z*0.17) % 1;

            this.Invalidate();
        }

        private PointF ProjectPoint(double x, double y, double z) //Расчет перспективы
        {
            double invZ = fov / z; //расчет перспективы (z вектор направлен от камеры) камера всегда смотрит вперед для оптимизации

            float sx = (float)(x * invZ + ClientSize.Width * 0.5);   // разложение на X
            float sy = (float)(-y * invZ + ClientSize.Height * 0.5); // разложение на Y (- берется от того что экран рисует сверху вниз, а в мире у нас снизу вверх)

            return new PointF(sx, sy);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            //Сглаживание
            //e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.None;

            //Очишаем экран
            e.Graphics.Clear(bgColor);
            
            //Рисуем фон и солнце
            using (SolidBrush customBrush = new SolidBrush(Color.FromArgb(0xff, 0, 0, 0)))
            {
                //Рисуем фон на поверхности
                e.Graphics.FillRectangle(customBrush, 0, (int)(ClientSize.Height * 0.55f), ClientSize.Width, (int)(ClientSize.Height * (1 - 0.55)));

                //Рисуем солнце
                customBrush.Color = Color.FromArgb(0xff, 237, 135, 9);
                e.Graphics.FillEllipse(customBrush, (int)(ClientSize.Width * (0.5 - sizeSun / 2)), (int)(ClientSize.Height * (0.55f - sizeSun)), (int)(ClientSize.Width * sizeSun), (int)(ClientSize.Height * sizeSun));

                //Рисуем полоски на солнце
                customBrush.Color = bgColor;
                for (int i = 0; i < 6; i++)
                {
                    e.Graphics.FillRectangle(customBrush, 0, (int)(ClientSize.Height * (0.55f - sizeSun * (0.06 * (6 - indexSun - i)))), ClientSize.Width, (int)(ClientSize.Height * sizeSun * (0.01 * (i + indexSun))));
                }
            }

            //рисуем поверхность
            using (Pen edgePen = new Pen(Color.FromArgb(0xff, 0, 0xff, 0xff), 2f))
            {
                for (int i = 0; i < rows*sizeOneRow; i++)
                {
                    double z1 = lines[i, 2] - camera_z; // Расчитываем координату z1
                    double z2 = lines[i, 5] - camera_z; // Расчитываем координату z2

                    if(z1 < 0.1 || z2 < 0.1) // выкидываем если точки слишком близко к камере (в том числе за ее границами)
                        continue;

                    double x1 = lines[i, 0] + camera_x;
                    double x2 = lines[i, 3] + camera_x;

                    double y1 = lines[i, 1] + camera_y;
                    double y2 = lines[i, 4] + camera_y;

                    PointF p1 = ProjectPoint(x1, y1, z1); //получаем перспективу на экран
                    PointF p2 = ProjectPoint(x2, y2, z2); //получаем перспективу на экран

                    // не рисуем ребро полностью за экраном
                    if ((p1.X < 0 && p2.X < 0) || (p1.X > ClientSize.Width && p2.X > ClientSize.Width) ||
                        (p1.Y < 0 && p2.Y < 0) || (p1.Y > ClientSize.Height && p2.Y > ClientSize.Height)) 
                        continue;

                    e.Graphics.DrawLine(edgePen, p1, p2); //рисуем ребро
                }
            }
        }
    }
}