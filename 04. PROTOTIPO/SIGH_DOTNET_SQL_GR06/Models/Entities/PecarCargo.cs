namespace SIGH_DOTNET_SQL_GR06.Models.Entities
{
    public class PecarCargo
    {
        public string PedepCodigo { get; set; } = string.Empty;
        public string PecarCodigo { get; set; } = string.Empty;
        public string PecarDescri { get; set; } = string.Empty;

        public virtual PedepDepar PedepCodigoNavigation { get; set; }
    }
}
