using System.Collections.Generic;
using SanchoLanceMod.Common.Players;
using Terraria;
using Terraria.Enums;
using Terraria.ModLoader;
using Terraria.Audio;
using Terraria.Localization;

namespace SanchoLanceMod.Content.Weapons
{
    /// <summary>
    /// Enhanced version of La Sangre de Sancho
    /// </summary>
	public class SanchoLanceEnhanced : ModItem
	{
		public static LocalizedText CurrentHardbloodText { get; private set; }

		// Sets up dynamic tooltip modification for displaying hardblood info
		public override void SetStaticDefaults()
        {
           	CurrentHardbloodText = this.GetLocalization("CurrentHardblood");
        }

		public override void SetDefaults()
		{
			Item.DefaultToSpear(ModContent.ProjectileType<Projectiles.SanchoEnhancedProjectile>(), 1.4f, 18);
			Item.DamageType = DamageClass.MeleeNoSpeed;
			Item.SetWeaponValues(390, 14f, 0);
			Item.SetShopValues(ItemRarityColor.StrongRed10, Item.buyPrice(1, 6, 1, 5)); // TODO: make a crazy item color????
			Item.channel = true; 
			Item.UseSound = new SoundStyle("SanchoLanceMod/Assets/Sounds/biguse_", 2) with { Volume = 0.3f };
			Item.StopAnimationOnHurt = false;
		}		

		// Transforms weapon according to isEnhanced state in SanchoModPlayer
        public override void UpdateInventory(Player player)
        {
            base.UpdateInventory(player);

			if (!player.GetModPlayer<SanchoModPlayer>().isEnhanced) 
			{
				int prefix = Item.prefix;
				Item.ChangeItemType(ModContent.ItemType<SanchoLance>());
				Item.Prefix(prefix);
			}
		}

        public override bool CanUseItem(Player player)
        {
            return player.GetModPlayer<SanchoModPlayer>().isEnhanced;
        }

		// Updates tooltip with current Hardblood
        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
			SanchoModPlayer modplayer = Main.LocalPlayer.GetModPlayer<SanchoModPlayer>();
			
			string hardbloodPercent = modplayer.HardbloodPercent().ToString();
			string hardblood = ((int)modplayer.hardblood).ToString();
			string hardbloodMax = SanchoModPlayer.HardbloodMax.ToString();

            // TODO: Make a dynamic color for hardblood tooltip?
			TooltipLine currentHardblood = new TooltipLine(Mod, "CurrentHardblood%", CurrentHardbloodText.Format(hardbloodPercent, hardblood, hardbloodMax));
			tooltips.Add(currentHardblood);
        }

	}
}