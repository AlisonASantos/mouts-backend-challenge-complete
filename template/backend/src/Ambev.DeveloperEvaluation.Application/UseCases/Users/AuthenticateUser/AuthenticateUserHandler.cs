using Ambev.DeveloperEvaluation.Application.Commands.Users.AuthenticateUser;
using Ambev.DeveloperEvaluation.Application.Results.Users.AuthenticateUser;
using Ambev.DeveloperEvaluation.Common.Security;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using MediatR;

namespace Ambev.DeveloperEvaluation.Application.UseCases.Users.AuthenticateUser
{
    public class AuthenticateUserHandler : IRequestHandler<AuthenticateUserCommand, AuthenticateUserResult>
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordHasher _passwordHasher;
        private readonly IJwtTokenGenerator _jwtTokenGenerator;

        public AuthenticateUserHandler(
            IUserRepository userRepository,
            IPasswordHasher passwordHasher,
            IJwtTokenGenerator jwtTokenGenerator)
        {
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
            _jwtTokenGenerator = jwtTokenGenerator;
        }

        public async Task<AuthenticateUserResult> Handle(AuthenticateUserCommand request, CancellationToken cancellationToken)
        {
            var user = _userRepository.GetByEmailAsync(request.Email, cancellationToken).Result;

            if (user != null && _passwordHasher.VerifyPassword(request.Password, user.Password))
            {

                return new AuthenticateUserResult
                {
                    Token = _jwtTokenGenerator.GenerateToken(await _userRepository.GetByEmailAsync(request.Email, cancellationToken)),
                    Id = user.Id,
                    Email = user.Email,
                    Name = user.Username,
                    Role = user.Role.ToString()
                };
            }
            else
            {
                throw new UnauthorizedAccessException("Invalid credentials");
            }     
        }
    }
}
