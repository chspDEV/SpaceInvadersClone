#define AUTOMATIC

using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using SpaceInvadersClone.World;

namespace SpaceInvadersClone.Entities
{
    public class Player : GameObject
    {
        public Vector2 Speed { get; set; }
        public int Health { get; set; }
        private bool isDead = false;
        
        //tiro
        private const float TIME_TO_SHOOT = 1f;
        private float currentCountToShoot = 0f;
        private Texture2D projectileTexture;
        public List<PlayerProjectile> Projectiles { get; }


        public Player(Vector2 position, Texture2D texture, Texture2D projectileTexture,Vector2 speed)
            : base(position, texture)
        {
            this.Speed = speed;
            Health = 3;
            this.Projectiles = new List<PlayerProjectile>(5);
            this.projectileTexture = projectileTexture;
        }

        public override void Update(GameTime gameTime, Rectangle clientBounds)
        {
            if (isDead) return;
            
            CheckBounds(clientBounds);
            InputMovement(gameTime);
            InputShoot(gameTime);
            UpdateProjectiles(gameTime, clientBounds);

            base.Update(gameTime, clientBounds);
        }

        private void CheckBounds(Rectangle clientBounds)
        {
            if (Position.X < 0)
                Position = new Vector2(0, Position.Y);
            else if (Position.X > clientBounds.Width - this.Texture.Width)
                Position = new Vector2(clientBounds.Width  - this.Texture.Width, Position.Y);
        }

        private void UpdateProjectiles(GameTime gameTime, Rectangle clientBounds)
        {
            Projectiles.RemoveAll(p => !p.IsActive);

            foreach (var p in Projectiles)
            {
                p.Update(gameTime, clientBounds);
            }
        }

        private void InputMovement(GameTime gameTime)
        {
            if (isDead) return;
            
            if (Keyboard.GetState().IsKeyDown(Keys.Left))
                this.Position -= this.Speed * gameTime.ElapsedGameTime.Milliseconds * 0.001f;
            else if (Keyboard.GetState().IsKeyDown(Keys.Right))
                this.Position += this.Speed * gameTime.ElapsedGameTime.Milliseconds * 0.001f;
        }

        private void InputShoot(GameTime gameTime)
        {
            if (currentCountToShoot < TIME_TO_SHOOT)
            {
                currentCountToShoot += (float)gameTime.ElapsedGameTime.TotalSeconds;
                return;
            }

            if (Keyboard.GetState().IsKeyDown(Keys.Z) || Keyboard.GetState().IsKeyDown(Keys.Space))
            {
                currentCountToShoot = 0f;
                
                Vector2 spawnPosition = new Vector2(Position.X + Texture.Width / 2, Position.Y );
                PlayerProjectile p = new PlayerProjectile(spawnPosition, projectileTexture);
                Projectiles.Add(p);
            }
        }

        public bool TakeDamage()
        {
            if (isDead) return true;
            
            Health --;
            
            if (Health <= 0)
            {
                Die();
                return true;
            }

            return false;
        }

        void Die()
        {
            isDead = true;
        }

        public void DrawProjectiles(SpriteBatch spriteBatch)
        {
            foreach (var p in Projectiles)
            {
                spriteBatch.Draw(p.Texture,
                    p.Rectangle,
                    Color.White);
            }
        }
    }
}
