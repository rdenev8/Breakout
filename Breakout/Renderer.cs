using System;
using System.Collections.Generic;
using System.Text;

namespace Breakout
{

    using System;

    class Renderer
    {
        public static void Draw(Game game)
        {
            Console.SetCursorPosition(0, 0);

            char[,] field = new char[Game.FieldHeight, Game.FieldWidth];

            for (int y = 0; y < Game.FieldHeight; y++)
            {
                for (int x = 0; x < Game.FieldWidth; x++)
                    field[y, x] = ' ';
            }

            for (int x = 0; x < Game.FieldWidth; x++)
            {
                field[0, x] = '-';
                field[Game.FieldHeight - 1, x] = '-';
            }

            for (int y = 0; y < Game.FieldHeight; y++)
            {
                field[y, 0] = '|';
                field[y, Game.FieldWidth - 1] = '|';
            }

            foreach (Brick brick in game.bricks)
            {
                if (!brick.IsDestroyed)
                    field[brick.Y, brick.X] =
                        brick.Health == 2 ? '2' : '1';
            }

            foreach (PowerUp powerUp in game.powerUps)
            {
                if (powerUp.Y > 0 && powerUp.Y < Game.FieldHeight - 1)
                {
                    field[powerUp.Y, powerUp.X] =
                        powerUp.Type == PowerUpType.Wide ? 'W' : 'H';
                }
            }

            field[game.ball.Y, game.ball.X] = 'O';

            for (int x = game.paddle.X;
                 x < game.paddle.X + game.paddle.Width;
                 x++)
            {
                field[game.paddle.Y, x] = '=';
            }

            for (int y = 0; y < Game.FieldHeight; y++)
            {
                for (int x = 0; x < Game.FieldWidth; x++)
                    Console.Write(field[y, x]);

                Console.WriteLine();
            }

            Console.WriteLine(
                $"HP: {game.Lives} | Score: {game.Score} | " +
                $"Wide: {game.paddle.WideTimer}"
            );

            Console.WriteLine($"Level: {game.Level}/2");
            Console.WriteLine("A/D - Move | Space - Start | Q - Quit");
        }
    }
}