using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using Xunit;
using Xunit.Abstractions;
using AppForSEII.UIT.Shared;

namespace AppForSEII.UIT.UC_AddRefereeGroup;

public class UC_AddRefereeGroup_UIT : UC_UIT
{
    private readonly SelectRefereesForRefereeGroup_PO selectRefereesPO;
    private readonly CreateRefereeGroup_PO createRefereeGroupPO;
    private readonly DetailRefereeGroup_PO detailRefereeGroupPO;

    public UC_AddRefereeGroup_UIT(ITestOutputHelper output) : base(output)
    {
        selectRefereesPO = new SelectRefereesForRefereeGroup_PO(_driver, _output);
        createRefereeGroupPO = new CreateRefereeGroup_PO(_driver, _output);
        detailRefereeGroupPO = new DetailRefereeGroup_PO(_driver, _output);
    }

    private void InitialStepsForSelectReferees()
    {
        Perform_login("balicki@gmail.com", "Password1234%");
        // wait until the login has finished
        new WebDriverWait(_driver, TimeSpan.FromSeconds(10))
            .Until(d => !d.Url.Contains("Account/Login"));
        _driver.Navigate().GoToUrl(_URI + "refereegroups/selectreferees");
    }


    // SelectReferees

    [Fact]
    [Trait("LevelTesting", "Functional Testing")]
    public void SelectReferees_TC1_NoFilters_ShowsAllReferees()
    {
        // Arrange
        var expectedReferees = new List<string[]>
        {
            new string[] { "Koldo", "García", "2", "2" },
            new string[] { "Ana", "López Pérez", "3", "5" },
            new string[] { "Carlos", "Mateo Gómez", "5", "4" },
        };
        var sport = "All Sports";
        var years = "";
        // Act
        InitialStepsForSelectReferees();
        selectRefereesPO.FilterReferees(sport, years);

        // Assert
        Assert.Equal(true, selectRefereesPO.CheckListOfReferees(expectedReferees));
    }

    [Fact]
    [Trait("LevelTesting", "Functional Testing")]
    public void SelectReferees_TC2_FilterByYears_ShowsOnlyMatching()
    {
        // Arrange
        var expectedReferees = new List<string[]>
        {
            new string[] { "Ana", "López Pérez", "3", "5" },
            new string[] { "Carlos", "Mateo Gómez", "5", "4" },
        };
        var sport = "All Sports";
        var years = "3";
        // Act
        InitialStepsForSelectReferees();
        selectRefereesPO.FilterReferees(sport, years);

        // Assert
        Assert.Equal(true, selectRefereesPO.CheckListOfReferees(expectedReferees));
    }

    [Fact]
    [Trait("LevelTesting", "Functional Testing")]
    public void SelectReferees_TC3_FilterBySport_ShowsOnlyThatSport()
    {
        // Arrange
        var expectedReferees = new List<string[]>
        {
            new string[] { "Koldo", "García", "2", "2" },
        };
        var sport = "Padel";
        var years = "";
        // Act
        InitialStepsForSelectReferees();
        selectRefereesPO.FilterReferees(sport, years);

        // Assert
        Assert.Equal(true, selectRefereesPO.CheckListOfReferees(expectedReferees));
    }

    [Fact]
    [Trait("LevelTesting", "Functional Testing")]
    public void SelectReferees_TC4_NoRefereesForFilters_ShowsMessage()  // AF2
    {
        // Arrange
        var expectedMessage = "There are no referees available for the selected filters.";
        var sport = "All Sports";
        var years = "99";
        // Act
        InitialStepsForSelectReferees();
        selectRefereesPO.FilterReferees(sport, years);

        // Assert
        Assert.Equal(expectedMessage, selectRefereesPO.GetNoRefereesMessage());
    }

    [Fact]
    [Trait("LevelTesting", "Functional Testing")]
    public void SelectReferees_TC5_AddReferee_EnablesNext()
    {
        // Arrange:
        var refereeId = "6";
        // Act
        InitialStepsForSelectReferees();
        selectRefereesPO.AddReferee(refereeId);
        // Assert: nº de seleccionados == 1 y IsNextEnabled() == true
        Assert.Equal(1, selectRefereesPO.GetNumberOfSelectedReferees());
        Assert.Equal(true, selectRefereesPO.IsNextEnabled());
    }

    [Fact]
    [Trait("LevelTesting", "Functional Testing")]
    public void SelectReferees_TC6_RemoveReferee_DisablesNext()
    {
        // Arrange:
        var refereeId = "6";
        // Act
        InitialStepsForSelectReferees();
        selectRefereesPO.AddReferee(refereeId);
        selectRefereesPO.RemoveReferee(refereeId);
        // Assert
        Assert.Equal(0, selectRefereesPO.GetNumberOfSelectedReferees());
        Assert.Equal(false, selectRefereesPO.IsNextEnabled());
    }

    //
    //
    //  CreateRefereeGroup
    //
    //
    
    private void InitialStepsForCreateRefereeGroup()
    {
        InitialStepsForSelectReferees();
        selectRefereesPO.AddReferee("6");
        selectRefereesPO.PressNext();
    }

    private void InitialStepsForDetailRefereeGroup(string refereeGroupId)
    {
        Perform_login("balicki@gmail.com", "Password1234%");
        new WebDriverWait(_driver, TimeSpan.FromSeconds(10))
            .Until(d => !d.Url.Contains("Account/Login"));
        _driver.Navigate().GoToUrl(_URI + "refereegroups/detailrefereegroup?RefereeGroupId=" + refereeGroupId);
        Thread.Sleep(1000);
    }


    [Fact]
    [Trait("LevelTesting", "Functional Testing")]
    public void CreateRefereeGroup_TC7_EmptyRole_ShowsError()  // AF4
    {
        // Arrange
        var gameId = "2";
        var expectedError = "The role of Koldo García must have between 3 and 20 characters.";
        // Act
        // the fields are empty on purpose, just lazy
        InitialStepsForCreateRefereeGroup();
        createRefereeGroupPO.FillGroupData(gameId, "name", "description", "empty rules");
        createRefereeGroupPO.FillRole("6", "", "");
        createRefereeGroupPO.PressConfirm();
        // Assert: 
        Assert.Equal(expectedError, createRefereeGroupPO.GetErrorMessage());
    }

    [Fact]
    [Trait("LevelTesting", "Functional Testing")]
    public void CreateRefereeGroup_TC8_NameOutOfRange_ShowsError()  // AF4
    {
        // Arrange
        var gameId = "2";
        var name = "ab";
        var expectedMessage = "The field Name must be a string with a minimum length of 3 and a maximum length of 10.";
        // Act
        InitialStepsForCreateRefereeGroup();
        createRefereeGroupPO.FillGroupData(gameId, name, "description", "rules");
        createRefereeGroupPO.FillRole("6", "Main", "Main referee");
        createRefereeGroupPO.PressConfirm();
        // Assert
        Assert.Equal(expectedMessage, createRefereeGroupPO.GetValidationMessage());
    }

    [Fact]
    [Trait("LevelTesting", "Functional Testing")]
    public void CreateRefereeGroup_TC9_RepeatedNameThenCorrected_CreatesGroup()  // AF6 + BF
    {
        // Arrange
        var gameId = "2";
        var repeatedName = "RefGroup1";
        var newName = "RefGrpTest";
        var role = "Main";
        var roleDescription = "Main referee of the game";
        var expectedError = "A referee group with this name already exists";
        var expectedSuccess = "The referee group has been created successfully.";
        var expectedReferees = new List<string[]>
        {
            new string[] { "Koldo", "García", "2", "Main", "Main referee of the game" },
        };
        // Act 1: repeated name (AF6)
        InitialStepsForCreateRefereeGroup();    
        createRefereeGroupPO.FillGroupData(gameId, repeatedName, "description", "rules");
        createRefereeGroupPO.FillRole("6", role, roleDescription);
        createRefereeGroupPO.PressConfirm();
        // Assert 1
        Assert.Equal(expectedError, createRefereeGroupPO.GetErrorMessage());
        // Act 2: new name, end of the BF
        createRefereeGroupPO.FillGroupData(gameId, newName, "description", "rules");
        createRefereeGroupPO.PressConfirm();
        // Assert 2
        Assert.Equal(expectedSuccess, createRefereeGroupPO.GetSuccessMessage());
        Assert.Equal(true, createRefereeGroupPO.CheckCreatedReferees(expectedReferees));
    }

    //DetailRefereeGroup

    [Fact]
    [Trait("LevelTesting", "Functional Testing")]
    public void DetailRefereeGroup_TC10_SeededGroup_ShowsData()
    {
        // Arrange
        var refereeGroupId = "1";
        var expectedName = "RefGroup1";
        var expectedDescription = "Group of referees for Soccer Match 1";
        var expectedRules = "Follow the official RFEF rules.";
        var expectedGame = "Soccer Match 1";
        var expectedPlace = "Estadio Vallecas";
        var expectedSport = "Football";
        var expectedReferees = new List<string[]>
        {
            new string[] { "Ana", "López Pérez", "3", "Assistant referee", "Responsible for assisting the main referee in enforcing the rules and making decisions during the match." },
            new string[] { "Carlos", "Mateo Gómez", "5", "Main referee", "Responsible for enforcing the rules and making final decisions during the match." },
        };
        // Act
        InitialStepsForDetailRefereeGroup(refereeGroupId);
        // Assert
        Assert.Equal(expectedName, detailRefereeGroupPO.GetGroupName());
        Assert.Equal(expectedDescription, detailRefereeGroupPO.GetGroupDescription());
        Assert.Equal(expectedRules, detailRefereeGroupPO.GetGroupRules());
        Assert.Equal(expectedGame, detailRefereeGroupPO.GetGameName());
        Assert.Equal(expectedPlace, detailRefereeGroupPO.GetGamePlace());
        Assert.Equal(expectedSport, detailRefereeGroupPO.GetSport());
        Assert.Equal(true, detailRefereeGroupPO.CheckAssignedReferees(expectedReferees));
    }

    [Fact]
    [Trait("LevelTesting", "Functional Testing")]
    public void DetailRefereeGroup_TC11_NonExistingGroup_ShowsError()
    {
        // Arrange
        var refereeGroupId = "999";
        var expectedError = "Error! There is not a referee group with ID=999.";
        // Act
        InitialStepsForDetailRefereeGroup(refereeGroupId);
        // Assert
        Assert.Equal(expectedError, detailRefereeGroupPO.GetErrorMessage());
    }

    [Fact]
    [Trait("LevelTesting", "Functional Testing")]
    public void SelectReferees_TC12()
    {
        // Arrange
        var sport = "Padel";
        var years = "";
        // Act
        InitialStepsForSelectReferees();
        selectRefereesPO.FilterReferees(sport, years);
        selectRefereesPO.AddReferee("6");
        selectRefereesPO.PressNext();

        createRefereeGroupPO.FillGroupData("3", "RefGroup1", "ejemplo", "reglas");
        createRefereeGroupPO.FillRole("6", "Main", "Main Referee");
        createRefereeGroupPO.PressConfirm(); 
       

        // Assert
        Assert.Equal("A referee group with this name already exists", createRefereeGroupPO.GetErrorMessage());
    }
}