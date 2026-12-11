using System;
using Microsoft.Xna.Framework;
using SanchoLanceMod.Content.Projectiles;
using SanchoLanceMod.Content.Weapons;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace SanchoLanceMod.Common.Players
{
	/// <summary>
	/// Class for managing Hardblood (SanchoLance resource) per player
	/// </summary>
	public class SanchoModPlayer : ModPlayer
	{
        public static readonly float HardbloodMax = 15000f; // Maximum Hardblood and the amount required to enhance SanchoLance
        public static readonly float MaxEnhanceDuration = 665f; // Duration of enhanced SanchoLance (in frames)
		public static readonly float DecrementPerTick = HardbloodMax / MaxEnhanceDuration; // We use Hardblood as a timer to track the duration of the enhanced state

		public float hardblood = 0f; // Resource for SanchoLance, measured in damage dealt (externally called "Bloodfeast")
		public bool readyToEnhance = false; // Flag to check when Hardblood is full
		public bool isEnhanced = false; // Flag to check if SanchoLance is currently enhanced

		public SoundStyle enhanceEndSFX = new SoundStyle("SanchoLanceMod/Assets/Sounds/enhanceend") with { Volume = 0.3f };
		public SoundStyle enhanceReadySFX = new SoundStyle("SanchoLanceMod/Assets/Sounds/enhanceready") with { Volume = 0.3f };

		/// <summary>
		/// Enhances La Sangre if Hardblood is full
		/// </summary>
        /// <returns> true if La Sangre was successfully enhanced </returns>
		public bool EnhanceSanchoLance()
		{
			if(readyToEnhance) 
			{ 
				isEnhanced = true; 
				readyToEnhance = false;
                return true;
			}
            else
            {
                return false;
            }
		}

		/// <summary>
		/// Helper method to display Hardblood percentage in tooltip
		/// </summary>
		/// <returns>Percent of max Hardblood currently held as an integer</returns>
		public int HardbloodPercent()
		{
			return (int)(100 * hardblood / HardbloodMax);
		}

        public override void PostUpdate()
        {
			if(isEnhanced)
			{
				hardblood -= DecrementPerTick;
				if (hardblood < 0) 
				{ 
					hardblood = 0f; 
					isEnhanced = false;
					SoundEngine.PlaySound(enhanceEndSFX);
                    foreach (Projectile projectile in Main.ActiveProjectiles)
                    {
                        if (projectile.type == ModContent.ProjectileType<SanchoEnhancedProjectile>()
                            && projectile.owner == Main.myPlayer)
                        {
                            Player.TryCancelChannel(projectile);
                            break;
                        }
                    }
				}
                //if(Main.time % 60 == 0) { Main.NewText("Lifesteal = " + Main.LocalPlayer.lifeSteal); }
			}
        }

		// Resets all Hardblood tracking variables on player death
        public override void UpdateDead()
        {
			hardblood = 0f;
			readyToEnhance = false;
			isEnhanced = false;
        }

		// Tracks all melee damage dealt by the player as Hardblood
		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) 
        {
			if( Player.HasItem(ModContent.ItemType<SanchoLance>())
                && !isEnhanced && !readyToEnhance 
			    && target.type != NPCID.TargetDummy
			    && (hit.DamageType.CountsAsClass(DamageClass.Melee) || hit.DamageType.CountsAsClass(DamageClass.MeleeNoSpeed))) 
            {
				if(Player.HeldItem.ModItem is SanchoLance) 
                { 
                    // SanchoLance gains double Hardblood
                    hardblood += 2 * Math.Min(damageDone, target.lifeMax); 
                } 
				else 
                { 
                    // We cap Hardblood gain to enemy's max HP to prevent bunny abuse
                    hardblood += Math.Min(damageDone, target.lifeMax); 
                } 

				if(hardblood >= HardbloodMax) 
				{ 
					hardblood = HardbloodMax; 
					readyToEnhance = true;
					SoundEngine.PlaySound(enhanceReadySFX);
				}
            }
        }
	}
}

