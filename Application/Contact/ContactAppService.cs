using Application.Contact.Dto;
using Domain.Entities;
using Infraestructure.Repository;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Contact
{
    public class ContactAppService:IContactAppService
    {
        private readonly GeneralRepository<Contacto> _repository;
        public ContactAppService(GeneralRepository<Contacto> repository)
        {
            _repository = repository;
        }

        public Contacto AddContact(ContactDto c)
        {
            var NewContact = new Contacto
            {
                PersonaId = c.PersonaId,
                UsuarioId = c.UsuarioId,
                Empresa = c.Empresa,
                Notas = c.Notas
            };
            return _repository.Add(NewContact);
        }

        public void DeleteContact(int id)
        {
            var existContact = _repository.GetById(id);
            if (existContact != null)
            {
                _repository.Delete(existContact);
            }
        }

        public List<Contacto> GetAllContact()
        {
            return _repository.GetAll();
        }

        public Contacto GetContactById(int id)
        {
            return _repository.GetById(id);
        }

        public bool UpdateContact(int id, ContactDto c)
        {
            var existContact = _repository.GetById(id);
            if (existContact != null)
            {
                existContact.PersonaId = c.PersonaId;
                existContact.UsuarioId = c.UsuarioId;
                existContact.Empresa = c.Empresa;
                existContact.Notas = c.Notas;
            }
            _repository.Update(existContact);
            return true;
        }
    }
}
