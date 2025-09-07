using SplashKitSDK;
namespace ShapeDrawer
{
    public class Program
    {
        public static void Main()
        {
            // Shape MyShape = new(124);

            Window window = new("Shape Drawer", 800, 600);  
            
            Drawing myDrawing = new Drawing();

            do
            {
                SplashKit.ProcessEvents();
                SplashKit.ClearScreen();

                // left mouse button click
                if (SplashKit.MouseClicked(MouseButton.LeftButton))
                {
                    Point2D currentPosition = SplashKit.MousePosition();
                    Console.WriteLine(currentPosition.X);
                    Shape newlyCreatedShape = new Shape(124, currentPosition.X, currentPosition.Y);
                    myDrawing.AddShape(newlyCreatedShape);

                    Console.WriteLine(myDrawing.ShapeCount);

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

                // + key to increase size of selected shapes
                if (SplashKit.KeyTyped(KeyCode.PlusKey) || SplashKit.KeyTyped(KeyCode.EqualsKey))
                {
                    foreach (Shape shape in myDrawing.SelectedShapes)
                    {
                        shape.Width += 24;
                        shape.Height += 24;
                    }
                }

                // - key to decrease size of selected shapes
                if (SplashKit.KeyTyped(KeyCode.MinusKey))
                {
                    foreach (Shape shape in myDrawing.SelectedShapes)
                    {
                        // Ensure shapes don't become too small
                        // if (shape.Width > 24 && shape.Height > 24)
                        // {
                            shape.Width -= 24;
                            shape.Height -= 24;
                        // }
                    }
                }

                // if (SplashKit.MouseClicked(MouseButton.LeftButton))
                // {
                //     MyShape.X = SplashKit.MouseX();
                //     MyShape.Y = SplashKit.MouseY();
                // }

                // // space to change color
                // if (SplashKit.KeyTyped(KeyCode.SpaceKey) && MyShape.IsAt(SplashKit.MousePosition()))
                // {
                //     MyShape.Color = SplashKit.RandomColor();
                // }

                // // + key to increase size
                // if (SplashKit.KeyTyped(KeyCode.PlusKey) || SplashKit.KeyTyped(KeyCode.EqualsKey))
                // {
                //     MyShape.Width += 24;
                //     MyShape.Height += 24;
                // }

                // //- key to decrease size
                // if (SplashKit.KeyTyped(KeyCode.MinusKey))
                // {
                //         MyShape.Width -= 24;
                //         MyShape.Height -= 24;
                // }

                // MyShape.Draw();

                myDrawing.Draw();

                SplashKit.RefreshScreen();
            } while (!window.CloseRequested);
        }
    }
}