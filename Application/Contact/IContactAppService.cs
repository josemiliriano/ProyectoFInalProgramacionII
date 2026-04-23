using System;
using System.Collections.Generic;
using System.Text;
using Application.Contact.Dto;
using Domain.Entities;

namespace Application.Contact
{
    public interface IContactAppService
    {
        public Contacto AddContact(ContactDto contact);
        public List<Contacto> GetAllContact();
        public void DeleteContact(int id);
        public Contacto GetContactById(int id);
        public bool UpdateContact(int id, ContactDto contact);
    }
}
