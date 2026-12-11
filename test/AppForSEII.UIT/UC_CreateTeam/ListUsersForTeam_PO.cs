using AppForSEII.UIT.Shared;

namespace AppForSEII.UIT.UC_CreateTeam
{
    public class ListUsersForTeam_PO : PageObject
    {
        // Where each element of the page is (ids of ListUsersForTeam.razor)
        private By _selectSport = By.Id("selectSport");
        private By _minAge = By.Id("minAge");
        private By _maxAge = By.Id("maxAge");
        private By _buttonSearch = By.Id("SearchUsers");
        private By _buttonConfirm = By.Id("ConfirmTeammates");
        // The alerts of this page have no id, so we locate them by their CSS class
        private By _alertError = By.CssSelector("div.alert-danger");
        private By _alertNoUsers = By.CssSelector("div.alert-warning");

        public ListUsersForTeam_PO(IWebDriver driver, ITestOutputHelper output) 
            : base(driver, output)
        {
            
        }

        // Alternative Flow 2: filter the users by sport and age range (an empty age means "no filter")
        public void FilterUsers(string sport, string minAge, string maxAge)
        {
            // Wait until Blazor has activated the page (otherwise the click is lost)
            Thread.Sleep(1000);
            WaitForBeingVisible(_selectSport);

            new SelectElement(_driver.FindElement(_selectSport)).SelectByText(sport);
            TypeInNumber(_minAge, minAge);
            TypeInNumber(_maxAge, maxAge);

            _driver.FindElement(_buttonSearch).Click();
            // Wait until the table is reloaded, because the API service has to be called
            Thread.Sleep(1500);
        }

        private void TypeInNumber(By locator, string value)
        {
            var input = _driver.FindElement(locator);
            input.Clear();
            if (value != "")
            {
                input.SendKeys(value);
            }
            // Tab leaves the field, so Blazor stores the value
            input.SendKeys(Keys.Tab);
        }

        // Names of the users shown in the table (first column)
        public List<string> GetUserNames()
        {
            return _driver.FindElements(By.CssSelector("#TableOfUsers tr td:first-child"))
                .Select(td => td.Text).ToList();
        }

        // Step 3: press Add in the row of the user with that name
        public void AddUser(string name)
        {
            By addButton = By.XPath($"//table[@id='TableOfUsers']//tr[td[1][normalize-space()='{name}']]//button");
            WaitForBeingClickable(addButton);
            _driver.FindElement(addButton).Click();
        }

        // "Name Surname" of the users in the list of selected teammates
        public List<string> GetSelectedUsers()
        {
            Thread.Sleep(500);
            return _driver.FindElements(By.CssSelector("#SelectedUsers li strong"))
                .Select(s => s.Text).ToList();
        }

        public void PressConfirm()
        {
            WaitForBeingClickable(_buttonConfirm);
            _driver.FindElement(_buttonConfirm).Click();
        }

        public string GetNoUsersMessage()
        {
            WaitForBeingVisible(_alertNoUsers);
            return _driver.FindElement(_alertNoUsers).Text;
        }

        public string GetErrorMessage()
        {
            WaitForBeingVisible(_alertError);
            return _driver.FindElement(_alertError).Text;
        }
    }
}