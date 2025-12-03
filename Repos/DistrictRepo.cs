using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WindowsFormsAppMorningBatch.Models;
using WindowsFormsAppMorningBatch.Repos.Interfaces; 
namespace WindowsFormsAppMorningBatch.Repos
{
    public class DistrictRepo: IDistrictRepo
    {
        private List<District> _districts;   
        public DistrictRepo() 
        {
            _districts = new List<District>();
            _districts.Add(new District { Id = 1, Name = "Ambala", StateId = 1 });
            _districts.Add(new District { Id = 2, Name = "Kurukshetra", StateId = 1 });
            _districts.Add(new District { Id = 3, Name = "Ludhiana", StateId = 2 });
            _districts.Add(new District { Id = 4, Name = "Abohar", StateId = 2 });
            _districts.Add(new District { Id = 5, Name = "Hanumangarh", StateId = 3 });
            _districts.Add(new District { Id = 6, Name = "Sri Ganga Nagar", StateId = 3 });

        }

        public void DeleteDistrict(int id)
        {
            var existingDistrict = _districts.FirstOrDefault(d => d.Id == id);
            if (existingDistrict != null)
            {
                _districts.Remove(existingDistrict);
            }
            else
            {
                throw new Exception("District not found");
            }
        }

        public List<District> GetAllDistricts()
        {
            return _districts;  
        }

        public District GetDistrictById(int id)
        {
            return _districts.FirstOrDefault(d => d.Id == id);
        }

        public List<District> GetDistrictsByStateId(int stateId)
        {
            return _districts.Where(d => d.StateId == stateId).ToList();
        }

        public void SaveDistrict(District district)
        {
            _districts.Add(district);
        }

        public void UpdateDistrict(District district)
        {
            var existingDistrict = _districts.FirstOrDefault(d => d.Id == district.Id);
            if (existingDistrict != null)
            {
                existingDistrict.Name = district.Name;
            }
            else
            {
                throw new Exception("District not found");
            }
        }
    }
}
