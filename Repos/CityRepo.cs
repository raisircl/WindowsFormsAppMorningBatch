using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WindowsFormsAppMorningBatch.Models;
using WindowsFormsAppMorningBatch.Repos.Interfaces;

namespace WindowsFormsAppMorningBatch.Repos
{
    public class CityRepo : ICityRepo
    {
        private List<City> _cities;
        public CityRepo()
        {
            _cities = new List<City>();
            _cities.Add(new City { Id = 1, Name = "Ambala City", DistrictId = 1 });
            _cities.Add(new City { Id = 2, Name = "Kurukshetra City", DistrictId = 2 });
            _cities.Add(new City { Id = 3, Name = "Ludhiyana City", DistrictId = 3 });
            _cities.Add(new City { Id = 4, Name = "Abohar City", DistrictId = 4 });
            _cities.Add(new City { Id = 5, Name = "Hanumangarh City", DistrictId = 5 });
            _cities.Add(new City { Id = 6, Name = "Sri Ganganagar City", DistrictId = 6 });

        }
        public void DeleteCity(int id)
        {
             var cityToDelete = _cities.FirstOrDefault(c => c.Id == id);    
            if (cityToDelete != null)
            {
                _cities.Remove(cityToDelete);
            }
            else
            {
                throw new Exception("City not found");
            }
        }

        public List<City> GetAllCities()
        {
            return _cities;
        }

        public List<City> GetCitiesByDistrictId(int districtId)
        {
            return _cities.Where(c => c.DistrictId == districtId).ToList();
        }

        public City GetCityById(int id)
        {
            return _cities.FirstOrDefault(c => c.Id == id);
        }

        public void SaveCity(City city)
        {
            _cities.Add(city);
        }

        public void UpdateCity(City city)
        {
            var cityToUpdate = _cities.FirstOrDefault(c => c.Id == city.Id);    
            if (cityToUpdate != null)
            {
                cityToUpdate.Name = city.Name;
                cityToUpdate.DistrictId = city.DistrictId;
            }
            else
            {
                throw new Exception("City not found");
            }   
        }
    }
}
