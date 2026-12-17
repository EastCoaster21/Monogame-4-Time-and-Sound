using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace Monogame_4_Time_and_Sound
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;
        Rectangle window;
        SpriteFont timeFont;
        float seconds;
        MouseState mouseState;
        SoundEffect explode;
        SoundEffectInstance explodeInstance;
        Texture2D explosion;
        bool exploded;
        Texture2D bomb;
        Rectangle bombRec;
        Texture2D pliers;


        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;

        }

        protected override void Initialize()
        {
            // TODO: Add your initialization logic here
            window = new Rectangle(0, 0, 800, 500);
            _graphics.PreferredBackBufferWidth = window.Width;
            _graphics.PreferredBackBufferHeight = window.Height;
            this.Window.Title = "Bomb Panic!";
            window = new Rectangle(0, 0, 800, 500);
            bombRec = new Rectangle(50, 50, 700, 400);
            seconds = 0;
            exploded = false;

            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);

            bomb = Content.Load<Texture2D>("bomb");
            pliers = Content.Load<Texture2D>("pliers");
            timeFont = Content.Load<SpriteFont>("BombFont");
            explosion = Content.Load<Texture2D>("explosion");
            explode = Content.Load<SoundEffect>("explode");
            explodeInstance = explode.CreateInstance();

        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            mouseState = Mouse.GetState();

            if (exploded == false)
            {
                seconds += (float)gameTime.ElapsedGameTime.TotalSeconds;

                if (mouseState.LeftButton == ButtonState.Pressed)
                {
                    seconds = 0f;
                }

                if (seconds >= 15)
                {
                    exploded = true;
                    explodeInstance.Play();
                }
            }

            //if (exploded && explodeInstance.State == SoundState.Stopped)
            //{
            //    Exit();
            //}

            //seconds += (float)gameTime.ElapsedGameTime.TotalSeconds;

            //if (mouseState.LeftButton == ButtonState.Pressed)
            //{
            //    seconds = 0f;
            //}

            //if (seconds >= 10)
            //{
            //    Exit();
            //}

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.White);
            _spriteBatch.Begin();

            _spriteBatch.Draw(bomb, bombRec, Color.White);

            _spriteBatch.DrawString(timeFont,(10 - seconds).ToString("00.0"),new Vector2(270, 200),Color.Black);

            if (exploded == false)
            {
                _spriteBatch.Draw(bomb, bombRec, Color.White);

                _spriteBatch.DrawString(timeFont,(15 - seconds).ToString("00.0"),new Vector2(270, 200),Color.Black);
            }
            else
            {
                _spriteBatch.Draw(explosion, bombRec, Color.White);
            }
            _spriteBatch.End();
            base.Draw(gameTime);
        }
    }
}
