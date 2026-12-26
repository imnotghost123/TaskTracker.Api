using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using TaskTracker.Application.Common.Dtos.Responses;
using TaskTracker.Application.Common.Interfaces;

namespace TaskTracker.Application.Services.Users.Commands
{
    public class UpdateUserCommand : IRequest<UserDto?>
    {
        public Guid Id { get; set; }
        public string Username { get; set; } = string.Empty;
    }

    public class UpdateUserCommandHandler : IRequestHandler<UpdateUserCommand, UserDto?>
    {
        private readonly IUnitOfWork _unitOfWork;

        public UpdateUserCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<UserDto?> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
        {
            // 1. Validate input
            if (string.IsNullOrWhiteSpace(request.Username))
                throw new ArgumentException("Username is required.");

            var username = request.Username.Trim();

            // 2. Find the user
            var user = await _unitOfWork.users.GetByIdAsync(request.Id, cancellationToken);
            if (user is null)
                return null;

            // 3. Check that no other user has this username
            var existing = await _unitOfWork.users.GetByUsernameAsync(username, cancellationToken);
            if (existing is not null && existing.Id != user.Id)
                throw new InvalidOperationException("Username already exists.");

            // 4. Update and save
            user.Username = username;
            _unitOfWork.users.Update(user);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            // 5. Map to DTO
            return new UserDto { Id = user.Id, Username = user.Username };
        }
    }
}
