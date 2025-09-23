using SplashKitSDK;

namespace ShapeDrawer
{
    public class MyCircle : Shape
    {
        private int _radius;

        public MyCircle() : this(Color.Blue, 50 + 60)
        {
            
        }

        public MyCircle(Color color, int radius) : base(color)
        {
            _radius = radius;
        }

        public MyCircle(Color color, float x, float y, int radius) : base(color)
        {
            _x = x;
            _y = y;
            _radius = radius;
        }

        public int Radius
        {
            get
            {
                return _radius;
            }
            set
            {
                _radius = value;
            }
        }

        public override void Draw()
        {
            if (Selected == true)
            {
                DrawOutline();
            }
            SplashKit.FillCircle(_color, _x, _y, _radius);
        }

        public override void DrawOutline()
        {
          SplashKit.FillCircle(Color.Black, _x, _y, _radius+5);
       }

        public override bool IsAt(Point2D pt)
        {

            return SplashKit.PointInCircle(pt.X, pt.Y, _x, _y, _radius);
        }
    }
}