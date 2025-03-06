using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Master_Pоl.Models
{
    public partial class Partner
    {
        public string TypesPartnerTitle
        {
            get
            {
                return $"{TypePartnerNavigation.TypeName} | {Title}";
            }
        }

        public string PhonePartner
        {
            get
            {
                return $"+7 {Phone}";
            }
        }

        public string RatingPartner
        {
            get
            {
                return $"Рейтинг: {Rating}";
            }
        }

        public string DiscountPartner
        {
            get
            {
                int countProd = PartnersProducts.Sum(x => x.NumberOfProducts);
                int disc = 0;
                if (countProd < 10000) disc = 0;
                else if (countProd >= 10000 &&
                    countProd < 50000) disc = 5;
                else if (countProd >= 50000 &&
                    countProd < 300000) disc = 10;
                else if (countProd >= 300000) disc = 15;
                return $"{disc}%";
            }
        }
    }
}
