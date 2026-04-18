using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static GuidaBossRework.Content.BoC.BoCNPC;
using Terraria.Audio;
using Terraria.Graphics.CameraModifiers;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria;

namespace GuidaBossRework.Content.BoC
{
    public partial class BoCNPC : ModNPC {
        private void IntroAI(Player player) {
            // 强制本体隐藏且无敌
            NPC.alpha = 255;
            NPC.dontTakeDamage = true;

            // 将本体锁定在玩家中心，防止距离过远导致脱战
            NPC.Center = player.Center;

            // 设定一个生成半径
            float spawnRadius = 300f;
            int totalMinions = 6; // 生成 6 个仆从

            // 每 20 帧生成一个仆从，形成压迫感
            if (Timer % 20 == 0 && Timer < 20 * totalMinions) {
                SoundEngine.PlaySound(SoundID.Item8, player.Center);

                if (Main.netMode != NetmodeID.MultiplayerClient) {
                    // 计算初始角度，使它们均匀分布
                    float angle = MathHelper.TwoPi / totalMinions * (Timer / 20f);

                    // ai[0] 传递 Boss 的 whoAmI，ai[1] 传递初始角度
                    NPC.NewNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X, (int)NPC.Center.Y,
                        ModContent.NPCType<BoCMinion>(), 0, NPC.whoAmI, angle);
                }
            }

            // 演出结束，进入一阶段
            // 假设 300 帧 (5秒) 后，开场结束，本体显现
            if (Timer > 300) {
                AttackPattern = AttackPatternType.P1Flying;
                Timer = 0;
                NPC.alpha = 0; // 本体显现
                NPC.dontTakeDamage = false; // 解除无敌

                // 播放一声毛骨悚然的嘶吼，配合屏幕震动
                SoundEngine.PlaySound(SoundID.Roar, NPC.Center);
                PunchCameraModifier modifier = new PunchCameraModifier(NPC.Center, Main.rand.NextVector2Circular(1, 1), 10f, 4f, 20, 1000f, FullName);
                Main.instance.CameraModifiers.Add(modifier);
            }
        }
    }
}
