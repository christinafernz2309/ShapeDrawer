using SplashKitSDK;
using ExtraMethods;

namespace ShapeDrawer
{
    public class MyTriangle : Shape
    {
        private int _size;

        public MyTriangle() : this(Color.HotPink, 0.0f, 0.0f, 60)
        {

        }

        public MyTriangle(Color color, float x, float y, int size) : base(color)
        {
            _x = x;
            _y = y;
            _size = size;
        }

        public int Size
        {
            get
            {
                return _size;
            }
            set
            {
                _size = value;
            }
        }

        public override void Draw()
        {
            if (Selected == true)
            {
                DrawOutline();
            }

            // Create triangle points (equilateral triangle pointing upward)
            // Top vertex
            float topX = _x + (_size / 2);
            float topY = _y;

            // Bottom left vertex
            float bottomLeftX = _x;
            float bottomLeftY = _y + _size;

            // Bottom right vertex
            float bottomRightX = _x + _size;
            float bottomRightY = _y + _size;

            SplashKit.FillTriangle(_color, topX, topY, bottomLeftX, bottomLeftY, bottomRightX, bottomRightY);
        }

        public override void DrawOutline()
        {
            // Draw outline triangle slightly larger
            int outlineSize = _size + 10;
            float outlineX = _x - 5;
            float outlineY = _y - 5;

            // Create outline triangle points
            float topX = outlineX + (outlineSize / 2);
            float topY = outlineY;

            float bottomLeftX = outlineX;
            float bottomLeftY = outlineY + outlineSize;

            float bottomRightX = outlineX + outlineSize;
            float bottomRightY = outlineY + outlineSize;

            SplashKit.FillTriangle(Color.Black, topX, topY, bottomLeftX, bottomLeftY, bottomRightX, bottomRightY);
        }

        public override bool IsAt(Point2D pt)
        {
            // Create triangle points for hit testing
            float topX = _x + (_size / 2);
            float topY = _y;

            float bottomLeftX = _x;
            float bottomLeftY = _y + _size;

            float bottomRightX = _x + _size;
            float bottomRightY = _y + _size;

            // Create triangle for point-in-triangle test
            Triangle triangle = SplashKit.TriangleFrom(topX, topY, bottomLeftX, bottomLeftY, bottomRightX, bottomRightY);

            return SplashKit.PointInTriangle(pt, triangle);
        }

        public override void SaveTo(StreamWriter writer)
        {
            writer.WriteLine("Triangle");
            base.SaveTo(writer);
            writer.WriteLine(_size);
        }
        
        public override void LoadFrom(StreamReader reader)
        {
            base.LoadFrom(reader);
            _size = reader.ReadInteger();
        }
    }
}