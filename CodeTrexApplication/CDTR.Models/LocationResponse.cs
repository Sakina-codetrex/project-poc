using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CDTR.Models
{
    public class LocationResponse
    {
        public List<CountryResponse> Countries { get; set; }
        public List<StateResponse> States { get; set; }
        public List<CityResponse> Cities { get; set; }
        public int? SelectedCountryId { get; set; }
        public int? SelectedStateId { get; set; }
        public int? SelectedCityId { get; set; }

    }

}