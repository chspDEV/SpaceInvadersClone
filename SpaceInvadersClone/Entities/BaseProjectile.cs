using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SpaceInvadersClone.World;

namespace SpaceInvadersClone.Entities
{
    public class BaseProjectile : GameObject
    {
        private float speed;
        private int direction;
        public bool IsActive { get; private set; }

        private float invertTime = .2f;
        private float counterToInvert = 0f;

        public BaseProjectile(Vector2 position, Texture2D texture, float speed, int direction)
            : base(position, texture)
        {
            this.speed = speed;
            this.direction = direction;
            this.IsActive = true;
            this.Scale = Vector2.One * 3f;
        }

        public void Deactivate() => IsActive = false;

        public override void Update(GameTime gameTime, Rectangle clientBounds)
        {
            
            float delta = (float)gameTime.ElapsedGameTime.TotalSeconds;
            Position += new Vector2(0, speed * direction * delta);

            if (counterToInvert < invertTime)
                counterToInvert += delta;
            else
            {
                counterToInvert = 0f;
            }
                    
            base.Update(gameTime, clientBounds);
            
            if (Position.Y < 0 || Position.Y > clientBounds.Height)
                IsActive = false;
        }
    }
}