using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;

namespace Topic_3___Animation_in_MonoGame
{
    public enum Screen
    {
        Intro,
        TribbleYard,
        EndScreen
    }
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;

        Rectangle window;

        Screen currentScreen;

        MouseState mouseState;

        Texture2D tribbleGreyTexture, tribbleBrownTexture, tribbleCreamTexture, tribbleOrangeTexture, spaceTexture;
        Texture2D tribble_intro, introBackground, endScreen;

        Rectangle tribbleGreyRect, tribbleBrownRect, tribbleCreamRect, tribbleOrangeRect, tribbleIntro;
        Vector2 tribbleGreySpeed, tribbleBrownSpeed, tribbleCreamSpeed, tribbleOrangeSpeed;
        SoundEffect tribbleCoo;

        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
        }

        protected override void Initialize()
        {
            // TODO: Add your initialization logic here

            Random generator = new Random();
            
            currentScreen = Screen.Intro;

            window= new Rectangle(0, 0, 800, 600);
            _graphics.PreferredBackBufferWidth = window.Width;
            _graphics.PreferredBackBufferHeight = window.Height;
            _graphics.ApplyChanges();

           

            tribbleGreySpeed = new Vector2(generator.Next(1, 10), generator.Next(1, 10));
            tribbleBrownSpeed = new Vector2(generator.Next(1,10), generator.Next(1,10));
            tribbleCreamSpeed = new Vector2(generator.Next(1,10), generator.Next(1,10));
            tribbleOrangeSpeed = new Vector2(generator.Next(1,10), generator.Next(1,10));


            tribbleGreyRect = new Rectangle(generator.Next(window.Width - 100), generator.Next(window.Height-100), 100, 100);
            tribbleBrownRect = new Rectangle(generator.Next(window.Width-100), generator.Next(window.Height - 100), 100, 100);
            tribbleCreamRect = new  Rectangle(generator.Next(window.Width-100), generator.Next(window.Height - 100), 100, 100);
            tribbleOrangeRect = new Rectangle(generator.Next(window.Width-100), generator.Next(window.Height - 100), 100, 100);



            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);

            // TODO: use this.Content to load your game content here

            tribbleGreyTexture = Content.Load<Texture2D>("tribbleGrey");
            tribbleBrownTexture = Content.Load<Texture2D>("tribbleBrown");
            tribbleCreamTexture = Content.Load<Texture2D>("tribbleCream");
            tribbleOrangeTexture = Content.Load<Texture2D>("tribbleOrange");
            spaceTexture = Content.Load<Texture2D>("space");
            tribble_intro = Content.Load<Texture2D>("tribble_intro");
            endScreen = Content.Load<Texture2D>("End");


            tribbleCoo = Content.Load<SoundEffect>("tribble_coo");
        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            // TODO: Add your update logic here

            mouseState = Mouse.GetState();

            if (currentScreen == Screen.Intro)
            {
                if (mouseState.LeftButton == ButtonState.Pressed)
                {
                    currentScreen = Screen.TribbleYard;
                }
            }

            else if (currentScreen == Screen.TribbleYard)
            {
                tribbleBrownRect.X += (int)tribbleBrownSpeed.X;
                if (tribbleBrownRect.Right > window.Width || tribbleBrownRect.Left < 0)
                {
                    tribbleBrownSpeed.X *= -1;
                    tribbleCoo.Play();
                }
                tribbleBrownRect.Y += (int)tribbleBrownSpeed.Y;
                if (tribbleBrownRect.Bottom > window.Height || tribbleBrownRect.Top < 0)
                {
                    tribbleBrownSpeed.Y *= -1;
                    tribbleCoo.Play();
                }

                    //

                    tribbleGreyRect.X += (int)tribbleGreySpeed.X;
                if (tribbleGreyRect.Right > window.Width || tribbleGreyRect.Left < 0)
                {
                    tribbleGreySpeed.X *= -1;
                    tribbleCoo.Play();
                }
                tribbleGreyRect.Y += (int)tribbleGreySpeed.Y;
                if (tribbleGreyRect.Bottom > window.Height || tribbleGreyRect.Top < 0)
                {
                    tribbleGreySpeed.Y *= -1;
                    tribbleCoo.Play();
                }

                //

                tribbleCreamRect.X += (int)tribbleCreamSpeed.X;
                if (tribbleCreamRect.Right > window.Width || tribbleCreamRect.Left < 0)
                {
                    tribbleCreamSpeed.X *= -1;
                    tribbleCoo.Play();
                }
                tribbleCreamRect.Y += (int)tribbleCreamSpeed.Y;
                if (tribbleCreamRect.Bottom > window.Height || tribbleCreamRect.Top < 0)
                {
                    tribbleCreamSpeed.Y *= -1;
                    tribbleCoo.Play();
                }

                //

                tribbleOrangeRect.X += (int)tribbleOrangeSpeed.X;
                if (tribbleOrangeRect.Right > window.Width || tribbleOrangeRect.Left < 0)
                {
                    tribbleOrangeSpeed.X *= -1;
                    tribbleCoo.Play();
                }
                tribbleOrangeRect.Y += (int)tribbleOrangeSpeed.Y;
                if (tribbleOrangeRect.Bottom > window.Height || tribbleOrangeRect.Top < 0)
                {
                    tribbleOrangeSpeed.Y *= -1;
                    tribbleCoo.Play();
                }
            }

            if (currentScreen == Screen.TribbleYard)
            {
                if (mouseState.RightButton == ButtonState.Pressed)
                {
                    currentScreen = Screen.EndScreen;
                }
            }
            
            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);

            // TODO: Add your drawing code here
            _spriteBatch.Begin();

            if(currentScreen == Screen.Intro)
            {
                _spriteBatch.Draw(tribble_intro, window, Color.White);
            }
            else if (currentScreen == Screen.TribbleYard)
            {
                _spriteBatch.Draw(spaceTexture, window, Color.White);
                _spriteBatch.Draw(tribbleGreyTexture, tribbleGreyRect, Color.White);
                _spriteBatch.Draw(tribbleBrownTexture, tribbleBrownRect, Color.White);
                _spriteBatch.Draw(tribbleCreamTexture, tribbleCreamRect, Color.White);
                _spriteBatch.Draw(tribbleOrangeTexture, tribbleOrangeRect, Color.White);
            }
            else
            {
                 if (currentScreen == Screen.EndScreen)
                 {
                    _spriteBatch.Draw(endScreen, window, Color.White);
                 }
            }


                _spriteBatch.End();

            base.Draw(gameTime);
        }
    }
}
