using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.Graphics.CameraModifiers;
using GuidaSharedCode;
using GuidaBossRework.Content.Systems;
using GuidaBossRework.Content.Particles;
using Terraria.Audio;
using YetAnotherBossRework.Content.Particles;

namespace GuidaBossRework.Content.BoC {
    public partial class BoCNPC : ModNPC {

        // 新增：用于专门存放第一阶段仆从 whoAmI 的数组
        public int[] IntroMinions = new int[200];

        private void IntroAI(Player player) {
            // ==========================================
            // 1. 初始状态与设置
            // ==========================================
            NPC.hide = true;
            NPC.dontTakeDamage = true;
            bossEffect = ScreenEffectSystem.GetEffect<BoCEffect>();

            // 在计时器为 0 时，重置数组（防止重开 Boss 时的脏数据污染）
            if (Timer == 0) {
                for (int i = 0; i < IntroMinions.Length; i++) {
                    IntroMinions[i] = -1;
                }
                Counter = 0; // 用 Counter 专门记录已经生成的仆从数量
            }

            // ==========================================
            // 2. 仆从动态生成逻辑 (数组存储与变频生成)
            // ==========================================
            int totalMinions = 30;

            if (Main.netMode != NetmodeID.MultiplayerClient && Counter < totalMinions) {
                // 计算下一个仆从应该在第几帧生成：
                // 前 4 个 (Counter 0~3) 间隔 60 帧，后续的 (Counter >= 4) 间隔 40 帧
                int nextSpawnTime = Counter < 4 ? (int)(Counter * 60) : 240 + (int)((Counter - 4) * 40);

                if (Timer >= nextSpawnTime) {
                    float angle = MathHelper.TwoPi / totalMinions * Counter;
                    var npc = NPC.NewNPCDirect(NPC.GetSource_FromAI(), (int)NPC.Center.X, (int)NPC.Center.Y,
                        ModContent.NPCType<BoCMinion>(), 0, NPC.whoAmI, angle, 0f, 0f);
                    npc.scale = -1;
                    SoundEngine.PlaySound(SoundID.Item8, NPC.Center);

                    // 将生成的仆从索引存入数组
                    IntroMinions[(int)Counter] = npc.whoAmI;
                    Counter++;
                }
            }

            // ==========================================
            // 3. 时间轴定义与位移计算
            // ==========================================
            float StartGrowth = 16.1f * 60f;   // 966帧
            float StartExplode = 44.1f * 60f;  // 2646帧
            float MaxSizeTime = 47.1f * 60f;   // 2826帧
            float EndTime = 48.1f * 60f;       // 2886帧

            if (Timer <= MaxSizeTime) {
                NPC.Center = Vector2.Lerp(NPC.Center, player.Center, 0.1f);
            }
            if (Timer == MaxSizeTime) {
                NPC.Center += Vector2.UnitX * 500;
            }

            // ==========================================
            // 4. 核心膨胀曲线计算 (rate)
            // ==========================================
            float rate = 0f;
            if (Timer < StartGrowth) {
                rate = 0f;
            } else if (Timer < StartExplode) {
                float progress = (Timer - StartGrowth) / (StartExplode - StartGrowth);
                rate = MathHelper.Lerp(0f, 1f, progress);
            } else if (Timer < MaxSizeTime) {
                float progress = (Timer - StartExplode) / (MaxSizeTime - StartExplode);
                progress = MathHelper.Max(progress, 0.000001f);
                float expo = (float)Math.Pow(10, 10 * (progress - 1));
                rate = MathHelper.Lerp(1f, 1000.0f, expo);
            } else if (Timer < EndTime) {
                float progress = (Timer - MaxSizeTime) / (EndTime - MaxSizeTime);
                progress = MathHelper.Max(progress, 0.000001f);
                float expo = (float)Math.Pow(10, 10 * (-progress));
                rate = MathHelper.Lerp(0.0f, 1000.0f, expo);
            } else {
                rate = 0f;
            }

            if (Timer % 180 == 0 && Timer <= (MaxSizeTime - 760)) {
                if (Main.netMode != NetmodeID.MultiplayerClient) {
                    // 寻找随机位置
                    Vector2 randomDir = Main.rand.NextVector2CircularEdge(1f, 1f);
                    float randomDist = Main.rand.NextFloat(350f, 400f);
                    Vector2 spawnPos = NPC.Center + randomDir * randomDist;

                    // 生成预警心脏！剩下的跳动动画和爆炸开花全由 BoCHeartVisual 自己处理
                    Projectile.NewProjectile(NPC.GetSource_FromAI(), spawnPos, Vector2.Zero,
                        ModContent.ProjectileType<BoCHeart>(), 0, 0, Main.myPlayer);
                }
            }

            // ==========================================
            // 5. 视觉效果、光照与镜头特效映射
            // ==========================================
            var cameraModifier = ModContent.GetInstance<CameraModifySystem>().AddOrGetModifier("BoC", 24000f);
            cameraModifier.EndpointCenter = NPC.Center;
            bossEffect.Intensity = 1;

            if (Timer <= MaxSizeTime) {
                bossEffect.screenScale = 0.7f + rate * 0.4f;
                NPC.scale = (2 + rate * 4) * bossEffect.screenScale;
                visualLen = (MathHelper.Max(1f - rate, 0) * 10f + 2f);
                evilLight = 1 - 0.4f * GuidaUtils.Smoothstep(StartExplode, MaxSizeTime, Timer);
                opacity = rate * 0.07f;
                LightMultiplyerSystem.GlobalLightMultiplier = 1 - GuidaUtils.Smoothstep(0.3f, 1, rate);
            }

            cameraModifier.TargetMultiplier = 1;

            if (Timer >= MaxSizeTime) {
                NPC.scale = 1.5f;
                LightMultiplyerSystem.GlobalLightMultiplier = 1.2f;
                bossEffect.screenScale = 1f / (rate + 1);
                opacity = 0.5f;
                visualLen = 0.5f;
                evilLight = 0.6f;
            }

            // 粒子特效与镜头扭曲/震动
            myVisualParticle2.alpha = GuidaUtils.Smoothstep(StartExplode + 50, MaxSizeTime, Timer) * GuidaUtils.Smoothstep(EndTime, MaxSizeTime, Timer);
            myVisualParticle2.scale = 1 / bossEffect.screenScale;

            if (Timer >= MaxSizeTime + 90) {
                myVisualParticle2.alpha = 0;
                cameraModifier.TargetMultiplier = 0;
            }

            float time1 = (17.2f * 60);
            if (Timer >= time1 - 65) {
                float timer1 = (Timer - time1 + 60 * 2) % (60 * 2);
                float timer2 = (Timer - time1) % 60;

                ScreenTwistSystem.UBloomIntensity = (GuidaUtils.Smoothstep(30, 0, timer1) + GuidaUtils.Smoothstep(60 * 4 - 5, 60 * 4, timer1)) * 0.4f;
                ScreenTwistSystem.UBloomIntensity += (GuidaUtils.Smoothstep(30, 0, timer2) + GuidaUtils.Smoothstep(60 - 2, 60, timer2)) * 0.2f;

                if (timer1 == 60 * 4 - 5) {
                    Main.instance.CameraModifiers.Add(new PunchCameraModifier(
                        NPC.Center, new Vector2(0, 1), 5f, 2f, 60, 1000f, FullName));
                }
            }

            // ==========================================
            // 6. 仆从的运动和攻击调度
            // ==========================================
            // [优化]: 停止遍历所有 maxNPCs，直接精准遍历我们的 IntroMinions 数组
            for (int i = 0; i < IntroMinions.Length; i++) {
                int minionIndex = IntroMinions[i];

                // 如果该槽位还未生成仆从，或者越界，直接跳过
                if (minionIndex < 0 || minionIndex >= Main.maxNPCs) continue;

                NPC minion = Main.npc[minionIndex];

                if (minion.active && minion.type == ModContent.NPCType<BoCMinion>() && minion.ai[0] == NPC.whoAmI) {
                    int minionType = (int)minion.ai[3];

                    if (minionType == 0) {
                        ref float angle = ref minion.ai[1];
                        ref float dashState = ref minion.ai[2];

                        float uniqueSeed = GuidaSharedCode.HashUtils.Hash11(minion.whoAmI) * MathHelper.Pi;
                        float radiusX = 350f + (float)Math.Sin(uniqueSeed * 2.5f) * 120f;
                        float radiusY = 180f + (float)Math.Cos(uniqueSeed * 3.1f) * 100f;

                        float breath = (float)Math.Sin(uniqueSeed * 9) * 0.2f + 1.1f;
                        radiusX *= breath;
                        radiusY *= breath;

                        float regR = 350 * ((float)Math.Sin(uniqueSeed * 9) * 0.1f + 1.02f);
                        radiusX = MathHelper.Lerp(radiusX, regR, GuidaUtils.Smoothstep(StartGrowth, StartGrowth + 200, Timer));
                        radiusY = MathHelper.Lerp(radiusY, regR, GuidaUtils.Smoothstep(StartGrowth, StartGrowth + 200, Timer));

                        float orbitSpeed = 0.025f + (float)Math.Sin(uniqueSeed) * 0.008f + GuidaUtils.Smoothstep(StartGrowth, StartGrowth + 200, Timer) * 0.015f;
                        angle += orbitSpeed / (radiusX + radiusY) * 360f + GuidaUtils.Smoothstep(StartExplode - 100, MaxSizeTime + 200, Timer) * 0.1f;

                        float baseEllipticalX = (float)Math.Cos(angle) * radiusX;
                        float baseEllipticalY = (float)Math.Sin(angle) * radiusY;

                        float tiltAngle = uniqueSeed * MathHelper.TwoPi;
                        float finalX = baseEllipticalX * (float)Math.Cos(tiltAngle) - baseEllipticalY * (float)Math.Sin(tiltAngle);
                        float finalY = baseEllipticalX * (float)Math.Sin(tiltAngle) + baseEllipticalY * (float)Math.Cos(tiltAngle);

                        Vector2 targetPos = NPC.Center + new Vector2(finalX, finalY);
                        
                        if (dashState == 0) {
                            // 状态 0：正常寻找轨道
                            minion.velocity = Vector2.Lerp((targetPos - minion.Center) * 0.08f, minion.velocity, 0.9f);
                            if (minion.velocity.Length() >= 10 && Timer <= StartExplode) minion.velocity = minion.velocity.SafeNormalize(Vector2.Zero) * 10;
                        } else {
                            dashState++; // 计时器推进
                            Vector2 outward = (minion.Center - Vector2.Lerp(idealPos, NPC.Center, 0.5f)).SafeNormalize(Vector2.Zero);

                            if (dashState == 3) {
                                var warningLine = ParticleManager.Instance.NewParticle<WarningLineParticle>(minion.Center + outward * 10 + minion.velocity * 2f, Vector2.Zero);
                                warningLine.lineRotation = outward.ToRotation() - MathHelper.PiOver2;
                                warningLine.lineLength = 400;
                                warningLine.lineWidth = 36;
                                warningLine.smaller = false;
                                warningLine.color = BoCNPC.bocRed2;
                                warningLine.color2 = Color.Black;
                                warningLine.time = 45;
                                warningLine.alpha = 0.5f;

                                var pt = ParticleManager.Instance.NewParticle<StarParticle>(minion.Center, Main.rand.NextVector2Circular(20, 20));
                                pt.alpha = 0.7f;
                                pt.bloomColor = BoCNPC.bocRed2;
                                pt.ring = false;
                                pt.scale = 3f;
                            }
                            if (dashState < 30) {
                                // 阶段 1：蓄势 (后退)
                                // 沿圆心向外的方向后退，速度随时间减慢(25-dashState)，营造“拉弓”的阻力感
                                float pullBackSpeed = (30f - dashState) * 0.3f;
                                minion.velocity = outward * pullBackSpeed;

                            } else if (dashState == 30) {
                                // 阶段 2：爆发冲刺
                                angle += 1; // 核心：瞬间将目标轨道反转 180 度到圆的对面
                                minion.knockBackResist = 0;
                                // 朝着圆心/对面爆射

                                //SoundEngine.PlaySound(SoundID.Item17, minion.Center);
                            } else {
                                if (dashState <= 35) minion.velocity = -outward * 14f;
                                if (dashState > 95) {
                                    // 阶段 3：冲刺结束，重置状态
                                    // 此时仆从已经飞到了对面，由于 angle 已经 +Pi，
                                    // 它会无缝被 targetPos 的 Lerp 接住，重新融入圆周运动。
                                    dashState = 0;
                                }
                            }
                        }


                        if (minion.scale <= 1.2f) {
                            minion.scale += 0.1f;
                            minion.alpha = MathHelper.Clamp((int)((minion.scale / 1.2f) * 255), 0, 255);
                            minion.dontTakeDamage = true;
                            minion.damage = 0;
                            if(minion.scale >= 1.1f) {
                                for (int p = 0; p < 20; p++) {
                                    var pt = ParticleManager.Instance.NewParticle<BloodParticle>(minion.Center + Main.rand.NextVector2Square(-5, 5), Vector2.Zero);
                                    pt.timeLeft = 40;
                                    pt.scale = 0.9f + Main.rand.NextFloat() * 0.5f;
                                    var rnd = 0;
                                    pt.color = Color.Lerp(Color.White, new Color(100, 100, 100), rnd);
                                    pt.velocity = NPC.velocity * 0.5f - NPC.velocity.SafeNormalize(Vector2.Zero) * 5f + Main.rand.NextVector2Circular(5, 5);
                                    if (Main.rand.Next(2) == 0) pt.light = 0.1f;
                                }
                            }
                        } else {
                            minion.dontTakeDamage = false;
                            minion.damage = 10;
                            minion.alpha = 255;
                        }
                    } else if (minionType == 1) {
                        ref float wavePhase = ref minion.ai[1];
                        wavePhase += 0.08f;

                        minion.velocity.Y = -3f;
                        minion.velocity.X = (float)Math.Cos(wavePhase) * 4f;
                        minion.rotation = minion.velocity.ToRotation() - MathHelper.PiOver2;
                    }
                }
            }
            /*if (Timer >= (StartGrowth + 180) && Timer % 60 == 0 && Counter > 0) {
                // 利用时间轮流挑选一个活着的仆从
                int dashIndex = IntroMinions[(int)((Timer / 60) % Counter)];

                if (dashIndex >= 0 && dashIndex < Main.maxNPCs) {
                    NPC dashMinion = Main.npc[dashIndex];
                    if (dashMinion.active && dashMinion.type == ModContent.NPCType<BoCMinion>()) {
                        // 【核心机制】：将它的圆周相位强行翻转 180 度
                        dashMinion.ai[1] += 2.4f;

                        // 赋予极大的初速度，直接射穿圆心。
                        // 因为目标点翻转到了对面，Vector2.Lerp 会在它穿过圆心后完美地接住它并恢复圆周运动
                        dashMinion.velocity = -(NPC.Center - dashMinion.Center).SafeNormalize(Vector2.Zero) * 45f;

                        SoundEngine.PlaySound(SoundID.Item17, dashMinion.Center);
                    }
                }
            }*/
            if(Timer >= (StartGrowth + 200) && Timer <= (StartExplode - 60)) {
                var dash = false;
                if (Timer % 90 == 0) dash = true;


                if (dash && Counter > 0) {
                    int dashIndex = IntroMinions[(int)((Timer / 60) % Counter)];

                    if (dashIndex >= 0 && dashIndex < Main.maxNPCs) {
                        NPC dashMinion = Main.npc[dashIndex];
                        idealPos = NPC.position;
                        // 必须加上条件 dashMinion.ai[2] == 0，防止同一个仆从在冲刺途中再次被选中抽搐
                        if (dashMinion.active && dashMinion.type == ModContent.NPCType<BoCMinion>() && dashMinion.ai[2] == 0) {
                            dashMinion.ai[2] = 1; // 激活蓄力冲刺状态机
                        }
                    }
                }
            }

            
        }
    }
}