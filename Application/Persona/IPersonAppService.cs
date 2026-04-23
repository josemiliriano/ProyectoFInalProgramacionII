using Application.Persona.Dto;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Persona
{
    public interface IPersonAppService
    {
        public Person AddPerson(PersonDto persona);
        public List<Person> GetAllPerson();
        public Person GetPersonById(int Id);
        bool UpdatePerson(int id, PersonDto persona);
        void DeletePerson(int id);
    }
}
