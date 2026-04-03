using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace SpaceInvadersClone.Entities
{
    public class EnemyProjectile: BaseProjectile
    {
        private const float Speed = 200f;

        public EnemyProjectile(Vector2 position, Texture2D texture)
            : base(position, texture, Speed, 1) { }
    }
}