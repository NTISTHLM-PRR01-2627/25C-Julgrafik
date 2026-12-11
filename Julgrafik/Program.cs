using Raylib_cs;
using System.Numerics;
Raylib.InitWindow(800, 600, "God Jul TE25C");
Raylib.SetTargetFPS(60);

Vector2 circleCenter = new(400, 300);
Vector2 eyeLeft = new(380, 280);
Vector2 eyeRight = new(420, 280);
Vector2 hat1 = new(400, 70);
Vector2 hat2 = new(470, 230);
Vector2 hat3 = new(330, 230);
Rectangle hatBrim = new(330, 200, 140, 30);

while (Raylib.WindowShouldClose() == false)
{
  Raylib.BeginDrawing();
  Raylib.ClearBackground(Color.SkyBlue);
  // Rita tomte
  Raylib.DrawCircleV(circleCenter, 100, Color.Yellow);
  Raylib.DrawCircleV(eyeLeft, 10, Color.Black);
  Raylib.DrawCircleV(eyeRight, 10, Color.Black);
  Raylib.DrawTriangle(hat1, hat3, hat2, Color.Blue);
  Raylib.DrawRectangleRec(hatBrim, Color.White);
  Raylib.DrawCircleV(hat1, 35, Color.White);

  Raylib.EndDrawing();
}