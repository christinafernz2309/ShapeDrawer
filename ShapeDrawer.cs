using SplashKitSDK;
namespace ShapeDrawer
{
    public class Program
    {
        public static void Main()
        {
            Shape MyShape = new(124);

            Window window = new("Shape Drawer", 800, 600);  
            do
            {
                SplashKit.ProcessEvents();
                SplashKit.ClearScreen();

                if (SplashKit.MouseClicked(MouseButton.LeftButton))
                {
                    MyShape.X = SplashKit.MouseX();
                    MyShape.Y = SplashKit.MouseY();
                }

                // space to change color
                if (SplashKit.KeyTyped(KeyCode.SpaceKey) && MyShape.IsAt(SplashKit.MousePosition()))
                {
                    MyShape.Color = SplashKit.RandomColor();
                }

                // + key to increase size
                if (SplashKit.KeyTyped(KeyCode.PlusKey) || SplashKit.KeyTyped(KeyCode.EqualsKey))
                {
                    MyShape.Width += 24;
                    MyShape.Height += 24;
                }

                //- key to decrease size
                if (SplashKit.KeyTyped(KeyCode.MinusKey))
                {
                        MyShape.Width -= 24;
                        MyShape.Height -= 24;
                }

                MyShape.Draw();

                SplashKit.RefreshScreen();
            }   while (!window.CloseRequested);
        }
    }
}