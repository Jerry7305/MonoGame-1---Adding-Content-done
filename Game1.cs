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
           
            LeBronJames = Content.Load<Texture2D>("LeBron");
            Court = Content.Load<Texture2D>("Court2");
            Victor = Content.Load<Texture2D>350, 100, 400, 400);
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
            _spriteBatch.Draw(Court, new Vector2(0, 0), Color.White);
            _spriteBatch.Draw(LeBronJames, new Vector2(400, 130), Color.White);
            _spriteBatch.Draw(Victor, new Rectangle(350, 100, 400, 400), Color.White);
            

            _spriteBatch.End();

            base.Draw(gameTime);
        }
    }
}
