using System;
using Engine;
using Engine.Graphics;
using Engine.Media;
using Game;
using GameEntitySystem;
using TemplatesDatabase;

namespace Survival
{
	// Token: 0x02000002 RID: 2
	public class ComponentAnimallifeDisplay : Component, IDrawable
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		public int[] DrawOrders
		{
			get
			{
				return ComponentAnimallifeDisplay.m_drawOrders;
			}
		}

		// Token: 0x06000002 RID: 2 RVA: 0x00002058 File Offset: 0x00000258
		public override void Load(ValuesDictionary valuesDictionary, IdToEntityMap idToEntityMap)
		{
			this.subsystemModelsRenderer = base.Project.FindSubsystem<SubsystemModelsRenderer>(true);
			this.componentCreature = base.Entity.FindComponent<ComponentCreature>(true);
			this.componentHealth = base.Entity.FindComponent<ComponentHealth>(true);
			this.subsystemGameInfo = base.Project.FindSubsystem<SubsystemGameInfo>(true);
			this.isPlayer = (base.Entity.FindComponent<ComponentPlayer>() != null);
			this.displayName = this.componentCreature.DisplayName;
			this.height = this.componentCreature.ComponentBody.BoxSize.Y;
		}

		// Token: 0x06000003 RID: 3 RVA: 0x000020F0 File Offset: 0x000002F0
		public void Draw(Camera camera, int drawOrder)
		{
			if (!this.isPlayer)
			{
				Vector3 vector = Vector3.Transform(this.componentCreature.ComponentBody.Position + 1.02f * Vector3.UnitY * this.height + new Vector3(0f, 0.3f, 0f), camera.ViewMatrix);
				Vector3 vector2 = Vector3.TransformNormal(0.005f * Vector3.Normalize(Vector3.Cross(camera.ViewDirection, camera.ViewUp)), camera.ViewMatrix);
				Vector3 vector3 = Vector3.TransformNormal(-0.005f * Vector3.UnitY, camera.ViewMatrix);
				string text = string.Format(this.displayName + " 血量:{0:0.00}", this.componentCreature.ComponentHealth.Health * this.componentCreature.ComponentHealth.AttackResilience);
				if (vector.Z < 0f)
				{
					Color color = (this.componentHealth.Health < 0f) ? Color.White : (((double)this.componentHealth.Health < 0.3 && this.componentHealth.Health > 0f) ? Color.Red : (((double)this.componentHealth.Health < 0.7 && (double)this.componentHealth.Health > 0.3) ? Color.Yellow : (((double)this.componentHealth.Health > 0.7) ? Color.Green : Color.White)));
					if (color.A > 8)
					{
						BitmapFont bitmapFont = ContentManager.Get<BitmapFont>("Fonts/Pericles", null);
						this.subsystemModelsRenderer.PrimitivesRenderer.FontBatch(bitmapFont, 1, DepthStencilState.DepthRead, RasterizerState.CullNoneScissor, BlendState.AlphaBlend, SamplerState.LinearClamp).QueueText(text, vector, vector2, vector3, color, 9);
					}
				}
				return;
			}
		}

		// Token: 0x04000001 RID: 1
		public SubsystemModelsRenderer subsystemModelsRenderer;

		// Token: 0x04000002 RID: 2
		public ComponentCreature componentCreature;

		// Token: 0x04000003 RID: 3
		public ComponentHealth componentHealth;

		// Token: 0x04000004 RID: 4
		public static int[] m_drawOrders = new int[1];

		// Token: 0x04000005 RID: 5
		public string displayName;

		// Token: 0x04000006 RID: 6
		public float height;

		// Token: 0x04000007 RID: 7
		public bool isPlayer;

		// Token: 0x04000008 RID: 8
		public ComponentChaseBehavior componentChaseBehavior;

		// Token: 0x04000009 RID: 9
		public SubsystemGameInfo subsystemGameInfo;
	}
}
