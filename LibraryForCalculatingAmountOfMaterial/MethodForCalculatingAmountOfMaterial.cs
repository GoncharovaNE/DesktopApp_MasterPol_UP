namespace LibraryForCalculatingAmountOfMaterial
{
    public class MethodForCalculatingAmountOfMaterial
    {
        public List<(int id, double coef)> ProductCoefficients = new List<(int id, double coef)>();
        public List<(int id, double defectRates)> MaterialDefectRates = new List<(int id, double defectRates)>();

        public MethodForCalculatingAmountOfMaterial()
        {
            ProductCoefficients.Add((1, 2.35));
            ProductCoefficients.Add((2, 5.15));
            ProductCoefficients.Add((3, 4.34));
            ProductCoefficients.Add((4, 1.5));

            MaterialDefectRates.Add((1, 0.1));
            MaterialDefectRates.Add((2, 0.95));
            MaterialDefectRates.Add((3, 0.28));
            MaterialDefectRates.Add((4, 0.55));
            MaterialDefectRates.Add((5, 0.34));
        }

        public static int CalculatingAmountOfMaterial(int IdTypeProduct, int IdTypeMaterial, int CountProduct, double param1, double param2)
        {
            MethodForCalculatingAmountOfMaterial mc = new MethodForCalculatingAmountOfMaterial();

            if (CountProduct <= 0 || param1 <= 0 || param2 <= 0)
            {
                return -1;
            }

            var product = mc.ProductCoefficients.Find(x => x.id == IdTypeProduct);
            var material = mc.MaterialDefectRates.Find(x => x.id == IdTypeMaterial);

            if (product == default || material == default)
            {
                return -1;            
            }

            double productCoefficient = product.coef;
            double materialDefectRate = material.defectRates;

            double materialForProduct = param1 * param2 * productCoefficient;
            double totalMaterial = materialForProduct * CountProduct * (1 + materialDefectRate);

            return checked((int)Math.Ceiling(totalMaterial));
        }
    }
}
