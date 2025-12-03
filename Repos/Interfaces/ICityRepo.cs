using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WindowsFormsAppMorningBatch.Models;   
namespace WindowsFormsAppMorningBatch.Repos.Interfaces
{
    public interface ICityRepo
    {
        
        List<City> GetAllCities();
        City GetCityById(int id);
        List<City> GetCitiesByDistrictId(int districtId);
        void SaveCity(City city);
        void UpdateCity(City city);
        void DeleteCity(int id);
    }
}
