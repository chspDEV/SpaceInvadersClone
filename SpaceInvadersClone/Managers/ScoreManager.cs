using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace SpaceInvadersClone.Managers
{
    public class ScoreManager
    {
        private int score;
        private SpriteFont font;
        private Vector2 position;

        public int Score => score;

        public ScoreManager(Game game, Vector2 position)
        {
            this.score    = 0;
            this.position = position;
            this.font     = game.Content.Load<SpriteFont>(@"Fonts/Arial");
        }

        public void AddPoints(int points)
        {
            score += points;
        }

        public void Reset()
        {
            score = 0;
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            spriteBatch.DrawString(font, $"SCORE: {score}", position, Color.White);
        }
    }
}