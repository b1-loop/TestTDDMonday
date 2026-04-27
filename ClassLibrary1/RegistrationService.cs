namespace ClassLibrary1
{
    public class RegistrationService
    {
        public RegisterDto Register(string name, string password)
        {
            if (string.IsNullOrEmpty(name))
                return new RegisterDto { Success = false, Message = "Namn får inte vara tomt." };

            if (string.IsNullOrEmpty(password))
                return new RegisterDto { Success = false, Message = "Lösenord får inte vara tomt." };

            return new RegisterDto
            {
                Success = true,
                Name = name,
                Message = "Registrering lyckades!"
            };
        }
    }
}
