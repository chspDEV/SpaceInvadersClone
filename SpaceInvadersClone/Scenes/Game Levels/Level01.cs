using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SpaceInvadersClone.Entities;
using SpaceInvadersClone.Level;
using SpaceInvadersClone.Managers;

namespace SpaceInvadersClone.Scenes.Game_Levels
{
    public class Level01 : BaseLevel
{
    private EnemyController enemyController;
    private Background background;

    public Level01(Game game) : base(game)
    {
        background = new Background(Vector2.Zero, game.Content.Load<Texture2D>(@"Sprites/background"));

        var greenTexture = game.Content.Load<Texture2D>(@"Sprites/green");
        var projectileTexture = game.Content.Load<Texture2D>(@"Sprites/projectile");

        enemyController = new EnemyController(game.Window.ClientBounds.Width, ScoreManager);
        enemyController.AddLine(0, greenTexture, 10, Color.LimeGreen, projectileTexture);
        enemyController.AddLine(1, greenTexture, 10, Color.LimeGreen, projectileTexture);
    }

    public override void Update(GameTime gameTime)
    {
        if (enemyController.AllDead)
            SceneManager.GetInstance(game).ChangeScene();

        enemyController.Update(gameTime, game.Window.ClientBounds);
        CheckProjectileCollision();

        base.Update(gameTime);
    }

    private void CheckProjectileCollision()
    {
        foreach (var projectile in Player.Projectiles)
        {
            if (!projectile.IsActive) continue;
            enemyController.CheckPlayerProjectileCollision(projectile);
        }

        foreach (var projectile in enemyController.GetAllProjectiles())
        {
            if (!projectile.IsActive) continue;
            CheckPlayerTakeDamage(projectile);
            CheckWallCollision(projectile);
        }
    }

    private void CheckPlayerTakeDamage(EnemyProjectile projectile)
    {
        if (!projectile.Rectangle.Intersects(Player.Rectangle)) return;

        projectile.Deactivate();
        var isDead = Player.TakeDamage();
        HealthUi.UpdateHealth(Player.Health);

        if (isDead) SceneManager.GetInstance(game).DeathScene();
    }

    private void CheckWallCollision(EnemyProjectile projectile)
    {
        foreach (var w in walls)
            w.CheckCollision(projectile);
    }

    public override void Draw(SpriteBatch spriteBatch)
    {
        background.Draw(spriteBatch, game.Window.ClientBounds);
        enemyController.Draw(spriteBatch);
        base.Draw(spriteBatch);
    }
}
}
