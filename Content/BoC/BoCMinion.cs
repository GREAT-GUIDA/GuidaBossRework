using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Microsoft.Xna.Framework;
using Terraria.Audio;
using System;
using GuidaSharedCode;
using Microsoft.Xna.Framework.Graphics;
using Terraria.GameContent;
using GuidaBossRework.Content.Particles;

namespace GuidaBossRework.Content.BoC {
    public class BoCMinion : ModNPC {
        public ref float BossIndex => ref NPC.ai[0];

        public TrailParticle trail;
        public TrailParticle lightTrail;

        public float light;
        public float longerTrail;
        public override void SetStaticDefaults() {
            Main.npcFrameCount[NPC.type] = 2;
        }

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
            NPC.knockBackResist *= 0.5f;
        }

        public override void AI() {
            NPC boss = Main.npc[(int)BossIndex];

            if (!boss.active || boss.type != ModContent.NPCType<BoCNPC>()) {
                NPC.life = 0;
                NPC.HitEffect();
                NPC.active = false;
                return;
            }

            Player player = Main.player[boss.target];

            if (trail == null || !trail.IsAlive) trail = ParticleManager.Instance.NewParticle<TrailParticle>(NPC.Center, Vector2.Zero);
            if (lightTrail == null || !lightTrail.IsAlive) lightTrail = ParticleManager.Instance.NewParticle<TrailParticle>(NPC.Center, Vector2.Zero);

            trail.SetUp(20, TextureAssets.Npc[Type].Value, NPC.frame, BlendState.AlphaBlend, 0.1f, NPC.scale * 1.05f);
            trail.SetState(NPC);
            trail.type = 2;
            trail.useLighting = true;
            trail.color = new Color(100, 100, 100);
            if (trail.trailEnd < 20) trail.trailEnd++;
            trail.trailStart = 0;

            var len = 30 + (int)(longerTrail * 10);
            lightTrail.SetUp(len, TextureAssets.Npc[Type].Value, NPC.frame, BlendState.Additive, 0.3f + longerTrail * 0.3f, NPC.scale * 1.05f);
            lightTrail.type = 2;
            lightTrail.trailAfterImage = 0;
            lightTrail.color = BoCNPC.bocRed2;
            lightTrail.color2 = BoCNPC.bocRed1;
            lightTrail.SetState(NPC);

            if (lightTrail.trailEnd < len) lightTrail.trailEnd++;
            lightTrail.trailStart = 0;


            //if(longerTrail > 0)

            light = 0.5f;

            if (Main.rand.Next(4) <= 2) {
                var pt = ParticleManager.Instance.NewParticle<BloodParticle>(NPC.Center + Main.rand.NextVector2Square(-5, 5), Vector2.Zero);
                pt.timeLeft = 40;
                pt.scale = 0.8f + Main.rand.NextFloat(0.8f);
                var rnd = Main.rand.NextFloat();
                pt.color = Color.Lerp(Color.White, new Color(100, 100, 100), rnd);
                pt.velocity = NPC.velocity * 0.5f - NPC.velocity.SafeNormalize(Vector2.Zero) * 5f + Main.rand.NextVector2Circular(2, 2);

                if (Main.rand.Next(2) == 0) {
                    var pt2 = ParticleManager.Instance.NewParticle<BloodParticle>(pt.position + pt.velocity * 4f, Vector2.Zero);

                    pt2.timeLeft = pt.timeLeft;
                    pt2.frame = pt.frame;
                    pt2.scale = pt.scale;
                    pt2.color = pt.color;
                    pt2.velocity = pt.velocity;
                    if (Main.rand.Next(2) == 0) pt.light = 0.1f;
                }

                var tc = ParticleManager.Instance.NewParticle<TwistCircleParticle>(NPC.Center, NPC.velocity * 0.9f);
                tc.size *= 0.4f;
                tc.strength = 0.03f * (float)NPC.alpha / 255;
                tc.time = (int)(tc.time * 0.5f);
            }
            ScreenEffectSystem.AddGlow(NPC.Center, Color.White, 1.2f, 0.8f);


        }
        public override bool? DrawHealthBar(byte hbPosition, ref float scale, ref Vector2 position) {
            var boss = Main.npc[(int)BossIndex].ModNPC as BoCNPC;
            var scl = 1f / boss.bossEffect.screenScale;
            var cent = GuidaUtils.GetScreenCenter();
            position = (position - cent) * scl + cent ;
            scale = scl;
            return true;
        }
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor) {

            NPC boss = Main.npc[(int)BossIndex];
            if (boss.target >= 0 && boss.target <= 255) {
                Player player = Main.player[boss.target];
                Texture2D texture = TextureAssets.Npc[Type].Value;
                Vector2 drawPos = NPC.Center - screenPos;
                int frameHeight = texture.Height / Main.npcFrameCount[Type];
                Vector2 origin = new Vector2(texture.Width / 2, frameHeight / 2);

                Color color = drawColor;

                NPC.frame = texture.Frame(1, Main.npcFrameCount[Type], 0, 0);
                Vector2 scale = new Vector2(NPC.scale, NPC.scale);
                var off = (player.Center - NPC.Center).SafeNormalize(Vector2.Zero);

                var alp = (float)NPC.alpha / 255;

                spriteBatch.EndAndBeginAdd();
                spriteBatch.Draw(ModAsset.TexGlow.Value, drawPos, null, BoCNPC.bocRed1 * 0.32f, NPC.rotation, ModAsset.TexGlow.Size() / 2, scale * 0.19f, SpriteEffects.None, 0f);



                spriteBatch.EndAndBeginShaderAdd(ModAsset.ShaAfterImage.Value);
                ModAsset.ShaAfterImage.Value.Apply(s => {
                    s.Parameters["uIntensity"].SetValue(1f);
                    s.Parameters["uColor"].SetValue(new Vector3(1f, 0.0f, 0.0f));
                });
                spriteBatch.Draw(texture, drawPos + off * scale * 1f, NPC.frame, (Color.White * 0.5f) * alp, NPC.rotation, origin, scale * 1.2f, SpriteEffects.None, 0f);
                spriteBatch.EndAndBeginDefault();


                spriteBatch.Draw(texture, drawPos, NPC.frame, Color.Lerp(color, Color.White, 0.0f) * alp, NPC.rotation, origin, scale, SpriteEffects.None, 0f);

                NPC.frame = texture.Frame(1, Main.npcFrameCount[Type], 0, 1);

                var col = Color.Lerp(color, Color.White, 0.0f) * alp;


                spriteBatch.Draw(texture, drawPos + off * scale * 2f, NPC.frame, col, NPC.rotation, origin, scale, SpriteEffects.None, 0f);
                spriteBatch.EndAndBeginAdd();
                spriteBatch.Draw(texture, drawPos + off * scale * 2f, NPC.frame, col * 0.5f, NPC.rotation, origin, scale, SpriteEffects.None, 0f);
                spriteBatch.EndAndBeginDefault();
                NPC.frame = texture.Frame(1, Main.npcFrameCount[Type], 0, 0);
                Lighting.AddLight(NPC.Center, light, light, light);
                //Main.NewText(light);
            }



            return false;
        }
    }
}