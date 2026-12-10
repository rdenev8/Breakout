using System;
using System.Collections.Generic;
using System.Text;

namespace Breakout
{


    using System;
    using System.Collections.Generic;
    using System.Threading;

    class Game
    {
        public const int FieldWidth = 26;
        public const int FieldHeight = 16;

        public Ball ball;
        public Paddle paddle;

        public List<Brick> bricks;
        public List<PowerUp> powerUps;

        public int Lives { get; set; }
        public int Score { get; set; }
        public int Level { get; set; }
        public bool IsRunning { get; set; }

        private Random random = new Random();

        public Game()
        {
            ball = new Ball(12, 13);
            paddle = new Paddle(10, 14);

            bricks = new List<Brick>();
            powerUps = new List<PowerUp>();

            Lives = 3;
            Score = 0;
            Level = 1;
            IsRunning = true;
        }

        public void Start()
        {
            Console.CursorVisible = false;
            LoadLevel();

            while (IsRunning)
            {
                HandleInput();

                if (!IsRunning)
                    break;

                Update();
                Renderer.Draw(this);

                Thread.Sleep(Level == 1 ? 120 : 85);
            }

            Console.SetCursorPosition(0, FieldHeight + 3);
            Console.WriteLine("Game ended. Press a key.");
            Console.ReadKey(true);
            Console.CursorVisible = true;
        }

        public void HandleInput()
        {
            while (Console.KeyAvailable)
            {
                ConsoleKey key = Console.ReadKey(true).Key;

                if (key == ConsoleKey.A)
                {
                    paddle.MoveLeft();
                }
                else if (key == ConsoleKey.D)
                {
                    paddle.MoveRight(FieldWidth);
                }
                else if (key == ConsoleKey.Spacebar)
                {
                    ball.IsAttached = false;
                }
                else if (key == ConsoleKey.Q)
                {
                    IsRunning = false;
                }
            }

            if (ball.IsAttached)
            {
                ball.X = paddle.X + paddle.Width / 2;
                ball.Y = paddle.Y - 1;
            }
        }

        public void Update()
        {
            if (!ball.IsAttached)
                UpdateBall();

            if (!IsRunning)
                return;

            UpdatePowerUps();
            paddle.UpdateTimer();
            CheckLevelComplete();
        }

        private void UpdateBall()
        {
            int nextX = ball.X + ball.DirectionX;
            int nextY = ball.Y + ball.DirectionY;

            if (nextX <= 1 || nextX >= FieldWidth - 2)
            {
                ball.BounceHorizontal();
                nextX = ball.X + ball.DirectionX;
            }

            if (nextY <= 1)
            {
                ball.BounceVertical();
                nextY = ball.Y + ball.DirectionY;
            }

            if (ball.DirectionY > 0 &&
                nextY == paddle.Y - 1 &&
                nextX >= paddle.X &&
                nextX < paddle.X + paddle.Width)
            {
                ball.BounceVertical();

                int hitPosition = nextX - paddle.X;

                if (hitPosition < paddle.Width / 2)
                    ball.DirectionX = -1;
                else
                    ball.DirectionX = 1;

                nextX = ball.X + ball.DirectionX;
                nextY = ball.Y + ball.DirectionY;
            }

            Brick hitBrick = bricks.Find(b =>
                !b.IsDestroyed && b.X == nextX && b.Y == nextY);

            if (hitBrick != null)
            {
                bool destroyed = hitBrick.Hit();

                if (destroyed)
                {
                    Score += hitBrick.GetPoints();
                    SpawnPowerUp(hitBrick.X, hitBrick.Y);
                }

                ball.BounceVertical();
                nextX = ball.X + ball.DirectionX;
                nextY = ball.Y + ball.DirectionY;
            }

            ball.X = nextX;
            ball.Y = nextY;

            if (ball.Y >= FieldHeight - 1)
                LoseLife();
        }

        private void UpdatePowerUps()
        {
            foreach (PowerUp powerUp in powerUps)
            {
                powerUp.Fall();

                if (powerUp.CheckCollision(paddle))
                    powerUp.Apply(paddle, this);
            }

            powerUps.RemoveAll(p =>
                p.IsCollected || p.Y >= FieldHeight - 1);
        }

        public void LoadLevel()
        {
            bricks.Clear();
            powerUps.Clear();

            for (int y = 2; y <= 4; y++)
            {
                for (int x = 2; x < FieldWidth - 2; x += 2)
                {
                    int health;

                    if (Level == 1)
                        health = y == 2 ? 2 : 1;
                    else
                        health = random.Next(100) < 60 ? 2 : 1;

                    bricks.Add(new Brick(x, y, health));
                }
            }

            ball.Reset(paddle.X + paddle.Width / 2, paddle.Y - 1);
            ball.DirectionX = 1;
            ball.DirectionY = -1;
        }

        public void SpawnPowerUp(int x, int y)
        {
            if (random.Next(100) < 25)
            {
                PowerUpType type = random.Next(2) == 0
                    ? PowerUpType.Wide
                    : PowerUpType.ExtraLife;

                powerUps.Add(new PowerUp(x, y, type));
            }
        }

        public void LoseLife()
        {
            Lives--;

            powerUps.Clear();
            paddle.ResetWidth();

            ball.Reset(
                paddle.X + paddle.Width / 2,
                paddle.Y - 1
            );

            if (Lives <= 0)
            {
                IsRunning = false;
                return;
            }
        }

        public void CheckLevelComplete()
        {
            if (bricks.TrueForAll(b => b.IsDestroyed))
            {
                if (Level == 1)
                {
                    Level = 2;
                    LoadLevel();
                }
                else
                {
                    IsRunning = false;
                }
            }
        }
    }
}
