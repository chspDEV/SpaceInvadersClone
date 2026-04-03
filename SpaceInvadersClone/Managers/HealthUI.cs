using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace SpaceInvadersClone.Managers
{
    public class HealthUI
    {
        private int currentHP;
        private SpriteFont font;
        private Vector2 position;
        
        public HealthUI(Game game, Vector2 position)
        {
            this.currentHP    = 3;
            this.position = position;
            this.font     = game.Content.Load<SpriteFont>(@"Fonts/Arial");
        }

        public void UpdateHealth(int points)
        {
            currentHP = points;
            if (currentHP < 0) currentHP = 0;
        }

        public void Reset()
        {
            currentHP = 3;
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            spriteBatch.DrawString(font, $"HEALTH: {currentHP}", position, Color.White);
        }
    }
}