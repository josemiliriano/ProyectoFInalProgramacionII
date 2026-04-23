using Application.Persona.Dto;
using Domain.Entities;
using Infraestructure.Repository;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Persona
{
    public class PersonAppService: IPersonAppService
    {
        private readonly GeneralRepository<Person> _repository;
        public PersonAppService(GeneralRepository<Person> repository)
        {
            _repository = repository;
        }

        public Person AddPerson(PersonDto p)
        {
            var NewPerson = new Person
            {
                Name = p.Name,
                LastName = p.LastName,
                Address = p.Address,
                Birthdate = p.Birthdate
            };
            return _repository.Add(NewPerson);
        }

        public void DeletePerson(int id)
        {
            var PersonExist = _repository.GetById(id);
            if (PersonExist != null)
            {
                _repository.Delete(PersonExist);
            }
        }

        public List<Person> GetAllPerson()
        {
            return _repository.GetAll();
        }

        public Person GetPersonById(int Id)
        {
            return _repository.GetById(Id);
        }

        public bool UpdatePerson(int id, PersonDto p)
        {
            var personToUpdate = _repository.GetById(id);

            if (personToUpdate == null)
                return false;

            personToUpdate.Name = p.Name;
            personToUpdate.LastName = p.LastName;
            personToUpdate.Address = p.Address;
            personToUpdate.Birthdate = p.Birthdate;

            _repository.Update(personToUpdate);

            return true;
        }
    }
}
