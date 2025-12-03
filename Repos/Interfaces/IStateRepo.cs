using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WindowsFormsAppMorningBatch.Models;
namespace WindowsFormsAppMorningBatch.Repos.Interfaces
{
    public interface IStateRepo
    {
        List<State> GetAllStates();
        State GetStateById(int id);
        void SaveState(State state);
        void DeleteState(int id);
        void UpdateState(State state);

    }
}
