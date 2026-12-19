namespace App.Models
{
    ///<summary>
    ///Horário de Brasília, qualquer que seja o fuso do servidor
    ///</summary>
    public static class Brasilia
    {
        private static readonly TimeZoneInfo _fuso = TimeZoneInfo.FindSystemTimeZoneById("America/Sao_Paulo");

        public static DateTime Dia(DateTime instanteUtc) => TimeZoneInfo.ConvertTimeFromUtc(instanteUtc, _fuso).Date;

        public static DateTime Hoje => Dia(DateTime.UtcNow);
    }
}
