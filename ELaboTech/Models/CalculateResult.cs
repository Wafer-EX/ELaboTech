namespace ELaboTech.Models
{
    public class CalculateResult
    {
        public int Id { get; set; }

        public double MassBeforePassingGas { get; set; }

        public double MassAfterPassingGas { get; set; }

        public double GasVolume { get; set; }

        public double Result { get; set; }

        public bool Pollution { get; set; }

        public CalculateResult() { }

        public CalculateResult (int id, double massBeforePassingGas, double massAfterPassingGas, double gasVolume, double result, bool pollution)
        {
            Id = id;
            MassBeforePassingGas = massBeforePassingGas;
            MassAfterPassingGas = massAfterPassingGas;
            GasVolume = gasVolume;
            Result = result;
            Pollution = pollution;
        }
    }
}