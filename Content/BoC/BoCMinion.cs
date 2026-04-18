using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Microsoft.Xna.Framework;
using Terraria.Audio;
using System;

namespace GuidaBossRework.Content.BoC {
    public class BoCMinion : ModNPC {
        public ref float BossIndex => ref NPC.ai[0];
        public ref float Angle => ref NPC.ai[1];
        public ref float AttackTimer => ref NPC.ai[2];

        public override void SetDefaults() {
            NPC.width = 30;
            NPC.height = 30;
            NPC.damage = 20;
            NPC.defense = 5;
            NPC.lifeMax = 150;
            NPC.HitSound = SoundID.NPCHit9;
            NPC.DeathSound = SoundID.NPCDeath11;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
        }

        public override void AI() {
            NPC boss = Main.npc[(int)BossIndex];

            // 如果本体死亡或不在活跃状态，仆从也跟着消散
            if (!boss.active || boss.type != ModContent.NPCType<BoCNPC>()) {
                NPC.life = 0;
                NPC.HitEffect();
                NPC.active = false;
                return;
            }

            Player player = Main.player[boss.target];

            // 围绕玩家旋转的逻辑
            float orbitSpeed = 0.03f; // 旋转速度
            float orbitRadius = 350f + (float)Math.Sin(Main.GlobalTimeWrappedHourly * 2f) * 30f; // 半径带有细微的呼吸感收缩

            Angle += orbitSpeed;
            Vector2 targetPos = player.Center + new Vector2((float)Math.Cos(Angle), (float)Math.Sin(Angle)) * orbitRadius;

            // 平滑移动到环绕轨道
            NPC.Center = Vector2.Lerp(NPC.Center, targetPos, 0.15f);

            // 朝向玩家
            NPC.rotation = (player.Center - NPC.Center).ToRotation() - MathHelper.PiOver2;

            AttackTimer++;

            // 每 90 帧发射一次弹幕
            if (AttackTimer >= 90) {
                AttackTimer = 0;
                SoundEngine.PlaySound(SoundID.Item17, NPC.Center);

                if (Main.netMode != NetmodeID.MultiplayerClient) {
                    Vector2 velocity = (player.Center - NPC.Center).SafeNormalize(Vector2.Zero) * 8f;

                    // 随机决定发射红黑(0)还是红白(1)配色
                    float colorType = Main.rand.NextBool() ? 0f : 1f;

                    Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, velocity,
                        ModContent.ProjectileType<BoCProjectile>(), 15, 0, Main.myPlayer, colorType);
                }
            }
        }
    }
}