using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.Security.Principal;

namespace Monogame_Topic_2
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;
        //Rectangle window;
        Random random = new Random();
        Texture2D explorer;
        Texture2D tiger;
        Texture2D lemur;
        List<Texture2D> backgroundTextures;
        List<Texture2D> animalTextures = new List<Texture2D>();
        List<Texture2D> objectTextures = new List<Texture2D>();
        List<Vector2> positions = new List<Vector2>();
        List<float> sizes = new List<float>();
        List<float> opacities = new List<float>();
        int backgroundIndex = 0;
        SpriteFont font;
        int score = 0;
        MouseState previousMouse;

        Rectangle window;

        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
        }

        protected override void Initialize()
        {
            // TODO: Add your initialization logic here
            backgroundTextures = new List<Texture2D>();
            window = new Rectangle(0, 0, 800, 600);
            _graphics.PreferredBackBufferWidth = window.Width;
            _graphics.PreferredBackBufferHeight = window.Height;
            _graphics.ApplyChanges();
            backgroundIndex = 0;
            

            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);
            animalTextures.Add(Content.Load<Texture2D>("Textures/lemur"));
            animalTextures.Add(Content.Load<Texture2D>("Textures/tiger"));
            animalTextures.Add(Content.Load<Texture2D>("Textures/explorer"));
            font = Content.Load<SpriteFont>("Fonts/Arial");
            for (int i = 1; i <= 5; i++)
                backgroundTextures.Add(Content.Load<Texture2D>("BackGrounds/Jungle" + i));
            

            // TODO: use this.Content to load your game content here
        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();
            MouseState mouse = Mouse.GetState();
            int scrollChange = mouse.ScrollWheelValue - previousMouse.ScrollWheelValue;
        if (scrollChange > 0)
            {
                backgroundIndex++;
                if (backgroundIndex >= backgroundTextures.Count)
                    backgroundIndex = 0;
            }
        else if (scrollChange < 0)
            {
                backgroundIndex--;
                if (backgroundIndex < backgroundTextures.Count)
                    backgroundIndex = 0;
            }
        if (mouse.LeftButton == ButtonState.Pressed && previousMouse.LeftButton == ButtonState.Released)
            {
                
                sizes.Add((float)(random.NextDouble() * 1.5 + 0.5));
                opacities.Add((float)random.NextDouble());
                int index = random.Next(0, animalTextures.Count);
                objectTextures.Add(animalTextures[index]);

                Vector2 pos = new Vector2(random.Next(0, GraphicsDevice.Viewport.Width), random.Next(0, GraphicsDevice.Viewport.Height));
                positions.Add(pos);
            }
            if (mouse.RightButton == ButtonState.Pressed && previousMouse.RightButton == ButtonState.Released)
            {
                if  (positions.Count > 0)
                {
                    positions.RemoveAt(positions.Count - 1);
                    objectTextures.RemoveAt(objectTextures.Count - 1);
                    sizes.RemoveAt(sizes.Count - 1);
                    opacities.RemoveAt(opacities.Count - 1);
                }
            }
            // TODO: Add your update logic here
            previousMouse = mouse;
                base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            Rectangle screen = new Rectangle(0, 0, GraphicsDevice.Viewport.Width, GraphicsDevice.Viewport.Height);
            _spriteBatch.Begin();
            
            _spriteBatch.Draw(backgroundTextures[backgroundIndex], screen, Color.White);
            for (int i = 0; i < positions.Count; i++)
            {
                _spriteBatch.Draw(objectTextures[i], positions[i], null,  Color.White * opacities[i], 0f, Vector2.Zero, sizes[i], SpriteEffects.None, 0f);
            }
            _spriteBatch.DrawString(font, "LMB: Spawn animal | RMB: Remove animal | Scroll: Change Background", new Vector2(10, 10), Color.Black);
            _spriteBatch.End();
            // TODO: Add your drawing code here

            base.Draw(gameTime);
        }
    }
}
