using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace SpaceInvadersClone.Entities
{
    public class Wall
    {
        private List<Block> blocks;
        private Texture2D textureBlock;

        public Wall(Vector2 initialPos, Texture2D textura, int column, int row, WallPattern pattern)
        {
            this.textureBlock = textura;
            this.blocks = new List<Block>();

            for (int x = 0; x < column; x++)
            {
                for (int y = 0; y < row; y++)
                {
                    switch (pattern)
                    {
                        case WallPattern.Chess:
                            if (x % 2 > 0 && y % 2 > 0 && y > 0 && x < column - 1 && y < row - 1) continue;
                            break;
                        case WallPattern.Solid:
                            break;
                        case WallPattern.Triangle:
                            int margin = (int)((row - 1 - y) * ((float)column / row) * 0.4f);
                            if (x < margin || x > column - 1 - margin) continue;
                            break;
                        default: 
                            break;
                    }

                    var pos = new Vector2(
                        initialPos.X + (x * 4),
                        initialPos.Y + (y * 4)
                    );
                    blocks.Add(new Block(pos, textureBlock));
                }
            }
        }
        public void Update(GameTime gameTime, Rectangle bounds)
        {
            for (int i = blocks.Count - 1; i >= 0; i--)
            {
                if (!blocks[i].IsActive)
                    blocks.RemoveAt(i);
            }
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            foreach (var b in blocks)
            {
                b.Draw(spriteBatch);
            }
        }
        
        public void CheckCollision(BaseProjectile projectile)
        {
            blocks.RemoveAll(p => !p.IsActive);
            
            foreach (var b in blocks)
            {
                if (b.Collision(projectile))
                {
                    b.Deactive();
                    projectile.Deactivate(); 
                    break; 
                }
            }
        }
    }

    public enum WallPattern
    {
        Chess,
        Solid,
        Triangle
    }
}