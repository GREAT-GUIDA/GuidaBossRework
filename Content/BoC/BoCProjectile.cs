using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.GameContent;

namespace GuidaBossRework.Content.BoC {
    public class BoCProjectile : ModProjectile {
        // ai[0] == 0: 红黑配色 (腐败鲜血)
        // ai[0] == 1: 红白配色 (神经白骨)
        public ref float ColorType => ref Projectile.ai[0];

        public override void SetStaticDefaults() {
            // 启用弹幕的残影记录，记录最近 6 帧的位置
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 6;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 2;
        }

        public override void SetDefaults() {
            Projectile.width = 16;
            Projectile.height = 16;
            Projectile.hostile = true;
            Projectile.friendly = false;
            Projectile.tileCollide = false; // 穿墙，保持压迫感
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 300; // 存活 5 秒
        }

        public override void AI() {
            // 弹幕自转，或者使其朝向速度方向
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;

            // 细腻的拖尾粉尘效果
            if (Main.rand.NextBool(2)) {
                int mainDust = DustID.Blood; // 基础血色
                int secondaryDust = ColorType == 0f ? DustID.Obsidian : DustID.WhiteTorch; // 黑色 或 亮白色

                // 随机交替生成主粉尘和副粉尘
                int chosenDust = Main.rand.NextBool() ? mainDust : secondaryDust;

                Dust dust = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, chosenDust);
                dust.noGravity = true;
                // 让粉尘的移动带有粘稠感，稍微向后飘散
                dust.velocity = Projectile.velocity * -0.3f + Main.rand.NextVector2Circular(1f, 1f);
                dust.scale = Main.rand.NextFloat(1.2f, 1.8f);
            }
        }

        // 自定义绘制，渲染残影和双色光晕
        public override bool PreDraw(ref Color lightColor) {
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Vector2 origin = new Vector2(texture.Width * 0.5f, texture.Height * 0.5f);

            // 决定弹幕的光晕和残影颜色
            Color mainColor = ColorType == 0f ? new Color(150, 0, 20, 100) : new Color(255, 100, 100, 150);
            Color outlineColor = ColorType == 0f ? new Color(20, 20, 20, 0) : new Color(255, 255, 255, 0);

            // 绘制细腻的残影 (Trail)
            for (int k = 0; k < Projectile.oldPos.Length; k++) {
                Vector2 drawPos = Projectile.oldPos[k] - Main.screenPosition + origin + new Vector2(0f, Projectile.gfxOffY);
                // 越往后的残影越透明，且稍微缩小，形成水滴/血滴状的尖端
                float progress = ((float)(Projectile.oldPos.Length - k) / (float)Projectile.oldPos.Length);
                Color trailColor = mainColor * progress;

                Main.EntitySpriteDraw(texture, drawPos, null, trailColor, Projectile.rotation, origin, Projectile.scale * progress, SpriteEffects.None, 0);
            }

            // 绘制本体外发光效果
            for (int i = 0; i < 4; i++) {
                Vector2 offset = (MathHelper.TwoPi * i / 4f).ToRotationVector2() * 2f;
                Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition + offset, null, outlineColor, Projectile.rotation, origin, Projectile.scale, SpriteEffects.None, 0);
            }

            // 绘制本体
            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, null, Color.White, Projectile.rotation, origin, Projectile.scale, SpriteEffects.None, 0);

            return false;
        }
    }
}