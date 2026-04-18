using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Microsoft.Xna.Framework;
using Terraria.Audio;
using System;

namespace GuidaBossRework.Content.BoC {
    [AutoloadBossHead]
    public class GuidaBrainOfCthulhu : ModNPC {
        public ref float AITimer => ref NPC.ai[0];
        public ref float AIPhase => ref NPC.ai[1];

        public override void SetStaticDefaults() {
            Main.npcFrameCount[NPC.type] = Main.npcFrameCount[NPCID.BrainofCthulhu];
        }

        public override void SetDefaults() {
            NPC.width = 160;
            NPC.height = 110;
            NPC.damage = 30;
            NPC.defense = 14;
            NPC.lifeMax = 3000;
            NPC.HitSound = SoundID.NPCHit9;
            NPC.DeathSound = SoundID.NPCDeath11;
            NPC.knockBackResist = 0f;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.boss = true;
            NPC.netAlways = true;

        }

        public override void AI() {
            if (NPC.target < 0 || NPC.target == 255 || Main.player[NPC.target].dead || !Main.player[NPC.target].active) {
                NPC.TargetClosest();
            }

            Player player = Main.player[NPC.target];

            if (player.dead || Vector2.Distance(NPC.Center, player.Center) > 3000f) {
                NPC.velocity.Y += 0.5f;
                NPC.EncourageDespawn(10);
                return;
            }

            if (AIPhase == 0) {
                PhaseOne(player);
            } else if (AIPhase == 1) {
                PhaseTwo(player);
            }
        }

        private void PhaseOne(Player player) {
            NPC.dontTakeDamage = true; 
            AITimer++;

            Vector2 targetPosition = player.Center + new Vector2(0, -300);
            Vector2 direction = targetPosition - NPC.Center;
            NPC.velocity = (NPC.velocity * 40f + direction.SafeNormalize(Vector2.Zero) * 6f) / 41f;

            if (AITimer % 120 == 0) {
                SoundEngine.PlaySound(SoundID.Item8, NPC.Center);
                if (Main.netMode != NetmodeID.MultiplayerClient) {
                    Vector2 shootVel = (player.Center - NPC.Center).SafeNormalize(Vector2.Zero) * 8f;
                    Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, shootVel, ProjectileID.BloodShot, 15, 0, Main.myPlayer);
                }
            }

            if (AITimer > 600) {
                AIPhase = 1;
                AITimer = 0;
                NPC.dontTakeDamage = false;
                SoundEngine.PlaySound(SoundID.Roar, NPC.Center);
            }
        }

        private void PhaseTwo(Player player) {
            AITimer++;

            if (AITimer < 100) {
                NPC.velocity *= 0.95f;
                NPC.alpha = (int)(255 * (AITimer / 100f));
            } else if (AITimer == 100) {
                NPC.position = player.Center + Main.rand.NextVector2CircularEdge(400, 400);

                NPC.velocity = (player.Center - NPC.Center).SafeNormalize(Vector2.Zero) * 14f;
                NPC.alpha = 0;
                SoundEngine.PlaySound(SoundID.Item8, NPC.Center);
            } else if (AITimer > 160) {
                AITimer = 0;
            }
        }
    }
}