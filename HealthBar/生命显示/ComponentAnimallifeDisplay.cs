using System;
using Engine;
using Engine.Graphics;
using Engine.Media;
using Game;
using GameEntitySystem;
using TemplatesDatabase;

namespace Survival
{
    public class ComponentAnimallifeDisplay : Component, IDrawable
    {
        public int[] DrawOrders
        {
            get
            {
                return ComponentAnimallifeDisplay.m_drawOrders;
            }
        }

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

        public void Draw(Camera camera, int drawOrder)
        {
            if (!this.isPlayer)
            {
                Vector3 vector = Vector3.Transform(this.componentCreature.ComponentBody.Position + 1.02f * Vector3.UnitY * this.height + new Vector3(0f, 0.3f, 0f), camera.ViewMatrix);
                Vector3 vector2 = Vector3.TransformNormal(0.005f * Vector3.Normalize(Vector3.Cross(camera.ViewDirection, camera.ViewUp)), camera.ViewMatrix);
                Vector3 vector3 = Vector3.TransformNormal(-0.005f * Vector3.UnitY, camera.ViewMatrix);
                string text = string.Format(this.displayName + " HP:{0:0.00}", this.componentCreature.ComponentHealth.Health * this.componentCreature.ComponentHealth.AttackResilience);
                if (vector.Z < 0f)
                {
                    Color color = (this.componentHealth.Health < 0f) ? Color.White : (((double)this.componentHealth.Health < 0.3 && this.componentHealth.Health > 0f) ? Color.Red : (((double)this.componentHealth.Health < 0.7 && (double)this.componentHealth.Health > 0.3) ? Color.Yellow : (((double)this.componentHealth.Health > 0.7) ? Color.Green : Color.White)));
                    if (color.A > 8)
                    {
                        BitmapFont bitmapFont = ContentManager.Get<BitmapFont>("Fonts/Pericles", null);
                        this.subsystemModelsRenderer.PrimitivesRenderer.FontBatch(bitmapFont, 1, DepthStencilState.DepthRead, RasterizerState.CullNoneScissor, BlendState.AlphaBlend, SamplerState.LinearClamp).QueueText(text, vector, vector2, vector3, color, TextAnchor.Center);
                    }
                }
                return;
            }
        }

        public SubsystemModelsRenderer subsystemModelsRenderer;
        public ComponentCreature componentCreature;
        public ComponentHealth componentHealth;
        public static int[] m_drawOrders = new int[1];
        public string displayName;
        public float height;
        public bool isPlayer;
        public ComponentChaseBehavior componentChaseBehavior;
        public SubsystemGameInfo subsystemGameInfo;
    }
}
