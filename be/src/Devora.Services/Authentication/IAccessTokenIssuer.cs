using Devora.Data.Entities;

namespace Devora.Services.Authentication;

public interface IAccessTokenIssuer
{
    AccessToken Issue(UserSession session, IReadOnlyCollection<string> roleNames);
}
