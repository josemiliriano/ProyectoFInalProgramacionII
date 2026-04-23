using Application.Email.Dto;
using Domain.Entities;
using Infraestructure.Repository;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Email
{
    public class EmailAppService : IEmailAppService
    {
        private readonly GeneralRepository<Correo> _repository;

        public EmailAppService(GeneralRepository<Correo> repository)
        {
            _repository = repository;
        }

        public Correo AddEmail(EmailDto e)
        {
            var newEmail = new Correo
            {
                PersonId = e.PersonId,
                email = e.email
            };

            return _repository.Add(newEmail);
        }

        public List<Correo> GetAllEmail()
        {
            return _repository.GetAll();
        }

        public Correo? GetEmailById(int id)
        {
            return _repository.GetById(id);
        }

        public bool UpdateEmail(int id, EmailDto e)
        {
            var existEmail = _repository.GetById(id);

            if (existEmail == null)
                return false;

            existEmail.email = e.email;
            existEmail.PersonId = e.PersonId;

            _repository.Update(existEmail);
            return true;
        }

        public void DeleteEmail(int id)
        {
            var existEmail = _repository.GetById(id);

            if (existEmail != null)
            {
                _repository.Delete(existEmail);
            }
        }
    }
}
