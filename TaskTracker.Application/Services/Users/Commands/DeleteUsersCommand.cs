using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using TaskTracker.Application.Common.Interfaces;

namespace TaskTracker.Application.Services.Users.Commands
{
    public class DeleteUserCommand : IRequest<bool>
    {
        public Guid Id { get; set; }
    }

    public class DeleteUserCommandHandler : IRequestHandler<DeleteUserCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;

        public DeleteUserCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<bool> Handle(DeleteUserCommand request, CancellationToken cancellationToken)
        {
            // 1. Find the user
            var user = await _unitOfWork.users.GetByIdAsync(request.Id, cancellationToken);
            if (user is null)
                return false;

            // 2. Delete and save
            _unitOfWork.users.Delete(user);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return true;
        }
    }

}
