using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SpaceInvadersClone.Entities;
using SpaceInvadersClone.Managers;

namespace SpaceInvadersClone.Scenes.Game_Levels
{
    public abstract class BaseLevel : Scene
    {
        public Player Player { get; set; }
        public ScoreManager ScoreManager { get; set; }
        public HealthUI HealthUi { get; set; }

        public List<Wall> walls;

        public BaseLevel(Game game) : base(game)
        {   
            this.ScoreManager = new ScoreManager(game, new Vector2(10, 10));
            this.HealthUi = new HealthUI(game, new Vector2(10, 30));
            
            this.Player = new Player(new Vector2((game.Window.ClientBounds.Width - 200) / 2f,
                                                 (game.Window.ClientBounds.Height - 50)),
                                        game.Content.Load<Texture2D>(@"Sprites/player"),
                                game.Content.Load<Texture2D>(@"Sprites/projectile"),
                                        new Vector2(300, 0));
            
            walls = new List<Wall>();
            Texture2D texBloco = game.Content.Load<Texture2D>("Sprites/block");

            Random r = new Random();
            
            
            for (int i = 0; i < 5; i++) {
                walls.Add(new Wall(new Vector2(50 + (i * 150), 400), texBloco, 25, 10, (WallPattern)r.Next(3)));
            }
        }

        public override void Update(GameTime gameTime)
        {
            this.Player.Update(gameTime, game.Window.ClientBounds);
            
        }

        public override void Draw(SpriteBatch spriteBatch)
        {
            this.Player.Draw(spriteBatch);
            this.Player.DrawProjectiles(spriteBatch);
            this.ScoreManager.Draw(spriteBatch);
            this.HealthUi.Draw(spriteBatch);

            foreach (var w in walls)
            {
                w.Draw(spriteBatch);
            }
        }
    }
}
