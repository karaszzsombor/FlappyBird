using System.Diagnostics;
using System.IO;
using System.IO.Pipelines;
using System.Security.Policy;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace FlappyBird
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        const double acc = 1.0 / 3.0;
        private bool gameOver;
        private Random rnd = new Random();
        double speed = 0;
        int rotater = 1;
        List<Image> pipes = new List<Image>();
        List<Rectangle> scorePipes = new List<Rectangle>();
        private Stopwatch sw = new Stopwatch();
        private double pipeElapsed = 0;
        private double pipeInterval = 1;
        int points_counter = 0;
        Image rect_top;
        Image rect_bot;
        Rectangle rect_pnt;
        Image rain_droplet1;
        Image rain_droplet2;
        List<Image> rains = new List<Image>();
        bool rain_bool;
        int highScore = 0;
        string highScoreFile = "highscore.txt";

        Dictionary<UIElement, double> rain_falling = new Dictionary<UIElement, double>();

        public MainWindow()
        {
            InitializeComponent();
            if (File.Exists(highScoreFile))
            {
                highScore = int.Parse(File.ReadAllText(highScoreFile));
            }
            pb.Content = $"Personal best: {highScore}";

        }
        private void Start_btn_Click(object sender, RoutedEventArgs e)
        {
            gameOver = false;
            StartScreen.Visibility = Visibility.Collapsed;
            MyCanvas.Visibility = Visibility.Visible;
            CompositionTarget.Rendering += GameLoop;
            sw.Start();
        }

        private void GameLoop(object? sender, EventArgs e)
        {
            double time = sw.Elapsed.TotalSeconds;
            sw.Restart();

            pipeElapsed += time;
            if (pipeElapsed >= pipeInterval)
            {
                CreatePipe();
                pipeElapsed = 0;
            }

            if(!Collision()) Move(bird);
            

            if(rain_bool) CreateRain();
        }

        private void Move(Image Bird)
        {
            double pos_now = Canvas.GetTop(Bird);
            speed += acc;
            double new_pos = pos_now + speed;
            Canvas.SetTop(Bird, new_pos);
            MoveBackground();
            birdRotate.Angle = speed * 2 + rotater;
            if (rotater < 1)
            {
                rotater += 20;
            }
            else if (rotater > 1)
            {
                rotater -= 20;
            }

        }
        private void fog_gamemode_Checked(object sender, RoutedEventArgs e)
        {
            fog.Visibility = Visibility.Visible;
            fog_gray_filter.Visibility = Visibility.Visible;
        }
        private void fog_gamemode_Unchecked(object sender, RoutedEventArgs e)
        {
            fog.Visibility = Visibility.Collapsed;
            fog_gray_filter.Visibility = Visibility.Collapsed;

        }
        private void rain_gamemode_Checked(object sender, RoutedEventArgs e)
        {
            rain_bool = true;
            rain_cloud1.Visibility = Visibility.Visible;
            rain_cloud2.Visibility = Visibility.Visible;
        }

        private void rain_gamemode_Unchecked(object sender, RoutedEventArgs e)
        {
            rain_bool = false;
            rain_cloud1.Visibility = Visibility.Collapsed;
            rain_cloud2.Visibility = Visibility.Collapsed;

        }

        private void GameOver()
        {
            if (points_counter > highScore)
            {
                highScore = points_counter;
                File.WriteAllText(highScoreFile, highScore.ToString());
                pb.Content = "Personal Best: " + highScore;
            }

            CompositionTarget.Rendering -= GameLoop;

            MessageBox.Show("VÉGE", "VÉGE");

            MyCanvas.Visibility = Visibility.Collapsed;
            StartScreen.Visibility = Visibility.Visible;
            foreach (UIElement pipe in pipes)
                MyCanvas.Children.Remove(pipe);
            pipes.Clear();
            Canvas.SetLeft(bird, 100);
            Canvas.SetTop(bird, 100);
            speed = 0;
            rotater = 1;
            birdRotate.Angle = 0;
            Canvas.SetLeft(layer1, 0);
            Canvas.SetLeft(layer12, 800);
            Canvas.SetLeft(layer2, 0);
            Canvas.SetLeft(layer22, 800);
            Canvas.SetLeft(rain_cloud1, 0);
            Canvas.SetLeft(rain_cloud2, 800);
            pipeElapsed = 0;
            points_counter = 0;
            points_cnt.Content = points_counter;
            sw.Reset();
            foreach (Rectangle pipe in scorePipes) MyCanvas.Children.Remove(pipe);

            scorePipes.Clear();
            foreach(UIElement rain in rains) MyCanvas.Children.Remove(rain);
            rains.Clear();
            rain_falling.Clear();
        }

        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Space && rotater == 1)
            {
                if (rain_bool) speed = -4;
                else speed = -7.5;
            }
            else if (e.Key == Key.Down && rotater == 1)
            {
                rotater = 361;
                points_counter++;
                points_cnt.Content = points_counter;
            }
        }
        private void CreateRain()
        {
            rain_droplet1 = new Image
            {
                Source = new BitmapImage(new Uri("/Assets/fb_rain.png", UriKind.Relative)),
                Width = 8,
                Height = 10
            };
            rain_droplet2 = new Image
            {
                Source = new BitmapImage(new Uri("/Assets/fb_rain.png", UriKind.Relative)),
                Width = 8,
                Height = 10
            };

            Canvas.SetTop(rain_droplet1, -7);
            Canvas.SetLeft(rain_droplet1, rnd.Next(0, 950));

            MyCanvas.Children.Add(rain_droplet1);
            rains.Add(rain_droplet1);
            rain_falling.Add(rain_droplet1, 0.5);



            Canvas.SetTop(rain_droplet2, -7);
            Canvas.SetLeft(rain_droplet2, rnd.Next(0, 950));

            MyCanvas.Children.Add(rain_droplet2);
            rains.Add(rain_droplet2);
            rain_falling.Add(rain_droplet2, 0.5);
        }

        private void CreatePipe()
        {
            int pipe_y = rnd.Next(50, 200);
            int pipe_x = 1080;
            int pipe_width = 100;
            int pipe_height = 300;
            int pipe_gap = rnd.Next(135, 185);


            rect_top = new Image
            {
                Width = pipe_width,
                Height = pipe_height,
                Source = new BitmapImage(new Uri("pack://application:,,,/Assets/fb_pipe.png")),
                Stretch = Stretch.Fill,
                RenderTransform = new ScaleTransform(1, -1),
                RenderTransformOrigin = new Point(0.5, 0.5)
            };

            rect_bot = new Image
            {
                Width = pipe_width,
                Height = pipe_height,
                Source = new BitmapImage(new Uri("pack://application:,,,/Assets/fb_pipe.png")),
                Stretch = Stretch.Fill,
                RenderTransform = new ScaleTransform(-1, 1),
                RenderTransformOrigin = new Point(0.5, 0.5)
            };
            rect_pnt = new Rectangle
            {
                Width = pipe_width,
                Height = pipe_gap,
                Name = "pnt_rect"
            };
            scorePipes.Add(rect_pnt);

            Canvas.SetLeft(rect_pnt, pipe_x);
            Canvas.SetTop(rect_pnt, pipe_y);

            Canvas.SetLeft(rect_top, pipe_x);
            Canvas.SetTop(rect_top, pipe_y - pipe_height);

            Canvas.SetLeft(rect_bot, pipe_x);
            Canvas.SetTop(rect_bot, pipe_y + pipe_gap);

            pipes.Add(rect_top);
            pipes.Add(rect_bot);

            MyCanvas.Children.Add(rect_pnt);
            MyCanvas.Children.Add(rect_top);
            MyCanvas.Children.Add(rect_bot);
        }

        private bool Collision()
        {
            Rect birdBox = new Rect(Canvas.GetLeft(bird), Canvas.GetTop(bird), bird.ActualWidth, bird.ActualHeight);

            for (int pipe = pipes.Count() - 1; pipe >= 0; pipe--)
            {
                var cso = pipes[pipe];

                Rect pipeBox = new Rect(Canvas.GetLeft(cso), Canvas.GetTop(cso), cso.ActualWidth, cso.ActualHeight);
                pipeBox.Inflate(-12, -12);
                if (birdBox.IntersectsWith(pipeBox))
                {
                    GameOver();
                    return true;
                }
            }
            for (int i = scorePipes.Count - 1; i >= 0; i--)
            {
                var cso = scorePipes[i];

                Rect pipeBox = new Rect(Canvas.GetLeft(cso), Canvas.GetTop(cso),
                    cso.ActualWidth, cso.ActualHeight);

                if (birdBox.IntersectsWith(pipeBox))
                {
                    scorePipes.RemoveAt(i);
                    MyCanvas.Children.Remove(cso);
                    points_counter++;
                    points_cnt.Content = points_counter;
                }
            }
            if(Canvas.GetTop(bird) + bird.ActualHeight >= MyCanvas.ActualHeight || Canvas.GetTop(bird) <= -50)
            {
                GameOver();
                return true;
            }
            CleanupAndMoving();
            return false;
        }
        private void MoveBackground()
        {
            if (Canvas.GetLeft(layer2) <= -layer2.Width) Canvas.SetLeft(layer2, 799);
            else Canvas.SetLeft(layer2, Canvas.GetLeft(layer2) - 0.25);

            if (Canvas.GetLeft(layer22) <= -layer22.Width) Canvas.SetLeft(layer22, 799);
            else Canvas.SetLeft(layer22, Canvas.GetLeft(layer22) - 0.25);

            if (Canvas.GetLeft(layer1) <= -layer1.Width) Canvas.SetLeft(layer1, 799);
            else Canvas.SetLeft(layer1, Canvas.GetLeft(layer1) - 0.75);    

            if (Canvas.GetLeft(layer12) <= -layer12.Width) Canvas.SetLeft(layer12, 799);
            else Canvas.SetLeft(layer12, Canvas.GetLeft(layer12) - 0.75);

            if (Canvas.GetLeft(rain_cloud1) <= -rain_cloud1.Width) Canvas.SetLeft(rain_cloud1, 790);
            else Canvas.SetLeft(rain_cloud1, Canvas.GetLeft(rain_cloud1) - 5);

            if (Canvas.GetLeft(rain_cloud2) <= -rain_cloud2.Width) Canvas.SetLeft(rain_cloud2, 790);
            else Canvas.SetLeft(rain_cloud2, Canvas.GetLeft(rain_cloud2) - 5);
        }
        private void CleanupAndMoving()
        {
            for (int pipe = pipes.Count - 1; pipe >= 0; pipe--)
            {
                var cso = pipes[pipe];

                if (Canvas.GetLeft(cso) > -cso.Width)
                {
                    Canvas.SetLeft(cso, Canvas.GetLeft(cso) - 5);
                }
                else
                {
                    MyCanvas.Children.Remove(cso);
                    pipes.RemoveAt(pipe);
                }
            }
            for (int i = scorePipes.Count - 1; i >= 0; i--)
            {
                var cso = scorePipes[i];

                if (Canvas.GetLeft(cso) < -cso.Width)
                {
                    MyCanvas.Children.Remove(cso);
                    scorePipes.RemoveAt(i);
                }
                else
                {
                    Canvas.SetLeft(cso, Canvas.GetLeft(cso) - 5);
                }
            }
            for(int i = rains.Count -1; i>=0; i--)
            {
                Image drop = rains[i];

                if(Canvas.GetTop(drop) > 457)
                {
                    MyCanvas.Children.Remove(drop);
                    rains.RemoveAt(i);
                }
                else
                {
                    double rainspeed = rain_falling[drop] += acc;
                    Canvas.SetTop(drop, Canvas.GetTop(drop) + rainspeed + 3);
                    Canvas.SetLeft(drop, Canvas.GetLeft(drop) - 5);
                }
            }
        }

    }
}