using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;

namespace Monogame_4._5___Animating_With_Lists
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;
        Texture2D snowflakeTexture;
        Rectangle window;
        Random generator;
        List<Rectangle> snowFlakes;
        Vector2 snowflakeSpeed;

        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;

        }

        protected override void Initialize()
        {
            // TODO: Add your initialization logic here
            window = new Rectangle(0, 0, 800, 600);
            _graphics.PreferredBackBufferWidth = window.Width;
            _graphics.PreferredBackBufferHeight = window.Height;
            snowflakeSpeed = new Vector2(0, 10);
            _graphics.ApplyChanges();
            generator = new Random();
            Rectangle tempSnowflake;
            snowFlakes = new List<Rectangle>();
            for (int i = 0; i < 50; i++)
            {
                tempSnowflake = new Rectangle(generator.Next(window.Width), generator.Next(window.Height), 8, 8);
                snowFlakes.Add(tempSnowflake);
            }
            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);

            // TODO: use this.Content to load your game content here
            snowflakeTexture = Content.Load<Texture2D>("snowflake");
        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            Rectangle tempSnowflake;
            for (int i = 0; i < snowFlakes.Count; i++)
            {
                tempSnowflake = snowFlakes[i];
                tempSnowflake.Y += (int)snowflakeSpeed.Y;
                if (tempSnowflake.Y >= window.Height)
                {
                    tempSnowflake.Y = 0;
                    tempSnowflake.X = generator.Next (0, window.Width  - tempSnowflake.Width);
                }
                snowFlakes[i] = tempSnowflake;
                
            }
            // TODO: Add your update logic here

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.Black);
            // TODO: Add your drawing code here
            _spriteBatch.Begin();
            foreach (Rectangle snowFlake in snowFlakes)
                _spriteBatch.Draw(snowflakeTexture, snowFlake, Color.White);
            _spriteBatch.End();
            base.Draw(gameTime);
        }
    }
}
