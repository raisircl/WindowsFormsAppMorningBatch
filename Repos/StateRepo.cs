using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WindowsFormsAppMorningBatch.Models;
using WindowsFormsAppMorningBatch.Repos.Interfaces;


namespace WindowsFormsAppMorningBatch.Repos
{
    public class StateRepo : IStateRepo
    {
        private List<State> _states;

        public StateRepo()
        {
            _states = new List<State>();
            _states.Add(new State { Id = 1, Name = "Haryana" });
            _states.Add(new State { Id = 2, Name = "Punjab" });
            _states.Add(new State { Id = 3, Name = "Rajasthan" });

        }
        public void DeleteState(int id)
        {
            var existingState = _states.FirstOrDefault(s => s.Id == id);
            if (existingState != null)
            {
                _states.Remove(existingState);
            }
        }

        public List<State> GetAllStates()
        {
            return _states;
        }

        public State GetStateById(int id)
        {
            return _states.FirstOrDefault(s => s.Id == id);
        }

        public void SaveState(State state)
        {
            _states.Add(state);
        }

        public void UpdateState(State state)
        {
            var existingState = _states.FirstOrDefault(s => s.Id == state.Id);
            if (existingState != null)
            {
                existingState.Name = state.Name;
            }
            else
            {
                throw new Exception("State not found");
            }
        }
    }
}