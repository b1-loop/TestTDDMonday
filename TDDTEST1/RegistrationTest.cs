using ClassLibrary1;

namespace TDDTEST1
{
    public class RegistrationTest
    {
        private RegistrationService _registrationService;

        [SetUp]
        public void Setup()
        {
            _registrationService = new RegistrationService();
        }

        [Test]
        public void Register_WithValidNameAndPassword_ReturnsSuccess()
        {
            // Arrange
            string name = "Bozhidar";
            string password = "SecurePass123";

            // Act
            RegisterDto result = _registrationService.Register(name, password);

            TestContext.WriteLine($"Resultat: {result.Message}");

            // Assert
            Assert.That(result.Success, Is.True);
            Assert.That(result.Name, Is.EqualTo(name));
            Assert.That(result.Message, Is.EqualTo("Registrering lyckades!"));
        }

        [Test]
        public void Register_WithEmptyName_ReturnsFail()
        {
            // Arrange
            string name = "";
            string password = "SecurePass123";

            // Act
            RegisterDto result = _registrationService.Register(name, password);

            TestContext.WriteLine($"Felmeddelande: {result.Message}");

            // Assert
            Assert.That(result.Success, Is.False);
            Assert.That(result.Message, Is.EqualTo("Namn får inte vara tomt."));
        }

        [Test]
        public void Register_WithEmptyPassword_ReturnsFail()
        {
            // Arrange
            string name = "Bozhidar";
            string password = "";

            // Act
            RegisterDto result = _registrationService.Register(name, password);

            TestContext.WriteLine($"Felmeddelande: {result.Message}");

            // Assert
            Assert.That(result.Success, Is.False);
            Assert.That(result.Message, Is.EqualTo("Lösenord får inte vara tomt."));
        }
    }
}
