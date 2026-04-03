using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SpaceInvadersClone.World;

namespace SpaceInvadersClone.Entities
{
    public class Block : GameObject
    {
        public bool IsActive { get; set; } = true;

        public Block(Vector2 position, Texture2D texture) 
            : base(position, texture)
        {
            this.Scale = Vector2.One; 
        }
        
        public void Deactive() => IsActive = false;
    }
}