using Application.Process.Dto;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;


namespace Application.Process
{
    public interface IProcessAppService
    {    
        public Tarea AddProcess(ProcessDto process);
        public List<Tarea> GetAllProcess();
        public void DeleteProcess(int id);
        public Tarea GetProcessById(int id);
        public bool UpdateProcess(int id, ProcessDto process);
    }
}
