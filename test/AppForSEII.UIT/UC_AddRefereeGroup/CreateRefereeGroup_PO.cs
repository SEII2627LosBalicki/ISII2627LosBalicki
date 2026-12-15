using AppForSEII.UIT.Shared;

namespace AppForSEII.UIT.UC_AddRefereeGroup
{
    public class CreateRefereeGroup_PO : PageObject
    {
        // Where each element of the page is
        private By _gameId = By.Id("GameId");
        private By _groupName = By.Id("RefereeGroupName");
        private By _groupDescription = By.Id("RefereeGroupDescription");
        private By _groupRules = By.Id("RefereeGroupRules");
        private By _buttonConfirm = By.Id("buttonConfirm");
        private By _errorMessage = By.Id("errorMessage");
        private By _successMessage = By.Id("successMessage");
        private By _createdReferees = By.Id("CreatedReferees");
        private By _selectMoreReferees = By.Id("selectMoreReferees");
        private By _validationMessage = By.CssSelector(".validation-message");

        public CreateRefereeGroup_PO(IWebDriver driver, ITestOutputHelper output) : base(driver, output)
        {
        }

        public void FillGroupData(string gameId, string name, string description, string rules)
        {
            Thread.Sleep(1000);
            WaitForBeingVisible(_gameId);
            _driver.FindElement(_gameId).Clear();
            _driver.FindElement(_gameId).SendKeys(gameId);
            _driver.FindElement(_groupName).Clear();
            _driver.FindElement(_groupName).SendKeys(name);
            _driver.FindElement(_groupDescription).Clear();
            _driver.FindElement(_groupDescription).SendKeys(description);
            _driver.FindElement(_groupRules).Clear();
            _driver.FindElement(_groupRules).SendKeys(rules);
        }

        public void FillRole(string refereeId, string role, string roleDescription)
        {
            By roleInput = By.Id("Role_" + refereeId);
            By roleDescriptionInput = By.Id("RoleDescription_" + refereeId);
            _driver.FindElement(roleInput).Clear();
            _driver.FindElement(roleInput).SendKeys(role);
            _driver.FindElement(roleDescriptionInput).Clear();
            _driver.FindElement(roleDescriptionInput).SendKeys(roleDescription);                        
        }


        public void PressConfirm()
        {
            WaitForBeingClickable(_buttonConfirm);
            _driver.FindElement(_buttonConfirm).Click();            
        }
        
        public string GetErrorMessage()
        {
            WaitForBeingVisible(_errorMessage);
            return _driver.FindElement(_errorMessage).Text;            
        }

        public string GetValidationMessage()
        {
            WaitForBeingVisible(_validationMessage);
            return _driver.FindElement(_validationMessage).Text;
        }

        public string GetSuccessMessage()
        {
            WaitForBeingVisible(_successMessage);
            return _driver.FindElement(_successMessage).Text;            
        }

        public bool CheckCreatedReferees(List<string[]> expected)
        {
            return CheckBodyTable(expected, _createdReferees);
        }

        public void PressSelectMoreReferees()
        {
            WaitForBeingClickable(_selectMoreReferees);
            _driver.FindElement(_selectMoreReferees).Click();            
        }
    }


}