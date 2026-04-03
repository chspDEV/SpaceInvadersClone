using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SpaceInvadersClone.World;

namespace SpaceInvadersClone.Entities
{
    public class BaseEnemy : GameObject
    {
        public int ID { get; set; }
        public int Points { get; set; }

        private Vector2 bounds;
        
        private float horizontalSpeed;
        
        private const float VerticalStep = 16f;
        private  float timeToMove = 1f;
        private const float ATTACK_CHANCE = 25f;
        private float currentCountToMove = 0f;
        
        private Texture2D projectileTexture;

        public Color projectileColor = Color.Red;
        public List<EnemyProjectile> Projectiles { get; }

        public BaseEnemy(Vector2 position, ref Texture2D texture, float horizontalSpeed, int id, 
            int pointsValue, Vector2 bounds, Texture2D projectileTexture, Color projectileColor)
            : base(position, texture)
        {
            this.ID = id;
            this.Points = pointsValue;
            this.bounds = bounds;
            this.Projectiles = new List<EnemyProjectile>(3);
            this.horizontalSpeed = horizontalSpeed;
            this.projectileTexture = projectileTexture;
            this.projectileColor = projectileColor;
        }
        
        public void Logic(GameTime gameTime, int direction)
        {
            if (currentCountToMove < timeToMove)
            {
                currentCountToMove += (float)gameTime.ElapsedGameTime.TotalSeconds;
                return;
            }

            Random rand = new();
            
            if (rand.Next(100) < ATTACK_CHANCE)
            {
                Vector2 spawnPosition = new Vector2(Position.X + Texture.Width / 2, Position.Y + projectileTexture.Height + 2 );
                EnemyProjectile p = new EnemyProjectile(spawnPosition, projectileTexture);
                Projectiles.Add(p);
            }

            currentCountToMove = 0f;
            float delta = (float)gameTime.ElapsedGameTime.TotalSeconds;
            Position += new Vector2(horizontalSpeed * direction * delta, 0);
        }
        
        public void StepDown()
        {
            if (currentCountToMove < timeToMove)
            {
                return;
            }
            
            Position += new Vector2(0, VerticalStep);
        }
        
        public void UpdateProjectiles(GameTime gameTime, Rectangle clientBounds)
        {
            Projectiles.RemoveAll(p => !p.IsActive);

            foreach (var p in Projectiles)
            {
                p.Update(gameTime, clientBounds);
            }
        }

        public void IncreaseSpeed()
        {
            timeToMove *= 0.95f;
        }
        
        public Rectangle GetBounds()
        {
            return new Rectangle((int)Position.X, (int)Position.Y, (int)bounds.X, (int)bounds.Y);
        }
        
        public void DrawProjectiles(SpriteBatch spriteBatch)
        {
            foreach (var p in Projectiles)
            {
                spriteBatch.Draw(p.Texture,
                    p.Rectangle,
                    projectileColor);
            }
        }
    }
}