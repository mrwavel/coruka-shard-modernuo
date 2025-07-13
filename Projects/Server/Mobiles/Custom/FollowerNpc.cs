using ModernUO.Serialization;
using Server;
using System.Xml.Linq;

namespace Server.Mobiles
{
    [SerializationGenerator(0, false)]
    public partial class FollowerNpc : BaseCreature
    {
        [Constructible]
        // A CORREÇÃO FINAL: Chamando o construtor com os 4 argumentos exatos que ele espera.
        public FollowerNpc() : base(AIType.AI_Melee, FightMode.Closest, 10, 1)
        {
            Name = "Mister Blue";
            BodyValue = 400;
            Hue = 0x0005;

            // As velocidades são definidas internamente pelo BaseCreature, não precisamos nos preocupar com elas aqui.
            // Atribuir 0.2 para ActiveSpeed e 0.4 para PassiveSpeed manualmente se necessário.
            ActiveSpeed = 0.2;
            PassiveSpeed = 0.4;

            InitStats(100, 100, 100);
            SetSkill(SkillName.Wrestling, 100.0);
            SetSkill(SkillName.Tactics, 100.0);
            SetSkill(SkillName.MagicResist, 100.0);
        }

        // Construtor obrigatório para o sistema de saves do mundo.
        public FollowerNpc(Serial serial) : base(serial)
        {
        }

        public override bool IsBondable => false;
    }
}
