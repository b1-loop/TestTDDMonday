using ClassLibrary1;

namespace TDDTEST1
{
    public class AuthTest
    {
        [SetUp]
        public void Setup()
        {
        }

        [Test]
        public void RegisterMethod_RegisterUser_Successfull_ReturnsJWT()
        {
            // Arrange

            AuthorizationService authService = new AuthorizationService();


            //Act

            var result = authService.RegisterUser();


            //Assert

            Assert.That(result.Name, Is.EqualTo("Bozhidar"));
            Assert.That(result.Token, Is.EqualTo("sample_token"));
        }

        //[Test]
        //public void RegisterMethod_RegisterUser_Fail_ReturnsFailMessage()
        //{
        //    Assert.Pass();
        //}
    }
}