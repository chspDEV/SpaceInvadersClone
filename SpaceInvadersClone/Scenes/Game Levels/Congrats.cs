using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SpaceInvadersClone.Level;
using SpaceInvadersClone.Managers;

namespace SpaceInvadersClone.Scenes.Game_Levels
{
    public class Congrats : Scene
    {
        float count;
        const int MAX = 3;

        Background background { get; set; }

        public Congrats(Game game)
            : base(game)
        {
            this.background = new Background(Vector2.Zero, game.Content.Load<Texture2D>(@"Sprites/bgCongrats"));
        }

        public override void Update(GameTime gameTime)
        {
            count += gameTime.ElapsedGameTime.Milliseconds * 0.001f;
            if (count >= MAX)
                SceneManager.GetInstance(game).ChangeScene();
        }

        public override void Draw(SpriteBatch spriteBatch)
        {
            this.background.Draw(spriteBatch, game.Window.ClientBounds);
        }
    }
}
