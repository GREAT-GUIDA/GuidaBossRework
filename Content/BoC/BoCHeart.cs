using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.Audio;
using Microsoft.Xna.Framework.Graphics;
using Terraria.GameContent;
using GuidaBossRework.Content.Particles;
using GuidaSharedCode;
using Microsoft.Xna.Framework.Graphics.PackedVector;

namespace GuidaBossRework.Content.BoC {
    public class BoCHeart : ModProjectile {
        // ai[0]: 存活计时器
        public ref float Timer => ref Projectile.ai[0];

        public Vector2 visualScaleXY = Vector2.One;
        public float opacity = 0f;

        public override void SetDefaults() {
            Projectile.width = 30;
            Projectile.height = 30;
            Projectile.hostile = false;
            Projectile.friendly = false;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 180;
        }

        public override void AI() {
            Timer++;

            // 1. 平滑淡入
            if (opacity < 1f) {
                opacity += 0.01f;
            }

            float beatCycle = Timer % 30;

            if (beatCycle == 0) {
                SpawnBloodBurst(3);

                var tc = ParticleManager.Instance.NewParticle<TwistCircleParticle>(Projectile.Center, Projectile.velocity * 0.9f);
                tc.size *= 0.5f;
                tc.strength = 0.3f;
                tc.time = (int)(tc.time * 0.9f);
            }

            float pulse = GuidaUtils.Smoothstep(0, 6, beatCycle) - GuidaUtils.Smoothstep(6, 24, beatCycle);

            float scaleX = 1f - pulse * 0.10f;
            float scaleY = 1f + pulse * 0.10f;
            float overallVolume = 1f + pulse * 0.10f;

            visualScaleXY = new Vector2(scaleX, scaleY) * overallVolume;

            if (Projectile.timeLeft < 60) {
                Projectile.rotation = Main.rand.NextFloat(-0.1f, 0.1f);
                visualScaleXY *= 1 + Main.rand.NextFloat(-0.1f, 0.1f) + GuidaUtils.Smoothstep(60, -60, Projectile.timeLeft) * 0.5f;
            }

            ScreenEffectSystem.AddGlow(Projectile.Center, BoCNPC.bocRed2, 1.8f, 0.9f * opacity);
        }

        private void SpawnBloodBurst(int count) {
            if (Main.netMode == NetmodeID.Server) return;

            for (int i = 0; i < count; i++) {
                var pt = ParticleManager.Instance.NewParticle<BloodParticle>(Projectile.Center + Main.rand.NextVector2Square(-5, 5), Vector2.Zero);
                pt.timeLeft = 40;
                pt.scale = 0.8f + Main.rand.NextFloat(0.8f);
                var rnd = Main.rand.NextFloat();
                pt.color = Color.Lerp(Color.White, new Color(100, 100, 100), rnd);
                pt.velocity = Main.rand.NextVector2Circular(4, 4);

                if (Main.rand.Next(2) == 0) {
                    var pt2 = ParticleManager.Instance.NewParticle<BloodParticle>(pt.position + pt.velocity * 4f, Vector2.Zero);
                    pt2.timeLeft = pt.timeLeft;
                    pt2.frame = pt.frame;
                    pt2.scale = pt.scale;
                    pt2.color = pt.color;
                    pt2.velocity = pt.velocity;
                    if (Main.rand.Next(2) == 0) pt.light = 0.1f;
                }
            }
        }

        public override void OnKill(int timeLeft) {
            SoundEngine.PlaySound(SoundID.NPCDeath11, Projectile.Center);
            for (int i = 0; i < 6; i++) {
                var gore = Gore.NewGoreDirect(Projectile.GetSource_FromAI(), Projectile.position, new Vector2(Main.rand.Next(-30, 31) * 0.2f, Main.rand.Next(-30, 31) * 0.2f), 392 + i % 4, 0.8f);
                gore.timeLeft /= 10;
                gore.alpha += 20;
            }
            if (Main.netMode != NetmodeID.Server) {
                var tc = ParticleManager.Instance.NewParticle<TwistCircleParticle>(Projectile.Center, Vector2.Zero);
                tc.size *= 1f;
                tc.strength = 0.1f;
                tc.time = (int)(tc.time * 0.8f);

                SpawnBloodBurst(25);

                var pt = ParticleManager.Instance.NewParticle<EnemyHitEffectParticle>(Projectile.Center, Vector2.Zero);
                pt.scale *= 1f;
            }

            if (Main.netMode != NetmodeID.MultiplayerClient) {
                int projCount = 12;
                float speed = 5f;
                float baseAngleOffset = Main.rand.NextFloat(MathHelper.TwoPi);

                for (int i = 0; i < projCount; i++) {
                    float angle = baseAngleOffset + (MathHelper.TwoPi / projCount) * i;
                    Vector2 velocity = angle.ToRotationVector2() * speed;

                    Projectile.NewProjectile(Projectile.GetSource_Death(), Projectile.Center, velocity,
                        ModContent.ProjectileType<BoCProjectile>(), 15, 0, Main.myPlayer, 0f);
                }
            }
        }

        public override bool PreDraw(ref Color lightColor) {
            Texture2D texture = TextureAssets.Projectile[Type].Value;
            Vector2 drawPos = Projectile.Center - Main.screenPosition;
            int frameHeight = texture.Height / Main.projFrames[Type];
            Vector2 origin = new Vector2(texture.Width / 2, frameHeight / 2);

            // 绘制的缩放应用我们计算出来的 Vector2
            Vector2 scale = Projectile.scale * visualScaleXY;

            // 1. 底部辉光
            Main.spriteBatch.EndAndBeginAdd();
            Main.spriteBatch.Draw(ModAsset.TexGlow.Value, drawPos, null, BoCNPC.bocRed1 * 0.4f * opacity, Projectile.rotation, ModAsset.TexGlow.Size() / 2, scale * 0.3f, SpriteEffects.None, 0f);

            // 2. 残影着色器
            Main.spriteBatch.EndAndBeginShaderAdd(ModAsset.ShaAfterImage.Value);
            ModAsset.ShaAfterImage.Value.Apply(s => {
                s.Parameters["uIntensity"].SetValue(1f);
                s.Parameters["uColor"].SetValue(new Vector3(1f, 0.0f, 0.0f));
            });
            Main.spriteBatch.Draw(texture, drawPos, null, (Color.White * 0.6f) * opacity, Projectile.rotation, origin, scale * 1.15f, SpriteEffects.None, 0f);
            Main.spriteBatch.EndAndBeginDefault();

            // 3. 绘制本体
            //Main.spriteBatch.Draw(texture, drawPos, null, Color.Lerp(lightColor, Color.White, 0.2f) * opacity, Projectile.rotation, origin, scale, SpriteEffects.None, 0f);

            int num = 8;
            float len = (1 - opacity) * 10f;
            for (int i = 0; i < num; i += 1) {
                Color col = lightColor;

                Main.spriteBatch.Draw(
                    texture,
                    drawPos + Vector2.UnitX.RotatedBy((float)i / num * MathHelper.Pi * 2 + Main.timeForVisualEffects * 0.05f) * len * 5,
                    null,
                    Color.Lerp(lightColor, Color.White, 0.2f) * opacity * 0.3f,
                    Projectile.rotation,
                    origin,
                    scale,
                    SpriteEffects.None,
                    0f
                );
            }
            Main.spriteBatch.EndAndBeginAdd();
            Main.spriteBatch.Draw(texture, drawPos, null, Color.White * GuidaUtils.Smoothstep(120, -120, Projectile.timeLeft) * 1f, Projectile.rotation, origin, scale, SpriteEffects.None, 0f);

            Main.spriteBatch.EndAndBeginDefault();

            Lighting.AddLight(Projectile.Center, 0.5f * opacity, 0.3f * opacity, 0.3f * opacity);

            return false;
        }
    }
}