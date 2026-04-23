using Application.Process.Dto;
using Domain.Entities;
using Infraestructure.Repository;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Process
{
    public class ProcessAppService : IProcessAppService
    {
        private readonly GeneralRepository<Tarea> _repository;

        public ProcessAppService(GeneralRepository<Tarea> repository)
        {
            _repository = repository;
        }

        public Tarea AddProcess(ProcessDto p)
        {
            var newProcess = new Tarea
            {
                UserId = p.UserId,
                PersonId = p.PersonId,
                Title = p.Title,
                Description = p.Description,
                ExpirationDate = p.ExpirationDate,
                IsComplete = p.IsComplete
            };

            return _repository.Add(newProcess);
        }

        public List<Tarea> GetAllProcess()
        {
            return _repository.GetAll();
        }

        public Tarea GetProcessById(int id)
        {
            return _repository.GetById(id);
        }

        public bool UpdateProcess(int id, ProcessDto p)
        {
            var existProcess = _repository.GetById(id);

            if (existProcess == null)
                return false;

            existProcess.UserId = p.UserId;
            existProcess.PersonId = p.PersonId;
            existProcess.Title = p.Title;
            existProcess.Description = p.Description;
            existProcess.ExpirationDate = p.ExpirationDate;
            existProcess.IsComplete = p.IsComplete;

            _repository.Update(existProcess);
            return true;
        }

        public void DeleteProcess(int id)
        {
            var existProcess = _repository.GetById(id);

            if (existProcess != null)
                _repository.Delete(existProcess);
        }
    }
}
