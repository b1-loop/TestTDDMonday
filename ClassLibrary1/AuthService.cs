using System.Data;

namespace ClassLibrary1
{
    public class AuthorizationService
    {
        public JWTDto RegisterUser() 
        { 
            JWTDto tokenToReturn = new JWTDto();
            tokenToReturn.Name = "Bozhidar";
            tokenToReturn.Token = "sample_token";
            return tokenToReturn;
        }

    }
}
