using InventoryManagement.Application.DTOs.CommandDTOs.AuthCommandDTOs;
using InventoryManagement.Application.Exceptions;
using InventoryManagement.Core.Entities;
using InventoryManagement.Core.Interfaces.IRepositories;
using InventoryManagement.Core.Interfaces.IServices;
using InventoryManagement.Core.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryManagement.Application.Commands.AuthCommands
{
    public record RefreshTokenCommand(string currentRawRefreshToken) : IRequest<RefreshTokensResponseDTO>;
    public class RefreshTokenCommandHandler(
        IRefreshTokenService refreshTokenService,
        IJwtService jwtService,
        IRefreshTokenRepository refreshTokenRepository) : IRequestHandler<RefreshTokenCommand, RefreshTokensResponseDTO>
    {
        public async Task<RefreshTokensResponseDTO> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
        {
            //hash current raw token
            var currentTokenHash = refreshTokenService.HashRefreshToken(request.currentRawRefreshToken);
            //finding currnt refresh token in db
            var currentRefreshToken = await refreshTokenRepository.GetRefreshTokenByTokenHash(currentTokenHash);
            if(currentRefreshToken == null)
            {
                throw new InvalidRefreshTokenException();
                //توکن در دیتابیس نیست --> هدایت به صفحه لاگین
            }
            if(currentRefreshToken.RevokedAt != null)
            {
                //برای امنیت تمام توکن های اون کاربر رو باطل میکنیم
                await refreshTokenRepository.RevokeAllByUserId(currentRefreshToken.UserId, DateTime.UtcNow);
                throw new InvalidRefreshTokenException();
                //توکن قبلا باطل شده --> هدایت به صفحه لاگین
            }
            if (refreshTokenService.CheckRefreshTokenExpiration(currentRefreshToken))
            {
                throw new InvalidRefreshTokenException();
                //توکن باطل نشده ولی منقضی شده --> هدایت به صفحه لاگین
            }
            //revoke current token
            var revokeResult = await refreshTokenRepository.UpdateAsync(currentRefreshToken.Id, DateTime.UtcNow);
            if (revokeResult == null)
            {
                throw new InvalidRefreshTokenException();
            }
            //new refresh token --> ROTATION
            //new access token
            var newRefreshToken = await refreshTokenService.IssueRefreshToken(currentRefreshToken.UserId, cancellationToken);
            var newAccessToken = await jwtService.IssueAccessToken(currentRefreshToken.UserId, cancellationToken);
            return new RefreshTokensResponseDTO()
            {
                AccessToken = new TokenResultModel()
                {
                    Token = newAccessToken.Token,
                    ExpireAt = newAccessToken.ExpireAt,
                    UserRole = newAccessToken.UserRole
                },
                RefreshToken = new RawRefreshTokenResultModel()
                {
                    RawRefreshToken = newRefreshToken.RawRefreshToken,
                    ExpiresAt = newRefreshToken.ExpiresAt
                }
            };
        }

    }
}