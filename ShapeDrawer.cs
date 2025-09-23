using SplashKitSDK;
namespace ShapeDrawer
{
    public class Program
    {

        private enum ShapeKind
        {
            Rectangle,
            Circle,
            Line,
            Triangle,
        }

        public static void Main()
        {
            const int MAX_LINES = 5; 
            
            Window window = new("Shape Drawer", 800, 600);
            ShapeKind shapeToAdd = ShapeKind.Rectangle;
            Drawing myDrawing = new Drawing();
            int lineCount = 0; 

            do
            {
                SplashKit.ProcessEvents();
                SplashKit.ClearScreen();

                if (SplashKit.KeyTyped(KeyCode.RKey))
                {
                    shapeToAdd = ShapeKind.Rectangle;
                }
                if (SplashKit.KeyTyped(KeyCode.CKey))
                {
                    shapeToAdd = ShapeKind.Circle;
                }
                if (SplashKit.KeyTyped(KeyCode.LKey))
                {
                    shapeToAdd = ShapeKind.Line;
                }
                if (SplashKit.KeyTyped(KeyCode.TKey))
                {
                    shapeToAdd = ShapeKind.Triangle;
                }

                // left mouse click
                if (SplashKit.MouseClicked(MouseButton.LeftButton))
                {
                    Shape? newShape = null;
                    bool canCreateShape = true;

                    // Check if we can create lines when line mode is selected
                    if (shapeToAdd == ShapeKind.Line && lineCount > 0)
                    {
                        canCreateShape = false;
                    }

                    if (canCreateShape)
                    {
                        switch (shapeToAdd)
                        {
                            case ShapeKind.Rectangle:
                                newShape = new MyRectangle();
                                if (newShape != null)
                                {
                                    Point2D currentPosition = SplashKit.MousePosition();
                                    newShape.X = (float)currentPosition.X;
                                    newShape.Y = (float)currentPosition.Y;
                                    myDrawing.AddShape(newShape);
                                }
                                break;
                            case ShapeKind.Circle:
                                newShape = new MyCircle();
                                if (newShape != null)
                                {
                                    Point2D currentPosition = SplashKit.MousePosition();
                                    newShape.X = (float)currentPosition.X;
                                    newShape.Y = (float)currentPosition.Y;
                                    myDrawing.AddShape(newShape);
                                }
                                break;
                            case ShapeKind.Triangle:
                                newShape = new MyTriangle();
                                if (newShape != null)
                                {
                                    Point2D currentPosition = SplashKit.MousePosition();
                                    newShape.X = (float)currentPosition.X;
                                    newShape.Y = (float)currentPosition.Y;
                                    myDrawing.AddShape(newShape);
                                }
                                break;
                            case ShapeKind.Line:
                                CreateParallelLines(myDrawing, SplashKit.MousePosition(), MAX_LINES);
                                break;
                        }
                    }
                }

                // right mouse click within the shape
                if (SplashKit.MouseClicked(MouseButton.RightButton))
                {
                    myDrawing.SelectedShapesAt(SplashKit.MousePosition());
                }

                // space to change color
                if (SplashKit.KeyTyped(KeyCode.SpaceKey))
                {
                    myDrawing.Background = SplashKit.RandomColor();
                }

                // delete or backspace to remove selected shapes
                if (SplashKit.KeyTyped(KeyCode.DeleteKey) || SplashKit.KeyTyped(KeyCode.BackspaceKey))
                {
                    List<Shape> shapesToRemove = new List<Shape>(myDrawing.SelectedShapes);
                    foreach (Shape shape in shapesToRemove)
                    {
                        myDrawing.RemoveShape(shape);
                    }
                }

                // s key to save
                if (SplashKit.KeyTyped(KeyCode.SKey))
                {
                    myDrawing.Save("TestDrawing.txt");
                }

                // o key to load
                if (SplashKit.KeyTyped(KeyCode.OKey))
                {
                    try
                    {
                        myDrawing.Load("TestDrawing.txt");
                        Console.WriteLine("Drawing Loaded!");
                    }
                    catch (Exception e)
                    {
                        Console.Error.WriteLine($"Error loading file: {e.Message}");
                    }
                }


                myDrawing.Draw();

                SplashKit.RefreshScreen();
            } while (!window.CloseRequested);
        }

        private static void CreateParallelLines(Drawing drawing, Point2D clickPosition, int numberOfLines)
        {

            const int LINE_LENGTH = 50 + 24;
            const float OFFSET_Y = 15.0f;   // Vertical offset

            // Create the specified number of parallel horizontal lines
            for (int i = 0; i < numberOfLines; i++)
            {
                
                float startX = (float)clickPosition.X;
                float startY = (float)clickPosition.Y + (i * OFFSET_Y);
                float endX = startX + LINE_LENGTH;
                float endY = startY;
            
                MyLine newLine = new MyLine(Color.Red, startX, startY, endX, endY);

                drawing.AddShape(newLine);
            }
        }
    }
}