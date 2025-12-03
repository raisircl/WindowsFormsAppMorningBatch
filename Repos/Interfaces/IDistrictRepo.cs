using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WindowsFormsAppMorningBatch.Models;
namespace WindowsFormsAppMorningBatch.Repos.Interfaces
{
    public interface IDistrictRepo
    {
        List<District> GetAllDistricts();
        District GetDistrictById(int id);
        void SaveDistrict(District district);
        void DeleteDistrict(int id);
        void UpdateDistrict(District district);
        List<District> GetDistrictsByStateId(int stateId);
    }
}
