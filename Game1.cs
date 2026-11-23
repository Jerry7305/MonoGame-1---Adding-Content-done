using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace MonoGame_1___Adding_Content
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;

        Rectangle window;

        Texture2D dinoTexture;
        Texture2D leBronJamesTexture;
        Texture2D courtTexture;
        Texture2D victorTexture;
        Texture2D green1Texture;
        Texture2D green2Texture;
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
            this.Window.Title = "Jeremiah";

            _graphics.PreferredBackBufferWidth = window.Width;
            _graphics.PreferredBackBufferHeight = window.Height;
            _graphics.ApplyChanges();

            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);

            // TODO: use this.Content to load your game content here
           
            leBronJamesTexture = Content.Load<Texture2D>("LeBron");
            courtTexture = Content.Load<Texture2D>("Court2");
            victorTexture = Content.Load<Texture2D>("Victor");
            green1Texture = Content.Load<Texture2D>("Green1");
            green2Texture = Content.Load<Texture2D>("Green2");
        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            // TODO: Add your update logic here

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.Red); 

            // TODO: Add your drawing code here
            _spriteBatch.Begin();

            // _spriteBatch.Draw(dinoTexture, new Vector2(10, 10), Color.White);
            // _spriteBatch.Draw(dinoTexture, new Vector2(300, 10), Color.White);
            _spriteBatch.Draw(courtTexture, new Vector2(0, 0), Color.White);
            _spriteBatch.Draw(leBronJamesTexture, new Vector2(400, 130), Color.White);
            _spriteBatch.Draw(victorTexture, new Rectangle(225, 80, 400, 400), Color.White);
            _spriteBatch.Draw(green1Texture, new Vector2 (420, 110), Color.White);
            _spriteBatch.Draw(green2Texture, new Vector2(370, 185), Color.White);
            

            _spriteBatch.End();

            base.Draw(gameTime);
        }
    }
}
