using Application.UsuariosContactos.Dto;
using BCrypt.Net;
using Domain.Entities;
using Infraestructure.Data;
using Infraestructure.Repository;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.UsuariosContactos
{
    public class UserAppService : IUserAppServices
    {
        private readonly GeneralRepository<Usuario> _repository;
        private readonly MyDataContext _context;

        public UserAppService(GeneralRepository<Usuario> repository, MyDataContext context)
        {
            _repository = repository;
            _context = context;
        }

        public Usuario AddUser(UserCreateDto u)
        {
            var newUser = new Usuario
            {
                PersonaId = u.PersonaId,
                Email = u.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(u.Password),
                Activo = u.Activo
            };

            return _repository.Add(newUser);
        }

        public bool UpdateUser(int id, UserEditDto user)
        {
            var existUser = _context.Users.FirstOrDefault(u => u.Id == id);

            if (existUser == null)
                return false;

            existUser.PersonaId = user.PersonaId;
            existUser.Email = user.Email;
            existUser.Activo = user.Activo;

            if (!string.IsNullOrEmpty(user.Password))
            {
                existUser.PasswordHash = BCrypt.Net.BCrypt.HashPassword(user.Password);
            }

            _context.SaveChanges();
            return true;
        }

        public List<Usuario> GetAllUser()
        {
            return _context.Users.Include(u => u.Person).ToList();
        }

        public Usuario GetUserById(int id)
        {
            return _context.Users.Include(u => u.Person).FirstOrDefault(u => u.Id == id);
        }

        public void DeleteUser(int id)
        {
            var user = _repository.GetById(id);
            if (user != null)
                _repository.Delete(user);
        }

        public Usuario? ValidateUser(string email, string password)
        {
            var user = _context.Users
                .Include(u => u.Person)
                .FirstOrDefault(u => u.Email == email && u.Activo);

            if (user == null)
                return null;

            return BCrypt.Net.BCrypt.Verify(password, user.PasswordHash)
                ? user
                : null;
        }

        public Usuario AddUser(UserDto u)
        {
            var newUser = new Usuario
            {
                PersonaId = u.PersonaId,
                Email = u.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(u.Password),
                Activo = u.Activo
            };

            return _repository.Add(newUser);
        }

        public bool UpdateUser(int id, UserDto user)
        {
            var existUser = _context.Users.FirstOrDefault(u => u.Id == id);

            if (existUser == null)
                return false;

            existUser.PersonaId = user.PersonaId;
            existUser.Email = user.Email;
            existUser.Activo = user.Activo;

            if (!string.IsNullOrEmpty(user.Password))
            {
                existUser.PasswordHash = BCrypt.Net.BCrypt.HashPassword(user.Password);
            }

            _context.SaveChanges();
            return true;
        }
    }
}

