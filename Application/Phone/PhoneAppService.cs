using Application.Phone.Dto;
using Domain.Entities;
using Infraestructure.Repository;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Phone
{
    public class PhoneAppService : IPhoneAppService
    {
        private readonly GeneralRepository<Telefono> _repository;

        public PhoneAppService(GeneralRepository<Telefono> repository)
        {
            _repository = repository;
        }
        public Telefono AddPhone(PhoneDto p)
        {
            var newPhone = new Telefono
            {
                PersonId = p.PersonId,
                Number = p.Number,
                Type = p.Type
            };

            return _repository.Add(newPhone);
        }

        public List<Telefono> GetAllPhone()
        {
            return _repository.GetAll();
        }

        public Telefono GetPhoneById(int id)
        {
            return _repository.GetById(id);
        }

        public bool UpdatePhone(int id, PhoneDto p)
        {
            var existPhone = _repository.GetById(id);

            if (existPhone == null)
                return false;

            existPhone.PersonId = p.PersonId;
            existPhone.Number = p.Number;
            existPhone.Type = p.Type;

            _repository.Update(existPhone);
            return true;
        }

        public void DeletePhone(int id)
        {
            var existPhone = _repository.GetById(id);

            if (existPhone != null)
                _repository.Delete(existPhone);
        }
    }
}
