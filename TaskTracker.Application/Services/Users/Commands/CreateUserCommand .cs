using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using TaskTracker.Application.Common.Dtos;
using TaskTracker.Application.Common.Dtos.Responses;
using TaskTracker.Application.Common.Interfaces;
using TaskTracker.Domain.Entities;

namespace TaskTracker.Application.Services.Users.Commands
{
    public class CreateUserCommand : IRequest<UserDto>
    {
        public string Username { get; set; } = string.Empty;
    }

    public class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, UserDto>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CreateUserCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<UserDto> Handle(CreateUserCommand request, CancellationToken cancellationToken)
        {
            // 1. Validate input
            if (string.IsNullOrWhiteSpace(request.Username))
                throw new ArgumentException("Username is required.");

            var username = request.Username.Trim();

            // 2. Check for a duplicate
            var existing = await _unitOfWork.users.GetByUsernameAsync(username, cancellationToken);
            if (existing is not null)
                throw new InvalidOperationException("Username already exists.");

            // 3. Create the entity
            var user = new User
            {
                Id = Guid.NewGuid(),
                Username = username
            };
            //var user = new User
            //{
            //    Id = Guid.NewGuid(),
            //    Username = username
            //};

            // 4. Save
            await _unitOfWork.users.AddAsync(user, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            // 5. Map to DTO
            return new UserDto { Id = user.Id, Username = user.Username };
        }
    }
}
