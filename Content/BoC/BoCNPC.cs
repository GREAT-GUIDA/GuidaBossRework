using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Microsoft.Xna.Framework;
using Terraria.Audio;
using System;
using GuidaSharedCode;
using System.IO;
using Terraria.Graphics.CameraModifiers;
using static Terraria.NPC;
using Microsoft.Xna.Framework.Graphics;
using Terraria.GameContent;

namespace GuidaBossRework.Content.BoC {
    [AutoloadBossHead]
    public partial class BoCNPC : ModNPC {
        public enum AttackPatternType {
            Intro,
            P1Flying,
            P1Attack1,
            P1Attack2,
            P1Attack3,
            TransToP2,
            P2Flying,
            P2Attack1,
            P2Attack2,
            P2Attack3,
            P2Attack4,
            Outro,
        }

        public AttackPatternType AttackPattern { get => (AttackPatternType)NPC.ai[1]; set => NPC.ai[1] = (float)value; }
        public float Timer { get => NPC.ai[2]; set => NPC.ai[2] = value; }
        public float Counter { get => NPC.ai[3]; set => NPC.ai[3] = value; }

        public float GlobalTimer;

        public AttackPatternType SavedPattern = AttackPatternType.Intro;
        public AttackPatternType LastPattern = AttackPatternType.Intro;

        public int frame = 0;
        public float backLight = 1;
        public float targetRotation;
        public float vibrate;
        public TrailParticle trail;
        public TrailParticle lightTrail;


        public static Color bocRed1 = new Color(200, 10, 20);
        public Vector2 idealPos;
        

        public override void SetStaticDefaults() {
            NPCID.Sets.BossBestiaryPriority.Add(Type);
            Main.npcFrameCount[NPC.type] = Main.npcFrameCount[NPCID.BrainofCthulhu];
        }

        public override void SetDefaults() {
            NPC.width = 160;
            NPC.height = 110;
            NPC.damage = 30;
            NPC.defense = 14;
            NPC.lifeMax = 3000;
            NPC.value = Item.buyPrice(0, 5, 0, 0);
            NPC.HitSound = SoundID.NPCHit9;
            NPC.DeathSound = SoundID.NPCDeath11;
            NPC.knockBackResist = 0f;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.boss = true;
            NPC.netAlways = true;


            AttackPattern = AttackPatternType.Intro;
            Music = MusicID.Boss1;
        }

        public override void AI() {
            NPC.TargetClosest(true);
            Player player = Main.player[NPC.target];

            if (player.dead || Vector2.Distance(NPC.Center, player.Center) > 3000f) {
                NPC.velocity.Y -= 0.1f;
                NPC.alpha += 5;
                if (NPC.alpha >= 255) {
                    NPC.active = false;
                }
                return;
            }

            if (trail == null || !trail.IsAlive) trail = ParticleManager.Instance.NewParticle<TrailParticle>(NPC.Center, Vector2.Zero);
            if (lightTrail == null || !lightTrail.IsAlive) lightTrail = ParticleManager.Instance.NewParticle<TrailParticle>(NPC.Center, Vector2.Zero);

            NPC.rotation = MathHelper.Lerp(NPC.rotation, targetRotation, 0.1f);

            Timer++;
            GlobalTimer++;

            if (AttackPattern != SavedPattern) {
                LastPattern = SavedPattern;
                SavedPattern = AttackPattern;
            }

            switch (AttackPattern) {
                case AttackPatternType.Intro:
                    IntroAI(player);
                    break;

                default:
                    AttackPattern = AttackPatternType.Intro;
                    Timer = 0;
                    break;
            }
        }
        public override void DrawBehind(int index) {
            if (!NPC.hide) return;
            if (AttackPattern == AttackPatternType.Intro) Main.instance.DrawCacheNPCsBehindNonSolidTiles.Add(index);
            else Main.instance.DrawCacheNPCProjectiles.Add(index);
        }
        public override void SendExtraAI(BinaryWriter writer) {
            writer.Write(GlobalTimer);
            writer.WriteVector2(idealPos);
        }

        public override void ReceiveExtraAI(BinaryReader reader) {
            GlobalTimer = reader.ReadSingle();
            idealPos = reader.ReadVector2();
        }


        public override void HitEffect(HitInfo hit) {
            var num = 10;
            for (int k = 0; k < num; k++) {
                Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.Stone);
            }
        }

        public override bool CheckDead() {
            if (AttackPattern != AttackPatternType.Outro) {
                NPC.dontTakeDamage = true;
                NPC.immortal = true;
                NPC.life = 1;
                Timer = 0;
                Music = 0;
                Main.musicFade[Main.curMusic] = 0f;
                AttackPattern = AttackPatternType.Outro;
                NPC.netUpdate = true;

                return false;
            }
            return true;
        }

        public override void OnKill() {
            SoundEngine.PlaySound(SoundID.Roar, NPC.Center);

            PunchCameraModifier modifier = new PunchCameraModifier(NPC.Center, (Main.rand.NextFloat() * ((float)Math.PI * 2f)).ToRotationVector2(), 40f, 6f, 20, 1000f, FullName);
            Main.instance.CameraModifiers.Add(modifier);
        }

        public bool IsVisible() => AttackPattern == AttackPatternType.Intro || !NPC.hide;
        public override bool CanHitNPC(NPC target) => IsVisible();
        public override bool CanHitPlayer(Player target, ref int cooldownSlot) => IsVisible();
        public override bool? CanBeHitByItem(Player player, Item item) => IsVisible() ? null : false;
        public override bool? CanBeHitByProjectile(Projectile projectile) => IsVisible() ? null : false;

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor) {
            Texture2D texture = TextureAssets.Npc[Type].Value;
            Vector2 drawPos = NPC.Center - screenPos + Main.rand.NextVector2Circular(vibrate, vibrate);
            int frameHeight = texture.Height / Main.npcFrameCount[Type];
            Vector2 origin = new Vector2(texture.Width / 2, frameHeight / 2);

            NPC.frame = texture.Frame(1, Main.npcFrameCount[Type], 0, frame);
            Vector2 scale = new Vector2(NPC.scale, NPC.scale);

            if (IsVisible()) spriteBatch.Draw(texture, drawPos, NPC.frame, drawColor, NPC.rotation, origin, scale, SpriteEffects.None, 0f);

            Lighting.AddLight(NPC.Center, 0.2f, 0.2f, 0.2f);
            return false;
        }
    }
}