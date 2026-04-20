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
using Microsoft.Xna.Framework.Media;
using SDL2;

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


        public static Color bocRed1 = new Color(200, 140, 100);
        public static Color bocRed2 = new Color(200, 40, 20);
        public Vector2 idealPos;


        public BoCEffect bossEffect;
        public float visualLen = 1f;
        public float evilLight = 0f;
        public float opacity = 0.02f;
        private BoCVisual myVisualParticle;
        private BoCVisual myVisualParticle2;

        public override void SetStaticDefaults() {
            NPCID.Sets.BossBestiaryPriority.Add(Type);
            Main.npcFrameCount[NPC.type] = Main.npcFrameCount[NPCID.BrainofCthulhu];
        }

        public override void SetDefaults() {
            NPC.width = 200;
            NPC.height = 200;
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
            Music = MusicLoader.GetMusicSlot(Mod, "Assets/Music/CrimsonCortex");
            GlobalTimer = 0;
        }

        public override void AI() {
            Main.musicFade[MusicLoader.GetMusicSlot(Mod, "Assets/Music/CrimsonCortex")] = 1f;
            NPC.TargetClosest(true);
            Player player = Main.player[NPC.target];

            if (Main.netMode != NetmodeID.Server) {
                if (myVisualParticle == null || !myVisualParticle.IsAlive) {
                    myVisualParticle = ParticleManager.Instance.NewParticle<BoCVisual>(NPC.Center, Vector2.Zero);
                    myVisualParticle.bossRef = this;
                    myVisualParticle.drawLayer = ParticleLayer.BeforeNPCs;
                }
                if (myVisualParticle2 == null || !myVisualParticle2.IsAlive) {
                    myVisualParticle2 = ParticleManager.Instance.NewParticle<BoCVisual>(NPC.Center, Vector2.Zero);
                    myVisualParticle2.bossRef = this;
                    myVisualParticle2.drawLayer = ParticleLayer.BeforeInterface;
                }
            }


            if (player.dead || Vector2.Distance(NPC.Center, player.Center) > 3000f) {
                NPC.velocity.Y -= 0.1f;
                NPC.alpha += 5;
                if (NPC.alpha >= 255) {
                    NPC.active = false;
                }
                return;
            }

            if(GlobalTimer == 0) {
                Main.musicFade[Main.curMusic] = 0f;
                Main.NewText(MusicLoader.GetMusicSlot(Mod, "Assets/Music/CrimsonCortex"));
                Main.musicFade[MusicLoader.GetMusicSlot(Mod, "Assets/Music/CrimsonCortex")] = 1f;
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
                    //AttackPattern = AttackPatternType.Intro;
                    //Timer = 0;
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

        public bool IsVisible() => !NPC.hide;
        public override bool CanHitNPC(NPC target) => IsVisible();
        public override bool CanHitPlayer(Player target, ref int cooldownSlot) => IsVisible();
        public override bool? CanBeHitByItem(Player player, Item item) => IsVisible() ? null : false;
        public override bool? CanBeHitByProjectile(Projectile projectile) => IsVisible() ? null : false;
        public override bool CanBeHitByNPC(NPC attacker) => IsVisible() ? true : false;

        public override void FindFrame(int frameHeight) {
            NPC.frameCounter += 1;
            if (NPC.frameCounter >= 6) {
                frame += 1;
                NPC.frameCounter = 0;
            }
            frame %= 4;

            // 提前切好 NPC.frame，供 Particle 读取
            Texture2D texture = TextureAssets.Npc[Type].Value;
            NPC.frame = texture.Frame(1, Main.npcFrameCount[Type], 0, frame);
        }

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor) {
            Lighting.AddLight(NPC.Center, 0.2f, 0.2f, 0.2f);
            /*
            if (NPC.target >= 0 && NPC.target <= 255) {
                Player player = Main.player[NPC.target];

                //spriteBatch.EndAndBeginAdd();
                //Main.PlayerRenderer.DrawPlayer(Main.Camera, player, player.position, 0f, player.fullRotationOrigin, 0, 1);
                //spriteBatch.EndAndBeginDefault();

                VirtualPlayerTargetSystem.UpdateVirtualPlayer(player);


                spriteBatch.EndAndBeginShaderAdd(ModAsset.ShaAfterImage.Value);
                ModAsset.ShaAfterImage.Value.Apply(s => {
                    s.Parameters["uIntensity"].SetValue(1f);
                    s.Parameters["uColor"].SetValue(new Vector3(0.5f, 0.0f, 0.0f));
                });
                var fr = VirtualPlayerTargetSystem.PlayerTarget.Bounds;
                Main.spriteBatch.Draw(VirtualPlayerTargetSystem.PlayerTarget, fr.Center.ToVector2(), fr, Color.White, 0, fr.Center.ToVector2(), 2, SpriteEffects.None, 0f);
                spriteBatch.EndAndBeginDefault();
            }*/


            return false;
        }
    }




    public class BoCVisual : Particle {
        // 绑定所属的 Boss
        public BoCNPC bossRef;

        public override Texture2D Texture => TextureAssets.Npc[bossRef?.NPC.type ?? 0].Value;
        public override Vector2 Origin => Vector2.Zero; // 在 Draw 里我们重新计算了 origin，所以这里设为 Zero 即可

        public override void SetDefaults() {
            base.SetDefaults();
            drawLayer = ParticleLayer.BeforeInterface; // 绘制层级非常靠前
            useLighting = false;
            tileCollide = false;
            width = 1;
            height = 1;
            scale = 1f;
            color = Color.White;
        }
        public override void AI() {
            timeLeft += 1;
            if (bossRef == null || !bossRef.NPC.active || bossRef.NPC.type != ModContent.NPCType<BoCNPC>()) {
                Kill();
                return;
            }
        }

        public override void Draw(SpriteBatch spriteBatch, Color lightColor) {

            NPC npc = bossRef.NPC;
            Texture2D texture = TextureAssets.Npc[npc.type].Value;

            // 使用 Main.screenPosition 替代原先传进来的 screenPos
            Vector2 drawPos = npc.Center - Main.screenPosition + Main.rand.NextVector2Circular(bossRef.vibrate, bossRef.vibrate);
            int frameHeight = texture.Height / Main.npcFrameCount[npc.type];
            Vector2 origin = new Vector2(texture.Width / 2, frameHeight / 2);
            Vector2 drawScale = new Vector2(npc.scale, npc.scale);

            // ==================== 1. 恶魔光影 (Shader) ====================
            if (bossRef.evilLight > 0) {
                spriteBatch.EndAndBeginShader(ModAsset.ShaBoC.Value, BlendState.AlphaBlend);
                ModAsset.ShaBoC.Value.Apply(s => {
                    s.Parameters["uImageSize1"].SetValue(new Vector2(texture.Width, texture.Height));
                    s.Parameters["uColor"].SetValue(new Vector3(1.0f, 0.5f, 0.2f));
                    s.Parameters["uSecondaryColor"].SetValue(new Vector3(0.5f, 0.5f, 0.5f));
                    s.Parameters["uThirdColor"].SetValue(new Vector3(0.1f, 0.1f, 0.1f));
                    s.Parameters["uSourceRect"].SetValue(new Vector4(npc.frame.X, npc.frame.Y, npc.frame.Width, npc.frame.Height));
                    s.Parameters["uIntensity"].SetValue(bossRef.evilLight);
                });
            }

            // ==================== 2. 残影与本体绘制 ====================
            int num = 12;
            float len = bossRef.visualLen * scale;
            for (int i = 0; i < num; i += 1) {
                Color col = lightColor; // 粒子系统传入的灯光颜色
                /*if (i % 3 == 0) col.R = (byte)(col.R * 0.5f);
                if (i % 3 == 1) col.G = (byte)(col.G * 0.5f);
                if (i % 3 == 2) col.B = (byte)(col.B * 0.5f);*/

                spriteBatch.Draw(
                    texture,
                    drawPos + Vector2.UnitX.RotatedBy((float)i / num * MathHelper.Pi * 2 + Main.timeForVisualEffects * 0.05f) * len * 5,
                    npc.frame,
                    col * bossRef.opacity * alpha,
                    npc.rotation,
                    origin,
                    drawScale * scale,
                    SpriteEffects.None,
                    0f
                ); 
            }


            spriteBatch.EndAndBeginDefault();
            
            if (npc.target >= 0 && npc.target <= 255 && drawLayer == ParticleLayer.BeforeNPCs) {
                Player player = Main.player[npc.target];

                //spriteBatch.EndAndBeginAdd();
                //Main.PlayerRenderer.DrawPlayer(Main.Camera, player, player.position, 0f, player.fullRotationOrigin, 0, 1);
                //spriteBatch.EndAndBeginDefault();

                VirtualPlayerTargetSystem.UpdateVirtualPlayer(player);


                spriteBatch.EndAndBeginShaderAdd(ModAsset.ShaAfterImage.Value);
                ModAsset.ShaAfterImage.Value.Apply(s => {
                    s.Parameters["uIntensity"].SetValue(1f);
                    s.Parameters["uColor"].SetValue(new Vector3(0.2f, 0.0f, 0.0f));
                });
                var fr = VirtualPlayerTargetSystem.PlayerTarget.Bounds;
                var scl = 1f / (npc.ModNPC as BoCNPC).bossEffect.screenScale;
                var cent = GuidaUtils.GetScreenCenter();
                var pos = (player.Center - cent) * 1 + cent;
                var playerCen = player.Center - Main.screenPosition;
                Main.spriteBatch.Draw(VirtualPlayerTargetSystem.PlayerTarget, pos - Main.screenPosition, fr, Color.White, 0, playerCen, 1.2f, SpriteEffects.None, 0f);
                Main.spriteBatch.Draw(VirtualPlayerTargetSystem.PlayerTarget, pos - Main.screenPosition, fr, Color.White, 0, playerCen, 1.1f, SpriteEffects.None, 0f);
                spriteBatch.EndAndBeginDefault();
            }

        }

        protected override bool ShouldCullOffscreen() => false;
        protected override bool IsOnScreen() => true;
    }
}

