using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace SpaceInvadersClone.Entities
{
    public class PlayerProjectile: BaseProjectile
    {
        private const float Speed = 800f;

        public PlayerProjectile(Vector2 position, Texture2D texture)
            : base(position, texture, Speed, -1) { }
        
        
    }
}

