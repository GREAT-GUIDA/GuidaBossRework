using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.GameContent;
using GuidaSharedCode;

namespace GuidaBossRework.Content.BoC {
    public class BoCProjectile : ModProjectile {
        public TrailParticle lightTrail;
        public float trailLen;
        public float shine = 1;

        // ai[0] == 0: 红黑配色 (腐败鲜血)
        // ai[0] == 1: 红白配色 (神经白骨)
        public ref float ColorType => ref Projectile.ai[0];

        public override void SetStaticDefaults() {
        }

        public override void SetDefaults() {
            Projectile.width = 16;
            Projectile.height = 16;
            Projectile.hostile = true;
            Projectile.friendly = false;
            Projectile.tileCollide = false; // 穿墙，保持压迫感
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 300; // 存活 5 秒
            shine = 1;
        }

        public override void AI() {
            // 弹幕自转，或者使其朝向速度方向
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;

            // 细腻的拖尾粉尘效果
            /*if (Main.rand.NextBool(2)) {
                int mainDust = DustID.Blood; // 基础血色
                int secondaryDust = ColorType == 0f ? DustID.Obsidian : DustID.WhiteTorch; // 黑色 或 亮白色

                // 随机交替生成主粉尘和副粉尘
                int chosenDust = Main.rand.NextBool() ? mainDust : secondaryDust;

                Dust dust = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, chosenDust);
                dust.noGravity = true;
                // 让粉尘的移动带有粘稠感，稍微向后飘散
                dust.velocity = Projectile.velocity * -0.3f + Main.rand.NextVector2Circular(1f, 1f);
                dust.scale = Main.rand.NextFloat(1.2f, 1.8f);
            }*/
            trailLen = 10;

            if (lightTrail == null || !lightTrail.IsAlive) lightTrail = ParticleManager.Instance.NewParticle<TrailParticle>(Projectile.Center, Vector2.Zero);
            var len = trailLen;
            var projectileTexture = TextureAssets.Projectile[Type].Value;
            lightTrail.SetUp((int)len, projectileTexture, projectileTexture.Bounds, BlendState.Additive, 0.5f, Projectile.scale * 1.05f);
            lightTrail.type = 2;
            lightTrail.trailAfterImage = 0;
            lightTrail.color = Color.Red;
            lightTrail.SetState(Projectile);

            if (lightTrail.trailEnd < len) lightTrail.trailEnd++;
            lightTrail.trailStart = 0;
            if (shine >= 0) shine *= 0.98f;

        }

        // 自定义绘制，渲染残影和双色光晕
        public override bool PreDraw(ref Color lightColor) {
            var spriteBatch = Main.spriteBatch;
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Vector2 origin = new Vector2(texture.Width, texture.Height) * 0.5f;

            Color outlineColor = ColorType == 0f ? new Color(255, 0, 0, 255) : new Color(255, 0, 0, 255);

            

            if (ColorType == 0f) {
                for (int i = 0; i < 4; i++) {
                    Vector2 offset = (MathHelper.TwoPi * i / 4f).ToRotationVector2() * 2f;
                    spriteBatch.Draw(texture, Projectile.Center - Main.screenPosition + offset, null, outlineColor, Projectile.rotation, origin, Projectile.scale, SpriteEffects.None, 0);
                }
                spriteBatch.EndAndBeginAlpha();
                spriteBatch.Draw(texture, Projectile.Center - Main.screenPosition, null, Color.Lerp(Color.White, lightColor, 0.7f) * 1f, Projectile.rotation, origin, Projectile.scale, SpriteEffects.None, 0);
                spriteBatch.EndAndBeginAdd();
                spriteBatch.Draw(texture, Projectile.Center - Main.screenPosition, null, Color.White * shine, Projectile.rotation, origin, Projectile.scale, SpriteEffects.None, 0);
                spriteBatch.Draw(texture, Projectile.Center - Main.screenPosition, null, Color.White * shine, Projectile.rotation, origin, Projectile.scale, SpriteEffects.None, 0);
                spriteBatch.EndAndBeginDefault();
            }
            if (ColorType == 1f) {
                for (int i = 0; i < 6; i++) {
                    Vector2 offset = (MathHelper.TwoPi * i / 6f).ToRotationVector2() * 3f;
                    spriteBatch.Draw(texture, Projectile.Center - Main.screenPosition + offset, null, outlineColor, Projectile.rotation, origin, Projectile.scale, SpriteEffects.None, 0);
                }
                spriteBatch.EndAndBeginAlpha();
                spriteBatch.Draw(texture, Projectile.Center - Main.screenPosition, null, Color.Black, Projectile.rotation, origin, Projectile.scale * 0.96f, SpriteEffects.None, 0);
            }
            return false;
        }
    }
}