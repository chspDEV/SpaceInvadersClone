using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace SpaceInvadersClone.Scenes
{
    public abstract class Scene 
    {
        protected Game game;

        public Scene(Game game)
        {            
            this.game = game;
        }

        public virtual void Update(GameTime gameTime)
        {
        }

        public virtual void Draw(SpriteBatch spriteBatch)
        {
        }
    }
}
