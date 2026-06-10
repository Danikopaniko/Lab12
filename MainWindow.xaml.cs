using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace Lab12
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DrawFish();
        }

        private void DrawFish()
        {
            // Тіло рибки
            Ellipse body = new Ellipse();
            body.Width = 250;
            body.Height = 120;
            body.Fill = Brushes.Gold;
            body.Stroke = Brushes.Black;
            body.StrokeThickness = 2;

            Canvas.SetLeft(body, 200);
            Canvas.SetTop(body, 150);
            canvas1.Children.Add(body);

            // Хвіст
            Polygon tail = new Polygon();
            tail.Fill = Brushes.Orange;
            tail.Stroke = Brushes.Black;
            tail.StrokeThickness = 2;

            tail.Points.Add(new Point(200, 210));
            tail.Points.Add(new Point(120, 140));
            tail.Points.Add(new Point(120, 280));

            canvas1.Children.Add(tail);

            // Верхній плавник
            Polygon finTop = new Polygon();
            finTop.Fill = Brushes.OrangeRed;
            finTop.Stroke = Brushes.Black;
            finTop.StrokeThickness = 2;

            finTop.Points.Add(new Point(280, 150));
            finTop.Points.Add(new Point(340, 80));
            finTop.Points.Add(new Point(390, 150));

            canvas1.Children.Add(finTop);

            // Нижній плавник
            Polygon finBottom = new Polygon();
            finBottom.Fill = Brushes.OrangeRed;
            finBottom.Stroke = Brushes.Black;
            finBottom.StrokeThickness = 2;

            finBottom.Points.Add(new Point(280, 270));
            finBottom.Points.Add(new Point(340, 340));
            finBottom.Points.Add(new Point(390, 270));

            canvas1.Children.Add(finBottom);

            // Око
            Ellipse eye = new Ellipse();
            eye.Width = 20;
            eye.Height = 20;
            eye.Fill = Brushes.White;
            eye.Stroke = Brushes.Black;

            Canvas.SetLeft(eye, 390);
            Canvas.SetTop(eye, 180);
            canvas1.Children.Add(eye);

            // Зіниця
            Ellipse pupil = new Ellipse();
            pupil.Width = 8;
            pupil.Height = 8;
            pupil.Fill = Brushes.Black;

            Canvas.SetLeft(pupil, 396);
            Canvas.SetTop(pupil, 186);
            canvas1.Children.Add(pupil);

            // Рот
            Line mouth = new Line();
            mouth.X1 = 445;
            mouth.Y1 = 220;
            mouth.X2 = 470;
            mouth.Y2 = 210;
            mouth.Stroke = Brushes.Black;
            mouth.StrokeThickness = 2;

            canvas1.Children.Add(mouth);
        }
    }
}