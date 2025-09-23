using SplashKitSDK;
using ExtraMethods;

namespace ShapeDrawer
{
    public class MyLine : Shape
    {
        private float _endX;
        private float _endY;

        public MyLine() : this(Color.DarkSalmon, 0.0f, 0.0f, 200.0f, 200.0f)
        {

        }

        public MyLine(Color color, float startX, float startY, float endX, float endY) : base(color)
        {
            _x = startX;
            _y = startY;
            _endX = endX;
            _endY = endY;
        }

        public float EndX
        {
            get
            {
                return _endX;
            }
            set
            {
                _endX = value;
            }
        }

        public float EndY
        {
            get
            {
                return _endY;
            }
            set
            {
                _endY = value;
            }
        }

        public override void Draw()
        {
            if (Selected == true)
            {
                DrawOutline();
            }
            SplashKit.DrawLine(_color, _x, _y, _endX, _endY);
        }

        public override void DrawOutline()
        {
            // Draw small circles around the start and end points
            SplashKit.FillCircle(Color.Black, _x, _y, 5);
            SplashKit.FillCircle(Color.Black, _endX, _endY, 5);
        }

        public override bool IsAt(Point2D pt)
        {
            // Line from start point to end point
            Line line = SplashKit.LineFrom(_x, _y, _endX, _endY);

            // Check if the point is on the line
            return SplashKit.PointOnLine(pt, line);
        }

        public override void SaveTo(StreamWriter writer)
        {
            writer.WriteLine("Line");
            base.SaveTo(writer);
            writer.WriteLine(_x);
            writer.WriteLine(_y);
            writer.WriteLine(_endX);
            writer.WriteLine(_endY);
        }

        public override void LoadFrom(StreamReader reader)
        {
            base.LoadFrom(reader);
            _x = reader.ReadInteger();
            _y = reader.ReadInteger();
            _endX = reader.ReadInteger();
            _endY = reader.ReadInteger();
        }

    }
}