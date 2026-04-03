using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SpaceInvadersClone.Managers;

namespace SpaceInvadersClone.Entities
{
    public class EnemyController
    {
        private List<BaseEnemy> listEnemies = new List<BaseEnemy>();
        private int currentDirection = 1;
        private readonly int screenWidth;

        private const byte ENEMY_SPACING_X = 8;
        private const byte ENEMY_SPACING_Y = 12;
        private const float INITIAL_SPEED = 500f;

        private ScoreManager scoreManager;

        public bool AllDead => listEnemies.Count == 0;

        public EnemyController(int screenWidth, ScoreManager scoreManager)
        {
            this.screenWidth = screenWidth;
            this.scoreManager = scoreManager;
        }

        public void AddLine(int lineIndex, Texture2D texture, int points, Color projectileColor, Texture2D projectileTexture)
        {
            var bounds = new Vector2(texture.Width, texture.Height);

            for (int i = 0; i < 10; i++)
            {
                float x = 20 + i * (texture.Width + ENEMY_SPACING_X);
                float y = 100 + lineIndex * (texture.Height + ENEMY_SPACING_Y);

                var enemy = new BaseEnemy(
                    new Vector2(x, y),
                    ref texture,
                    INITIAL_SPEED,
                    lineIndex * 10 + i,
                    points,
                    bounds,
                    projectileTexture,
                    projectileColor
                );

                listEnemies.Add(enemy);
            }
        }

        public void Update(GameTime gameTime, Rectangle clientBounds)
        {
            MoveEnemies(gameTime);
            UpdateProjectiles(gameTime, clientBounds);
        }

        private void MoveEnemies(GameTime gameTime)
        {
            bool shouldStepDown = false;

            foreach (var enemy in listEnemies)
            {
                enemy.Logic(gameTime, currentDirection);

                var b = enemy.GetBounds();
                if (b.Right >= screenWidth || b.Left <= 0)
                    shouldStepDown = true;
            }

            if (shouldStepDown)
            {
                currentDirection *= -1;
                foreach (var enemy in listEnemies)
                    enemy.StepDown();
            }

            foreach (var enemy in listEnemies)
                enemy.Update(gameTime, enemy.GetBounds());
        }

        private void UpdateProjectiles(GameTime gameTime, Rectangle clientBounds)
        {
            foreach (var enemy in listEnemies)
                enemy.UpdateProjectiles(gameTime, clientBounds);
        }
        
        public bool CheckPlayerProjectileCollision(PlayerProjectile projectile)
        {
            bool killed = false;

            listEnemies.RemoveAll(enemy =>
            {
                if (!projectile.Rectangle.Intersects(enemy.Rectangle)) return false;

                projectile.Deactivate();
                scoreManager.AddPoints(enemy.Points);
                IncreaseAllSpeed();
                killed = true;
                return true;
            });

            return killed;
        }

        public List<EnemyProjectile> GetAllProjectiles()
        {
            var all = new List<EnemyProjectile>();
            foreach (var enemy in listEnemies)
                all.AddRange(enemy.Projectiles);
            return all;
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            foreach (var enemy in listEnemies)
            {
                spriteBatch.Draw(enemy.Texture, enemy.Rectangle, Color.White);
                enemy.DrawProjectiles(spriteBatch);
            }
        }

        private void IncreaseAllSpeed()
        {
            foreach (var enemy in listEnemies)
                enemy.IncreaseSpeed();
        }
    }
}