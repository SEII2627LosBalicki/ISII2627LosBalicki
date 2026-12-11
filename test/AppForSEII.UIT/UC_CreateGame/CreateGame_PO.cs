using AppForSEII.UIT.Shared;

namespace AppForSEII.UIT.UC_CreateGame
{
    public class CreateGame_PO : PageObject
    {
        // Where each element of the page is
        private By _gameName = By.Id("gameName");
        private By _gamePlace = By.Id("gamePlace");
        private By _gameDescription = By.Id("gameDescription");
        private By _buttonConfirm = By.Id("buttonConfirm");
        private By _messageError = By.Id("MessageError");

        public CreateGame_PO(IWebDriver driver, ITestOutputHelper output) : base(driver, output)
        {
        }

        // TC9, TC10: fill in the data of the game
        public void FillInGameData(string name, string place, string description)
        {
            // Wait until Blazor has activated the page
            Thread.Sleep(1000);
            WaitForBeingVisible(_gameName);
            _driver.FindElement(_gameName).Clear();
            _driver.FindElement(_gameName).SendKeys(name);
            _driver.FindElement(_gamePlace).Clear();
            _driver.FindElement(_gamePlace).SendKeys(place);
            _driver.FindElement(_gameDescription).SendKeys(description);
        }

        // TC9, TC10: write the invitation message for a team
        public void FillInMessage(string teamName, string message)
        {
            By inputMessage = By.Id("message_" + teamName);
            _driver.FindElement(inputMessage).Clear();
            _driver.FindElement(inputMessage).SendKeys(message);
        }

        // TC9, TC10: press Confirm and then OK in the dialog
        public void ConfirmCreateGame()
        {
            var button = _driver.FindElement(_buttonConfirm);
            // Scroll until the button is in the middle of the screen, so nothing covers it
            ((IJavaScriptExecutor)_driver).ExecuteScript("arguments[0].scrollIntoView({block: 'center'});", button);
            Thread.Sleep(500);
            button.Click();
            PressOkModalDialog();
        }
        
        // TC10: read the error message
        public string GetErrorMessage()
        {
            WaitForBeingVisible(_messageError);
            return _driver.FindElement(_messageError).Text;
        }
    }
}
