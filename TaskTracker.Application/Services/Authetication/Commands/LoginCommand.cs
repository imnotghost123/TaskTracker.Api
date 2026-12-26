using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using TaskTracker.Application.Common.Interfaces;

namespace TaskTracker.Application.Services.Authetication.Commands
{
    // returns the token, or empty if login fails
    public class LoginCommand : IRequest<string>
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    public class LoginCommandHandler : IRequestHandler<LoginCommand, string>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ITokenService _tokenService;
        private readonly IPasswordService _passwordService;

        public LoginCommandHandler(
            IUnitOfWork unitOfWork,
            ITokenService tokenService,
            IPasswordService passwordService)
        {
            _unitOfWork = unitOfWork;
            _tokenService = tokenService;
            _passwordService = passwordService;
        }

        public async Task<string> Handle(
            LoginCommand request,
            CancellationToken cancellationToken)
        {
            // 1. Find the user
            var user = await _unitOfWork.users.GetByUsernameAsync(
                request.Username, cancellationToken);

            // 2. Check the password
            if (user is null || !_passwordService.Verify(user, request.Password))
                return string.Empty;

            // 3. Get the existing token or create one
            var token = await _tokenService.GetOrCreateTokenAsync(
                new AuthUser(user.Id.ToString(), user.Username));

            return token.AccessToken;
        }
    }
}
