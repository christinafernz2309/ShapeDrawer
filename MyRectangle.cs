using SplashKitSDK;
using ExtraMethods;

namespace ShapeDrawer
{

    public class MyRectangle : Shape
    {
        private int _width;
        private int _height;

        public MyRectangle() : this(Color.Green, 0.0f, 0.0f, 100 + 24, 100 + 24)
        {

        }

        public MyRectangle(Color color, float x, float y, int width, int height) : base(color)
        {
            _x = x;
            _y = y;
            _width = width;
            _height = height;

        }


        public int Width
        {
            get
            {
                return _width;
            }
            set
            {
                _width = value;
            }
        }

        public int Height
        {
            get
            {
                return _height;
            }
            set
            {
                _height = value;
            }
        }

        public override void Draw()
        {
            if (Selected == true)
            {
                DrawOutline();
            }
            SplashKit.FillRectangle(_color, _x, _y, _width, _height);
        }

        public override void DrawOutline()
        {
            SplashKit.FillRectangle(Color.Black, _x - 5, _y - 5, _width + 10, _height + 10);

        }

        public override bool IsAt(Point2D pt)
        {
            bool check = SplashKit.PointInRectangle(pt.X, pt.Y, _x, _y, _width, _height);
            return check;
        }

        public override void SaveTo(StreamWriter writer)
        {
            writer.WriteLine("Rectangle");
            base.SaveTo(writer);
            writer.WriteLine(_width);
            writer.WriteLine(_height);
        }
        
        public override void LoadFrom(StreamReader reader)
        {
            base.LoadFrom(reader);
            _width = reader.ReadInteger();
            _height = reader.ReadInteger();
        }
    }

}